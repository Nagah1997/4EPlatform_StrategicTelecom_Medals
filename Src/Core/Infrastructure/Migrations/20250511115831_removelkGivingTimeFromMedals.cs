using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class removelkGivingTimeFromMedals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Medals_LK_Giving_time_LK_Giving_timeId",
                table: "Medals");

            migrationBuilder.DropIndex(
                name: "IX_Medals_LK_Giving_timeId",
                table: "Medals");

            migrationBuilder.DropColumn(
                name: "LK_Giving_timeId",
                table: "Medals");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LK_Giving_timeId",
                table: "Medals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Medals_LK_Giving_timeId",
                table: "Medals",
                column: "LK_Giving_timeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Medals_LK_Giving_time_LK_Giving_timeId",
                table: "Medals",
                column: "LK_Giving_timeId",
                principalTable: "LK_Giving_time",
                principalColumn: "Id");
        }
    }
}
