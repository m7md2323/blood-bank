using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Infrastructure.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261121000000_AddDonorDeferral")]
public partial class AddDonorDeferral : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "deferral_reason",
            schema: "smart_blood_bank",
            table: "users",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "deferred_until",
            schema: "smart_blood_bank",
            table: "users",
            type: "timestamp without time zone",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "deferral_reason", schema: "smart_blood_bank", table: "users");
        migrationBuilder.DropColumn(name: "deferred_until", schema: "smart_blood_bank", table: "users");
    }
}
