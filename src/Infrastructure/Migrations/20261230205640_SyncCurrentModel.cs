using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SyncCurrentModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "receiver_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "donation_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "hospital_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "notes",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "transaction_type",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_wallet_transactions_hospital_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                column: "hospital_id");

            migrationBuilder.AddForeignKey(
                name: "FK_wallet_transactions_hospitals_hospital_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                column: "hospital_id",
                principalSchema: "smart_blood_bank",
                principalTable: "hospitals",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_wallet_transactions_hospitals_hospital_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions");

            migrationBuilder.DropIndex(
                name: "IX_wallet_transactions_hospital_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions");

            migrationBuilder.DropColumn(
                name: "hospital_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions");

            migrationBuilder.DropColumn(
                name: "notes",
                schema: "smart_blood_bank",
                table: "wallet_transactions");

            migrationBuilder.DropColumn(
                name: "transaction_type",
                schema: "smart_blood_bank",
                table: "wallet_transactions");

            migrationBuilder.AlterColumn<Guid>(
                name: "receiver_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "donation_id",
                schema: "smart_blood_bank",
                table: "wallet_transactions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
