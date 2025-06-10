using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Classroom.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Annoucement_Classroom_ClassroomId",
                table: "Annoucement");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassroomResource_Classroom_ClassroomId",
                table: "ClassroomResource");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollment_Classroom_ClassroomId",
                table: "Enrollment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Enrollment",
                table: "Enrollment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClassroomResource",
                table: "ClassroomResource");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Classroom",
                table: "Classroom");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Annoucement",
                table: "Annoucement");

            migrationBuilder.RenameTable(
                name: "Enrollment",
                newName: "Enrollments");

            migrationBuilder.RenameTable(
                name: "ClassroomResource",
                newName: "ClassroomResources");

            migrationBuilder.RenameTable(
                name: "Classroom",
                newName: "Classrooms");

            migrationBuilder.RenameTable(
                name: "Annoucement",
                newName: "Announcements");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollment_ClassroomId",
                table: "Enrollments",
                newName: "IX_Enrollments_ClassroomId");

            migrationBuilder.RenameIndex(
                name: "IX_ClassroomResource_ClassroomId",
                table: "ClassroomResources",
                newName: "IX_ClassroomResources_ClassroomId");

            migrationBuilder.RenameIndex(
                name: "IX_Classroom_ClassCode",
                table: "Classrooms",
                newName: "IX_Classrooms_ClassCode_Unique");

            migrationBuilder.RenameIndex(
                name: "IX_Annoucement_ClassroomId",
                table: "Announcements",
                newName: "IX_Announcements_ClassroomId");

            migrationBuilder.AlterColumn<Guid>(
                name: "StudentId",
                table: "Enrollments",
                type: "uuid",
                nullable: false,
                comment: "Foreign key to student (Identity service)",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Enrollments",
                type: "varchar(50)",
                nullable: false,
                comment: "Enrollment status (Active, Inactive, Pending, Cancelled)",
                oldClrType: typeof(string),
                oldType: "varchar(50)");

            migrationBuilder.AlterColumn<int>(
                name: "ClassroomId",
                table: "Enrollments",
                type: "integer",
                nullable: false,
                comment: "Foreign key to classroom",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ResourceId",
                table: "ClassroomResources",
                type: "integer",
                nullable: false,
                comment: "Foreign key to resource (Resource service)",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "ClassroomId",
                table: "ClassroomResources",
                type: "integer",
                nullable: false,
                comment: "Foreign key to classroom",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Classrooms",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                comment: "Record last update timestamp",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<int>(
                name: "TeacherId",
                table: "Classrooms",
                type: "integer",
                nullable: false,
                comment: "Foreign key to teacher (Identity service)",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Classrooms",
                type: "varchar(50)",
                nullable: false,
                comment: "Classroom status (Active, Inactive, Archived)",
                oldClrType: typeof(string),
                oldType: "varchar(50)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "Classrooms",
                type: "date",
                nullable: false,
                comment: "Classroom start date",
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Classrooms",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                comment: "Classroom display name",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "Classrooms",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                comment: "Grade level (e.g., Grade 1, Grade 2)",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "Classrooms",
                type: "date",
                nullable: false,
                comment: "Classroom end date",
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Classrooms",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "Classroom description",
                oldClrType: typeof(string),
                oldType: "varchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Classrooms",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                comment: "Record creation timestamp",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "CoverImageUrl",
                table: "Classrooms",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "URL to classroom cover image",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ClassCode",
                table: "Classrooms",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                comment: "Unique classroom code for joining",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Announcements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                comment: "Announcement last update timestamp",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Announcements",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                comment: "Announcement title",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "FileUrl",
                table: "Announcements",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "Optional file attachment URL",
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Announcements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                comment: "Announcement creation timestamp",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Announcements",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: false,
                comment: "Announcement content",
                oldClrType: typeof(string),
                oldType: "varchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<int>(
                name: "ClassroomId",
                table: "Announcements",
                type: "integer",
                nullable: false,
                comment: "Foreign key to classroom",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Enrollments",
                table: "Enrollments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClassroomResources",
                table: "ClassroomResources",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Classrooms",
                table: "Classrooms",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Announcements",
                table: "Announcements",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ClassroomStudent_Unique",
                table: "Enrollments",
                columns: new[] { "ClassroomId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_Status",
                table: "Enrollments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentId",
                table: "Enrollments",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomResources_ClassroomResource_Unique",
                table: "ClassroomResources",
                columns: new[] { "ClassroomId", "ResourceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomResources_ResourceId",
                table: "ClassroomResources",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_DateRange",
                table: "Classrooms",
                columns: new[] { "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_Status",
                table: "Classrooms",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_TeacherId",
                table: "Classrooms",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_ClassroomCreatedAt",
                table: "Announcements",
                columns: new[] { "ClassroomId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_CreatedAt",
                table: "Announcements",
                column: "CreatedAt");

            migrationBuilder.AddForeignKey(
                name: "FK_Announcements_Classroom",
                table: "Announcements",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassroomResources_Classroom",
                table: "ClassroomResources",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Classroom",
                table: "Enrollments",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Announcements_Classroom",
                table: "Announcements");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassroomResources_Classroom",
                table: "ClassroomResources");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Classroom",
                table: "Enrollments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Enrollments",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_ClassroomStudent_Unique",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_Status",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_StudentId",
                table: "Enrollments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Classrooms",
                table: "Classrooms");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_DateRange",
                table: "Classrooms");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_Status",
                table: "Classrooms");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_TeacherId",
                table: "Classrooms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ClassroomResources",
                table: "ClassroomResources");

            migrationBuilder.DropIndex(
                name: "IX_ClassroomResources_ClassroomResource_Unique",
                table: "ClassroomResources");

            migrationBuilder.DropIndex(
                name: "IX_ClassroomResources_ResourceId",
                table: "ClassroomResources");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Announcements",
                table: "Announcements");

            migrationBuilder.DropIndex(
                name: "IX_Announcements_ClassroomCreatedAt",
                table: "Announcements");

            migrationBuilder.DropIndex(
                name: "IX_Announcements_CreatedAt",
                table: "Announcements");

            migrationBuilder.RenameTable(
                name: "Enrollments",
                newName: "Enrollment");

            migrationBuilder.RenameTable(
                name: "Classrooms",
                newName: "Classroom");

            migrationBuilder.RenameTable(
                name: "ClassroomResources",
                newName: "ClassroomResource");

            migrationBuilder.RenameTable(
                name: "Announcements",
                newName: "Annoucement");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_ClassroomId",
                table: "Enrollment",
                newName: "IX_Enrollment_ClassroomId");

            migrationBuilder.RenameIndex(
                name: "IX_Classrooms_ClassCode_Unique",
                table: "Classroom",
                newName: "IX_Classroom_ClassCode");

            migrationBuilder.RenameIndex(
                name: "IX_ClassroomResources_ClassroomId",
                table: "ClassroomResource",
                newName: "IX_ClassroomResource_ClassroomId");

            migrationBuilder.RenameIndex(
                name: "IX_Announcements_ClassroomId",
                table: "Annoucement",
                newName: "IX_Annoucement_ClassroomId");

            migrationBuilder.AlterColumn<Guid>(
                name: "StudentId",
                table: "Enrollment",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "Foreign key to student (Identity service)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Enrollment",
                type: "varchar(50)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldComment: "Enrollment status (Active, Inactive, Pending, Cancelled)");

            migrationBuilder.AlterColumn<int>(
                name: "ClassroomId",
                table: "Enrollment",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "Foreign key to classroom");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Classroom",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP",
                oldComment: "Record last update timestamp");

            migrationBuilder.AlterColumn<int>(
                name: "TeacherId",
                table: "Classroom",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "Foreign key to teacher (Identity service)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Classroom",
                type: "varchar(50)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldComment: "Classroom status (Active, Inactive, Archived)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "Classroom",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldComment: "Classroom start date");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Classroom",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255,
                oldComment: "Classroom display name");

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "Classroom",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldComment: "Grade level (e.g., Grade 1, Grade 2)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "Classroom",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldComment: "Classroom end date");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Classroom",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true,
                oldComment: "Classroom description");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Classroom",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP",
                oldComment: "Record creation timestamp");

            migrationBuilder.AlterColumn<string>(
                name: "CoverImageUrl",
                table: "Classroom",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "URL to classroom cover image");

            migrationBuilder.AlterColumn<string>(
                name: "ClassCode",
                table: "Classroom",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldComment: "Unique classroom code for joining");

            migrationBuilder.AlterColumn<int>(
                name: "ResourceId",
                table: "ClassroomResource",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "Foreign key to resource (Resource service)");

            migrationBuilder.AlterColumn<int>(
                name: "ClassroomId",
                table: "ClassroomResource",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "Foreign key to classroom");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Annoucement",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP",
                oldComment: "Announcement last update timestamp");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Annoucement",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255,
                oldComment: "Announcement title");

            migrationBuilder.AlterColumn<string>(
                name: "FileUrl",
                table: "Annoucement",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "Optional file attachment URL");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Annoucement",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "CURRENT_TIMESTAMP",
                oldComment: "Announcement creation timestamp");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Annoucement",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(2000)",
                oldMaxLength: 2000,
                oldComment: "Announcement content");

            migrationBuilder.AlterColumn<int>(
                name: "ClassroomId",
                table: "Annoucement",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "Foreign key to classroom");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Enrollment",
                table: "Enrollment",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Classroom",
                table: "Classroom",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClassroomResource",
                table: "ClassroomResource",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Annoucement",
                table: "Annoucement",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Annoucement_Classroom_ClassroomId",
                table: "Annoucement",
                column: "ClassroomId",
                principalTable: "Classroom",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassroomResource_Classroom_ClassroomId",
                table: "ClassroomResource",
                column: "ClassroomId",
                principalTable: "Classroom",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollment_Classroom_ClassroomId",
                table: "Enrollment",
                column: "ClassroomId",
                principalTable: "Classroom",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
