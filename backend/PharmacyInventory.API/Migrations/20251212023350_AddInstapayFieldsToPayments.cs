using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmacyInventory.API.Migrations
{
    /// <inheritdoc />
    public partial class AddInstapayFieldsToPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE `Payments` DROP COLUMN IF EXISTS `InstapayAmount`;");
            migrationBuilder.Sql("ALTER TABLE `Payments` DROP COLUMN IF EXISTS `InstapayPhoneNumber`;");
            migrationBuilder.Sql("ALTER TABLE `Payments` DROP COLUMN IF EXISTS `InstapayReceiptData`;");
            migrationBuilder.Sql("ALTER TABLE `Payments` DROP COLUMN IF EXISTS `InstapayReceiptFileName`;");
            migrationBuilder.Sql("ALTER TABLE `Payments` DROP COLUMN IF EXISTS `InstapayReceiptMimeType`;");
            migrationBuilder.Sql("ALTER TABLE `Payments` DROP COLUMN IF EXISTS `InstapayTransactionDate`;");

            migrationBuilder.AddColumn<decimal>(
                name: "InstapayAmount",
                table: "Payments",
                type: "decimal(12,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstapayPhoneNumber",
                table: "Payments",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<byte[]>(
                name: "InstapayReceiptData",
                table: "Payments",
                type: "longblob",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstapayReceiptFileName",
                table: "Payments",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "InstapayReceiptMimeType",
                table: "Payments",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "InstapayTransactionDate",
                table: "Payments",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InstapayAmount",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "InstapayPhoneNumber",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "InstapayReceiptData",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "InstapayReceiptFileName",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "InstapayReceiptMimeType",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "InstapayTransactionDate",
                table: "Payments");
        }
    }
}
