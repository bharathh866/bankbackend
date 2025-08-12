using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infinity_Bank.Migrations
{
    /// <inheritdoc />
    public partial class updatedacc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteRequestedOn",
                table: "Accounts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleteRequested",
                table: "Accounts",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleteRequestedOn",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "IsDeleteRequested",
                table: "Accounts");
        }
    }
}
