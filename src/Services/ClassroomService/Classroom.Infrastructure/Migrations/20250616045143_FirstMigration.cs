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
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentName = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false,
                        comment: "Name of the student"
                    ),
                    StudentEmail = table.Column<string>(type: "text", nullable: false),
                    StudentImageUrl = table.Column<string>(
                        type: "character varying(500)",
                        maxLength: 500,
                        nullable: true,
                        comment: "URL of the student's image"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false,
                        comment: "Name of the teacher"
                    ),
                    Email = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(
                        type: "character varying(500)",
                        maxLength: 500,
                        nullable: true,
                        comment: "URL of the teacher's image"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachers", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Classrooms",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    Name = table.Column<string>(
                        type: "varchar(255)",
                        maxLength: 255,
                        nullable: false,
                        comment: "Classroom display name"
                    ),
                    Grade = table.Column<string>(
                        type: "varchar(50)",
                        maxLength: 50,
                        nullable: false,
                        comment: "Grade level (e.g., Grade 1, Grade 2)"
                    ),
                    Description = table.Column<string>(
                        type: "varchar(1000)",
                        maxLength: 1000,
                        nullable: true,
                        comment: "Classroom description"
                    ),
                    CreatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP",
                        comment: "Record creation timestamp"
                    ),
                    UpdatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP",
                        comment: "Record last update timestamp"
                    ),
                    StartDate = table.Column<DateOnly>(
                        type: "date",
                        nullable: false,
                        comment: "Classroom start date"
                    ),
                    EndDate = table.Column<DateOnly>(
                        type: "date",
                        nullable: false,
                        comment: "Classroom end date"
                    ),
                    TeacherId = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        comment: "Foreign key to teacher (Identity service)"
                    ),
                    ClassCode = table.Column<string>(
                        type: "varchar(100)",
                        maxLength: 100,
                        nullable: false,
                        comment: "Unique classroom code for joining"
                    ),
                    CoverImageUrl = table.Column<string>(
                        type: "varchar(200)",
                        maxLength: 200,
                        nullable: true,
                        comment: "URL to classroom cover image"
                    ),
                    Status = table.Column<string>(
                        type: "varchar(50)",
                        nullable: false,
                        comment: "Classroom status (Active, Inactive, Archived)"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classrooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classrooms_Teacher",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Announcements",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    ClassroomId = table.Column<int>(
                        type: "integer",
                        nullable: false,
                        comment: "Foreign key to classroom"
                    ),
                    Title = table.Column<string>(
                        type: "varchar(255)",
                        maxLength: 255,
                        nullable: false,
                        comment: "Announcement title"
                    ),
                    Content = table.Column<string>(
                        type: "varchar(2000)",
                        maxLength: 2000,
                        nullable: false,
                        comment: "Announcement content"
                    ),
                    CreatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP",
                        comment: "Announcement creation timestamp"
                    ),
                    UpdatedAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "CURRENT_TIMESTAMP",
                        comment: "Announcement last update timestamp"
                    ),
                    FileUrl = table.Column<string>(
                        type: "varchar(500)",
                        maxLength: 500,
                        nullable: true,
                        comment: "Optional file attachment URL"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Announcements_Classroom",
                        column: x => x.ClassroomId,
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ClassroomResources",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    ClassroomId = table.Column<int>(
                        type: "integer",
                        nullable: false,
                        comment: "Foreign key to classroom"
                    ),
                    ResourceId = table.Column<int>(
                        type: "integer",
                        nullable: false,
                        comment: "Foreign key to resource (Resource service)"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassroomResources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassroomResources_Classroom",
                        column: x => x.ClassroomId,
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    StudentId = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        comment: "Foreign key to student (Identity service)"
                    ),
                    ClassroomId = table.Column<int>(
                        type: "integer",
                        nullable: false,
                        comment: "Foreign key to classroom"
                    ),
                    EnrolledAt = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    Status = table.Column<string>(
                        type: "varchar(50)",
                        nullable: false,
                        comment: "Enrollment status (Active, Inactive, Pending, Cancelled)"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollments_Classroom",
                        column: x => x.ClassroomId,
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Enrollments_Student",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_ClassroomCreatedAt",
                table: "Announcements",
                columns: new[] { "ClassroomId", "CreatedAt" }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_ClassroomId",
                table: "Announcements",
                column: "ClassroomId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_CreatedAt",
                table: "Announcements",
                column: "CreatedAt"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomResources_ClassroomId",
                table: "ClassroomResources",
                column: "ClassroomId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomResources_ClassroomResource_Unique",
                table: "ClassroomResources",
                columns: new[] { "ClassroomId", "ResourceId" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomResources_ResourceId",
                table: "ClassroomResources",
                column: "ResourceId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_ClassCode_Unique",
                table: "Classrooms",
                column: "ClassCode",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_DateRange",
                table: "Classrooms",
                columns: new[] { "StartDate", "EndDate" }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_Status",
                table: "Classrooms",
                column: "Status"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_TeacherId",
                table: "Classrooms",
                column: "TeacherId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ClassroomId",
                table: "Enrollments",
                column: "ClassroomId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ClassroomStudent_Unique",
                table: "Enrollments",
                columns: new[] { "ClassroomId", "StudentId" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_Status",
                table: "Enrollments",
                column: "Status"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentId",
                table: "Enrollments",
                column: "StudentId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Announcements");

            migrationBuilder.DropTable(name: "ClassroomResources");

            migrationBuilder.DropTable(name: "Enrollments");

            migrationBuilder.DropTable(name: "Classrooms");

            migrationBuilder.DropTable(name: "Students");

            migrationBuilder.DropTable(name: "Teachers");
        }
    }
}
