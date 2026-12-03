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
- Registration database model
- Database constraints for active registrations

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

The registration database structure is implemented, but registration API endpoints and business logic are not yet completed.

## Roles and Authorization

New users are automatically assigned the Participant role.

Instructors can create courses and update or delete courses they own.

The public course list only returns published courses that have not started.

Published course details are publicly accessible.

Draft and cancelled course details are accessible only to the instructor who owns the course.

The GET /api/courses/mine endpoint allows instructors to retrieve all their own courses, regardless of publication status or start date.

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

## Database Migration - Course Ownership

Course ownership was introduced using two migrations:

1. 20261201195112_AddCourseOwnership
2. 20261201204544_RequireCourseOwnership

The first migration adds a nullable InstructorId foreign key to the original Courses table.

The second migration makes InstructorId mandatory.

For a fresh database, these migrations can be applied normally.

For an existing database containing courses, apply the first migration, assign each existing course to a valid instructor account, and verify that no courses have a NULL InstructorId before applying the second migration.

Existing course ownership must be assigned according to the actual instructor responsible for each course.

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

Database verification was also performed using MySQL queries.

## Remaining Work

- Participant course registration endpoints
- Registration capacity validation
- Concurrent registration protection
- Registration cancellation and ownership
- Course deletion protection when active registrations exist
- Active registration counts and available seats
- Health check endpoint
- Rate limiting
- Structured application logging
- Automated unit and integration tests
- API request examples
- Complete setup and execution instructions
- AI usage reflection
- Final exam demonstration and submission

## Project Status

Currently under development.
