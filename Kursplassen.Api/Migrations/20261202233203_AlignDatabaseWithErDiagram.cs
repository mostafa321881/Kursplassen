using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kursplassen.Api.Migrations
{
    public partial class AlignDatabaseWithErDiagram : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove foreign keys before changing user ID types.
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Courses_AspNetUsers_InstructorId",
                table: "Courses");

            // Preserve existing user names.
            migrationBuilder.Sql(@"
                ALTER TABLE `AspNetUsers`
                ADD COLUMN `display_name` varchar(120) NULL,
                ADD COLUMN `created_at_utc` datetime(6) NULL;
            ");

            migrationBuilder.Sql(@"
                UPDATE `AspNetUsers`
                SET `display_name` =
                    TRIM(CONCAT(`FirstName`, ' ', `LastName`)),
                    `created_at_utc` = UTC_TIMESTAMP(6);
            ");

            // Align the user table with the ER diagram.
            migrationBuilder.Sql(@"
                ALTER TABLE `AspNetUsers`
                MODIFY COLUMN `display_name` varchar(120) NOT NULL,
                MODIFY COLUMN `created_at_utc` datetime(6) NOT NULL,
                CHANGE COLUMN `Id` `id` char(36) NOT NULL,
                CHANGE COLUMN `Email` `email` varchar(254) NOT NULL,
                CHANGE COLUMN `PasswordHash` `password_hash`
                    varchar(255) NOT NULL,
                DROP COLUMN `FirstName`,
                DROP COLUMN `LastName`;
            ");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "users");

            // Align Identity foreign key column types.
            migrationBuilder.Sql(@"
                ALTER TABLE `AspNetUserClaims`
                MODIFY COLUMN `UserId` char(36) NOT NULL;
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE `AspNetUserLogins`
                MODIFY COLUMN `UserId` char(36) NOT NULL;
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE `AspNetUserRoles`
                MODIFY COLUMN `UserId` char(36) NOT NULL;
            ");

            migrationBuilder.Sql(@"
                ALTER TABLE `AspNetUserTokens`
                MODIFY COLUMN `UserId` char(36) NOT NULL;
            ");

            // Add temporary columns for course data conversion.
            migrationBuilder.Sql(@"
                ALTER TABLE `Courses`
                ADD COLUMN `new_id` char(36) NULL,
                ADD COLUMN `new_status`
                    enum('Draft','Published','Cancelled') NULL,
                ADD COLUMN `created_at_utc` datetime(6) NULL,
                ADD COLUMN `updated_at_utc` datetime(6) NULL;
            ");

            // Generate valid UUIDs and preserve course statuses.
            migrationBuilder.Sql(@"
                UPDATE `Courses`
                SET `new_id` = UUID(),
                    `new_status` = CASE `Status`
                        WHEN 0 THEN 'Draft'
                        WHEN 1 THEN 'Published'
                        WHEN 2 THEN 'Cancelled'
                        ELSE NULL
                    END,
                    `created_at_utc` = UTC_TIMESTAMP(6),
                    `updated_at_utc` = UTC_TIMESTAMP(6);
            ");

            // Remove AUTO_INCREMENT before replacing the primary key.
            migrationBuilder.Sql(@"
                ALTER TABLE `Courses`
                MODIFY COLUMN `Id` int NOT NULL;
            ");

            // Replace the old integer primary key.
            migrationBuilder.Sql(@"
                ALTER TABLE `Courses`
                DROP PRIMARY KEY,
                DROP COLUMN `Id`,
                CHANGE COLUMN `new_id` `id` char(36) NOT NULL,
                ADD PRIMARY KEY (`id`);
            ");

            // Replace the numeric status with the converted enum.
            migrationBuilder.Sql(@"
                ALTER TABLE `Courses`
                DROP COLUMN `Status`,
                CHANGE COLUMN `new_status` `status`
                    enum('Draft','Published','Cancelled') NOT NULL;
            ");

            // Align the remaining course columns.
            migrationBuilder.Sql(@"
                ALTER TABLE `Courses`
                CHANGE COLUMN `Title` `title` varchar(180) NOT NULL,
                CHANGE COLUMN `Description` `description` text NOT NULL,
                CHANGE COLUMN `StartDate` `starts_at_utc`
                    datetime(6) NOT NULL,
                CHANGE COLUMN `EndDate` `ends_at_utc`
                    datetime(6) NOT NULL,
                CHANGE COLUMN `Location` `location`
                    varchar(180) NOT NULL,
                CHANGE COLUMN `MaxParticipants` `capacity`
                    int unsigned NOT NULL,
                CHANGE COLUMN `InstructorId` `owner_user_id`
                    char(36) NOT NULL,
                MODIFY COLUMN `created_at_utc` datetime(6) NOT NULL,
                MODIFY COLUMN `updated_at_utc` datetime(6) NOT NULL,
                DROP COLUMN `Price`;
            ");

            // Rename the course table and ownership index.
            migrationBuilder.RenameTable(
                name: "Courses",
                newName: "courses");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_InstructorId",
                table: "courses",
                newName: "IX_courses_owner_user_id");

            // Restore Identity foreign key relationships.
            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_users_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_users_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_users_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_users_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            // Restore course ownership.
            migrationBuilder.AddForeignKey(
                name: "FK_courses_users_owner_user_id",
                table: "courses",
                column: "owner_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            // Create the registrations table.
            migrationBuilder.CreateTable(
                name: "registrations",
                columns: table => new
                {
                    id = table.Column<string>(
                        type: "char(36)",
                        maxLength: 36,
                        nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    course_id = table.Column<string>(
                        type: "char(36)",
                        maxLength: 36,
                        nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    participant_user_id = table.Column<string>(
                        type: "char(36)",
                        maxLength: 36,
                        nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    registered_at_utc = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: false),

                    cancelled_at_utc = table.Column<DateTime>(
                        type: "datetime(6)",
                        nullable: true),

                    active_participant_user_id = table.Column<string>(
                        type: "char(36)",
                        maxLength: 36,
                        nullable: true,
                        computedColumnSql:
                            "CASE WHEN `cancelled_at_utc` IS NULL " +
                            "THEN `participant_user_id` ELSE NULL END",
                        stored: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_registrations",
                        x => x.id);

                    table.ForeignKey(
                        name: "FK_registrations_courses_course_id",
                        column: x => x.course_id,
                        principalTable: "courses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);

                    table.ForeignKey(
                        name: "FK_registrations_users_participant_user_id",
                        column: x => x.participant_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // Index participant registrations.
            migrationBuilder.CreateIndex(
                name: "IX_registrations_participant_user_id",
                table: "registrations",
                column: "participant_user_id");

            // Prevent duplicate active registrations.
            migrationBuilder.CreateIndex(
                name: "UX_registrations_course_active_participant",
                table: "registrations",
                columns: new[]
                {
                    "course_id",
                    "active_participant_user_id"
                },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Original integer IDs, separate names and prices
            // cannot be reconstructed reliably.
            throw new NotSupportedException(
                "This migration cannot be automatically reversed " +
                "without losing data. Restore the pre-migration " +
                "database backup if rollback is required.");
        }
    }
}