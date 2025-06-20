using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Classroom.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FirstMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Course",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, comment: "Course title"),
                    ImageUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, comment: "Optional file attachment URL"),
                    Slug = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, comment: "Course slug"),
                    Description = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false, comment: "Course Description"),
                    Duration = table.Column<int>(type: "integer", nullable: false),
                    AgeRangeLabel = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, comment: "Age range"),
                    Status = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "Name of the student"),
                    StudentEmail = table.Column<string>(type: "text", nullable: false),
                    StudentImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "URL of the student's image")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Teacher",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "Name of the teacher"),
                    Email = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "URL of the teacher's image")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teacher", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Classroom",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, comment: "Classroom display name"),
                    Grade = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, comment: "Grade level (e.g., Grade 1, Grade 2)"),
                    Description = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true, comment: "Classroom description"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Record creation timestamp"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Record last update timestamp"),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false, comment: "Classroom start date"),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false, comment: "Classroom end date"),
                    TeacherId = table.Column<Guid>(type: "uuid", nullable: false, comment: "Foreign key to teacher (Identity service)"),
                    ClassCode = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, comment: "Unique classroom code for joining"),
                    CoverImageUrl = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, comment: "URL to classroom cover image"),
                    Status = table.Column<string>(type: "varchar(50)", nullable: false, comment: "Classroom status (Active, Inactive, Archived)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classroom", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classrooms_Teacher",
                        column: x => x.TeacherId,
                        principalTable: "Teacher",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Announcement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClassroomId = table.Column<int>(type: "integer", nullable: false, comment: "Foreign key to classroom"),
                    Title = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, comment: "Announcement title"),
                    Content = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false, comment: "Announcement content"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Announcement creation timestamp"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Announcement last update timestamp"),
                    FileUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, comment: "Optional file attachment URL")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Announcements_Classroom",
                        column: x => x.ClassroomId,
                        principalTable: "Classroom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassroomResource",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClassroomId = table.Column<int>(type: "integer", nullable: false, comment: "Foreign key to classroom"),
                    CourseId = table.Column<int>(type: "integer", nullable: false, comment: "Foreign key to course")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassroomResource", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassroomResources_Classroom",
                        column: x => x.ClassroomId,
                        principalTable: "Classroom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassroomResources_Course",
                        column: x => x.CourseId,
                        principalTable: "Course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false, comment: "Foreign key to student (Identity service)"),
                    ClassroomId = table.Column<int>(type: "integer", nullable: false, comment: "Foreign key to classroom"),
                    EnrolledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "varchar(50)", nullable: false, comment: "Enrollment status (Active, Inactive, Pending, Cancelled)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollments_Classroom",
                        column: x => x.ClassroomId,
                        principalTable: "Classroom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Enrollments_Student",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_ClassroomCreatedAt",
                table: "Announcement",
                columns: new[] { "ClassroomId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_ClassroomId",
                table: "Announcement",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_CreatedAt",
                table: "Announcement",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_ClassCode_Unique",
                table: "Classroom",
                column: "ClassCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_DateRange",
                table: "Classroom",
                columns: new[] { "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_Status",
                table: "Classroom",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_TeacherId",
                table: "Classroom",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomResources_ClassroomId",
                table: "ClassroomResource",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomResources_ClassroomResource_Unique",
                table: "ClassroomResource",
                columns: new[] { "ClassroomId", "CourseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomResources_ResourceId",
                table: "ClassroomResource",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ClassroomId",
                table: "Enrollment",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ClassroomStudent_Unique",
                table: "Enrollment",
                columns: new[] { "ClassroomId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_Status",
                table: "Enrollment",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentId",
                table: "Enrollment",
                column: "StudentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Announcement");

            migrationBuilder.DropTable(
                name: "ClassroomResource");

            migrationBuilder.DropTable(
                name: "Enrollment");

            migrationBuilder.DropTable(
                name: "Course");

            migrationBuilder.DropTable(
                name: "Classroom");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "Teacher");
        }
    }
}
