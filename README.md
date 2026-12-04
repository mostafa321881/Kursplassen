# Kursplassen

Kursplassen is a course management REST API built with ASP.NET Core and .NET 8.

## Technologies

- ASP.NET Core Web API
- .NET 8
- Entity Framework Core
- Pomelo MySQL provider
- MySQL 8
- Docker
- ASP.NET Core Identity
- JWT authentication
- Swagger / OpenAPI

## Implemented Features

- Course CRUD operations
- Data Transfer Objects (DTOs)
- Input validation
- Service layer
- Global exception handling
- User registration and login
- Secure password hashing
- JWT authentication
- Role-based authorization
- Instructor and Participant roles
- Course ownership enforcement
- Course location
- Course publication status
- Public course filtering
- Instructor-specific course listing
- UTC date handling
- UUID identifiers
- User and course creation timestamps
- Course update timestamps
- Participant course registration
- Participant-specific registration listing
- Registration ownership enforcement
- Registration cancellation
- Registration history
- Duplicate active registration prevention
- Course capacity validation
- Concurrent registration protection
- Active registration counts
- Available seat calculation
- Course deletion protection
- Course capacity reduction protection
- Structured exception logging
- ProblemDetails error responses

## Database Design

The database uses a code-first approach with Entity Framework Core migrations.

The central database tables are based on the exam ER diagram:

- users
- courses
- registrations

ASP.NET Core Identity provides additional tables for authentication and role management.

### Users

Users have UUID identifiers, email addresses, password hashes, display names and UTC creation timestamps.

Roles are managed through ASP.NET Core Identity instead of a separate role ENUM column in the users table.

This is an intentional implementation difference from the ER diagram.

### Courses

Courses have UUID identifiers, an owner, title, description, start and end dates, location, capacity, publication status and UTC creation and update timestamps.

Each course belongs to an instructor through the owner_user_id foreign key.

The database stores publication status as a MySQL ENUM.

### Registrations

The registrations table contains:

- id
- course_id
- participant_user_id
- registered_at_utc
- cancelled_at_utc
- active_participant_user_id

The active_participant_user_id column is a stored generated column.

A unique composite index on course_id and active_participant_user_id prevents duplicate active registrations for the same participant and course.

Cancelled registrations have a NULL active_participant_user_id, allowing a participant to register again.

Foreign keys connect registrations to courses and users.

Restricted foreign key deletion protects referenced records.

## Roles and Authorization

New users are automatically assigned the Participant role.

Instructors can create courses and update or delete courses they own, subject to business rules.

Participants can register for eligible courses, retrieve their own registrations and cancel their own registrations.

User identities are obtained from authenticated JWT claims rather than trusted from client-supplied user identifiers.

The public course list only returns published courses that have not started.

Published course details are publicly accessible.

Draft and cancelled course details are accessible only to the instructor who owns the course.

The GET /api/courses/mine endpoint allows instructors to retrieve all their own courses, regardless of publication status or start date.

## API Endpoints

| Method | Endpoint | Access |
| --- | --- | --- |
| POST | /api/auth/register | Public |
| POST | /api/auth/login | Public |
| GET | /api/auth/me | Authenticated user |
| GET | /api/courses | Public |
| GET | /api/courses/{courseId} | Public for published courses; owner for draft or cancelled courses |
| GET | /api/courses/mine | Instructor |
| POST | /api/courses | Instructor |
| PUT | /api/courses/{courseId} | Course owner |
| DELETE | /api/courses/{courseId} | Course owner |
| POST | /api/courses/{courseId}/registrations | Participant |
| GET | /api/registrations/mine | Participant |
| DELETE | /api/registrations/{registrationId} | Registration owner |

## Course Publication Status

The API supports three numeric publication statuses:

- 0 - Draft
- 1 - Published
- 2 - Cancelled

The corresponding database ENUM values are:

- Draft
- Published
- Cancelled

New courses default to Draft when no status is supplied.

Draft and cancelled courses are excluded from the public course list.

Published courses that have already started are also excluded from the public course list.

