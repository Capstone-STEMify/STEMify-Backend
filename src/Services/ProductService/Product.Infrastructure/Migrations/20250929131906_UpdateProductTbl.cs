using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Product.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProductTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MinLicenses",
                table: "PlanProducts",
                newName: "MinSeats");

            migrationBuilder.RenameColumn(
                name: "MaxLicenses",
                table: "PlanProducts",
                newName: "MaxSeats");

            migrationBuilder.AddColumn<int>(
                name: "AgeRangeId",
                table: "EducationalProducts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<List<int>>(
                name: "SkillIds",
                table: "EducationalProducts",
                type: "integer[]",
                nullable: false);

            migrationBuilder.AddColumn<List<int>>(
                name: "TopicIds",
                table: "EducationalProducts",
                type: "integer[]",
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgeRangeId",
                table: "EducationalProducts");

            migrationBuilder.DropColumn(
                name: "SkillIds",
                table: "EducationalProducts");

            migrationBuilder.DropColumn(
                name: "TopicIds",
                table: "EducationalProducts");

            migrationBuilder.RenameColumn(
                name: "MinSeats",
                table: "PlanProducts",
                newName: "MinLicenses");

            migrationBuilder.RenameColumn(
                name: "MaxSeats",
                table: "PlanProducts",
                newName: "MaxLicenses");
        }
    }
}
