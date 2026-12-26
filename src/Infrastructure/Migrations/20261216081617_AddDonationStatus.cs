using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDonationStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "donation_status",
                schema: "smart_blood_bank",
                table: "donations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "donation_id",
                schema: "smart_blood_bank",
                table: "blood_units",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_blood_units_donation_id",
                schema: "smart_blood_bank",
                table: "blood_units",
                column: "donation_id");

            migrationBuilder.AddForeignKey(
                name: "FK_blood_units_donations_donation_id",
                schema: "smart_blood_bank",
                table: "blood_units",
                column: "donation_id",
                principalSchema: "smart_blood_bank",
                principalTable: "donations",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_blood_units_donations_donation_id",
                schema: "smart_blood_bank",
                table: "blood_units");

            migrationBuilder.DropIndex(
                name: "IX_blood_units_donation_id",
                schema: "smart_blood_bank",
                table: "blood_units");

            migrationBuilder.DropColumn(
                name: "donation_status",
                schema: "smart_blood_bank",
                table: "donations");

            migrationBuilder.DropColumn(
                name: "donation_id",
                schema: "smart_blood_bank",
                table: "blood_units");
        }
    }
}