## Date and Time Handling

Course dates are stored and returned in UTC.

API requests must include an explicit timezone offset or Z using ISO 8601 format.

For example:

- 2026-12-20T09:00:00+01:00
- 2026-12-20T08:00:00Z

Both examples represent the same point in time.

The API converts incoming dates to UTC before storing them in the database.

Registration and cancellation timestamps are generated in UTC.

Database timestamps use datetime(6).

## Course Validation

- Title is required and limited to 180 characters.
- Description is required.
- Location is required and limited to 180 characters.
- Start and end dates are required.
- Dates must include timezone information.
- End date must be after start date.
- Maximum participants must be at least 1.
- Publication status must be valid.

Invalid requests return HTTP 400 Bad Request with validation details.

Course capacity cannot be reduced below the number of active registrations.

## Registration Business Rules

A participant can register for a course only when:

- The course exists.
- The course is published.
- The course has not started.
- The course has available capacity.
- The participant does not already have an active registration for the course.

Successful registrations return HTTP 201 Created.

A missing course returns HTTP 404 Not Found.

Business-rule conflicts return HTTP 409 Conflict with an understandable error message.

Registration ownership is enforced using the authenticated participant identity.

Participants can retrieve only their own registrations.

## Capacity and Concurrent Registration Protection

Registration operations use database transactions with Read Committed isolation.

The service obtains an exclusive lock on the relevant course row using SELECT FOR UPDATE before checking registration eligibility and available capacity.

The active registration count is checked while the course row is locked.

The registration is saved and the transaction is committed before the lock is released.

Concurrent registration requests for the same course therefore coordinate through the same database row lock.

Course updates, course deletion and registration cancellation also acquire the relevant course row lock to coordinate changes affecting capacity.

A database-level unique composite index provides additional protection against duplicate active registrations.

A manual concurrency test with two different participants competing for one available seat produced one successful registration and one HTTP 409 Conflict response.

The final database state contained exactly one active registration for the course.

Automated concurrency testing is still pending.

## Registration Cancellation

Registration cancellation is implemented as a logical cancellation rather than immediate physical deletion.

The cancelled_at_utc timestamp records when a registration was cancelled.

Cancelled registrations no longer count towards course capacity.

The generated active_participant_user_id column becomes NULL after cancellation.

A participant can register again after cancelling a previous registration.

Repeated cancellation of an owned registration is idempotent.

The participant-specific registration list includes active and cancelled registrations.

Registration responses contain an isActive property derived from the cancellation timestamp.

## Course Capacity and Deletion Protection

Course responses include:

- maxParticipants
- activeRegistrations
- availableSeats

Available seats are calculated from course capacity minus active registrations.

Cancelled registrations are excluded from the active registration count.

An instructor cannot reduce course capacity below the number of active registrations.

A course with active registrations cannot be deleted.

These business-rule violations return HTTP 409 Conflict.

When a course has no active registrations, its owner can delete it.

Cancelled registration records associated with the course are removed within the same transaction before the course is deleted.

This is an implementation decision that allows course deletion while maintaining foreign key integrity. Cancelled registration history is therefore not retained after the associated course is deleted.

Additional manual and automated tests for these rules are planned.

## Error Handling and Logging

Global exception-handling middleware converts expected business exceptions into ProblemDetails responses.

Business exceptions contain an HTTP status code and an understandable error message.

Unexpected exceptions return HTTP 500 Internal Server Error with a generic message.

Unexpected exception details and stack traces are not exposed to API clients.

Structured warning and error logs include request trace identifiers.

Unexpected exception logging records the exception type without logging the raw exception message.

Further review of application logging and consistency across all HTTP error responses is planned.

## Database Migration - Course Ownership

Course ownership was introduced using two migrations:

1. 20261201195112_AddCourseOwnership
2. 20261201204544_RequireCourseOwnership

The first migration adds a nullable InstructorId foreign key to the original Courses table.

The second migration makes InstructorId mandatory.

