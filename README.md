# Kursplassen

Kursplassen is a course management REST API built with ASP.NET Core and .NET 8.

## Technologies

- ASP.NET Core Web API
- Entity Framework Core
- MySQL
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

## Roles and Authorization

New users are automatically assigned the Participant role.

Instructors can create courses and update or delete courses they own.

The public course list only returns published courses that have not started.

Published course details are publicly accessible.

Draft and cancelled course details are accessible only to the instructor who owns the course.

The GET /api/courses/mine endpoint allows instructors to retrieve all their own courses, regardless of publication status or start date.

## Course Publication Status

Courses support three publication statuses:

- 0 - Draft
- 1 - Published
- 2 - Cancelled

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

## Course Validation

- Title is required.
- Description is required.
- Location is required and limited to 200 characters.
- Start and end dates are required.
- Dates must include timezone information.
- End date must be after start date.
- Maximum participants must be at least 1.
- Price cannot be negative.
- Publication status must be valid.

Invalid requests return HTTP 400 Bad Request with validation details.

## Database Migration - Course Ownership

Course ownership was introduced using two migrations:

1. 20261201195112_AddCourseOwnership
2. 20261201204544_RequireCourseOwnership

The first migration adds a nullable InstructorId foreign key to the Courses table.

The second migration makes InstructorId mandatory.

For a fresh database, the migrations can be applied normally.

For an existing database containing courses, apply the first migration, assign each existing course to a valid instructor account, and verify that no courses have a NULL InstructorId before applying the second migration.

Existing course ownership must be assigned according to the actual instructor responsible for each course.

The foreign key uses restricted deletion to prevent referenced user accounts from being deleted while they own courses.

## Database Migration - Course Location and Status

Migration:

20261202171705_AddCourseLocationAndStatus

This migration introduces the Location and Status fields to the Courses table.

Existing courses require valid locations and appropriate publication statuses.

Existing date values must be reviewed before adopting UTC handling.

The existing local test courses were manually updated with valid locations, publication statuses, and UTC dates.

These local test data changes are not part of the migration.

## Security

Database credentials and JWT signing keys are stored outside the source code using .NET User Secrets during local development.

Sensitive configuration must not be committed to GitHub.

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

## Project Status

Currently under development.
