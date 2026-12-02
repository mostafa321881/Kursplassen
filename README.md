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

## Roles and Authorization

New users are automatically assigned the Participant role.

Instructors can create courses and update or delete courses they own.

Course information is publicly accessible through GET endpoints.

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

## Security

Database credentials and JWT signing keys are stored outside the source code using .NET User Secrets during local development.

Sensitive configuration must not be committed to GitHub.

## Project Status

Currently under development.