For an existing database containing courses, apply the first migration, assign each existing course to a valid instructor account, and verify that no courses have a NULL InstructorId before applying the second migration.

Existing course ownership must be assigned according to the actual instructor responsible for each course.

The complete migration chain on a fresh empty database still requires verification.

## Database Migration - Course Location and Status

Migration:

20261202171705_AddCourseLocationAndStatus

This migration introduces the Location and Status fields to the original Courses table.

Existing courses require valid locations and appropriate publication statuses.

Existing date values must be reviewed before adopting UTC handling.

The existing local test courses were manually updated with valid locations, publication statuses and UTC dates.

These local test data changes are not part of the migration.

## Database Migration - ER Diagram Alignment

Migration:

20261202233203_AlignDatabaseWithErDiagram

This migration aligns the central database tables and fields with the exam ER diagram.

The migration:

- Converts existing course identifiers to UUIDs.
- Preserves existing user identifiers.
- Combines first and last names into display names.
- Preserves existing password hashes.
- Preserves existing course ownership.
- Introduces UTC creation and update timestamps.
- Renames central tables and columns.
- Converts course publication status to a MySQL ENUM.
- Removes the Price field.
- Creates the registrations table.
- Creates registration foreign keys and indexes.
- Creates the generated active participant column.

Historical creation and update timestamps were unavailable for existing records, so migration-time UTC timestamps were used.

Existing course identifiers are replaced with newly generated UUIDs.

A database backup was created before applying the migration.

The migration was first applied to a separate test database restored from the backup.

Authentication, course CRUD operations and course ownership were tested against the migrated test database before migrating the main development database.

The main development database was subsequently migrated and verified.

An older local test account without a role was manually assigned the Participant role.

This local role correction is not part of the migration.

The migration does not support automatic downgrade because some original data cannot be reconstructed. Recovery requires restoring a suitable database backup.

## Security

Database credentials and JWT signing keys are stored outside the source code using .NET User Secrets during local development.

Sensitive configuration, database backups, password hashes and authentication tokens must not be committed to GitHub.

Public user registration assigns the Participant role.

Instructor privileges are not assigned through public user registration.

A final credential and dependency security review is planned before submission.

## Manual Testing

The following functionality has been manually tested using Swagger:

- User authentication and role-based authorization
- Course CRUD operations
- Course ownership enforcement
- Draft and cancelled course visibility
- Filtering of past courses
- Instructor-specific course listing
- UTC date conversion
- Missing timezone validation
- Invalid date order validation
- Empty location validation
- Invalid publication status validation
- Course deletion and verification
- Course operations using UUID identifiers
- Authentication after database migration
- Course ownership after database migration
- Successful participant course registration
- Participant registration listing
- Registration cancellation
- Available seat calculation
- Registration rejection when a course is full
- Re-registration after cancellation
- Course deletion rejection when active registrations exist

A manual concurrent registration test was performed using PowerShell and two authenticated participants competing for the last available seat.

The test returned one HTTP 201 Created response and one HTTP 409 Conflict response.

Database verification using MySQL queries confirmed that the course capacity was not exceeded.

This manual test demonstrates the expected behavior for the tested scenario but does not replace automated concurrency testing.

## Build and Migration Verification

The application builds successfully with zero warnings and zero errors.

Entity Framework Core reports no pending model changes since the latest migration.

## Remaining Work

- Complete remaining registration business-rule tests
- Verify registration ownership and authorization regression cases
- Verify course capacity reduction protection
- Verify course deletion after all registrations are cancelled
- Verify the complete migration chain on a fresh database
- Health check endpoint
- Rate limiting
- Complete structured application logging review
- Consistent HTTP error response review
- Swagger authorization documentation improvements
- Automated unit tests
- Automated integration tests
- Automated concurrency tests
- Final credential and dependency security review
- API request examples
- Complete setup and execution instructions
- AI usage reflection
- Final exam demonstration and submission

## Project Status

Currently under development.

Core course management, authentication, authorization and participant registration functionality are implemented.

Further testing, operational requirements and final documentation remain in progress.
