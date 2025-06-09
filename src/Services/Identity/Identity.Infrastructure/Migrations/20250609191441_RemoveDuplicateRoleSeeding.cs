using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDuplicateRoleSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("58c26fc1-544b-4efe-ac0d-56786955d99d"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("94d0a404-f300-410a-aa6f-f984e5b63d12"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("c0ba270d-e352-4c2a-8872-6229561c015d"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("c8216a10-6b81-491d-93d1-7ddcd51d9e58"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("58c26fc1-544b-4efe-ac0d-56786955d99d"), "a9725549-0947-4a17-9b14-e5cf7db9bea3", "Student", "STUDENT" },
                    { new Guid("94d0a404-f300-410a-aa6f-f984e5b63d12"), "f6e70de9-9088-4f77-95c1-762acbe3eeb9", "Staff", "STAFF" },
                    { new Guid("c0ba270d-e352-4c2a-8872-6229561c015d"), "029b8140-5958-4420-ab7b-6b804516eccc", "Admin", "ADMIN" },
                    { new Guid("c8216a10-6b81-491d-93d1-7ddcd51d9e58"), "154f3f8e-0746-4ccc-b442-356668de7e90", "Teacher", "TEACHER" }
                });
        }
    }
}
