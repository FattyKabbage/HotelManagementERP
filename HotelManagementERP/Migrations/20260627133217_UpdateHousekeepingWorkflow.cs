using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelManagementERP.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHousekeepingWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CheckoutId",
                table: "HousekeepingTasks",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CheckInId",
                table: "HousekeepingTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "InspectionCompleted",
                table: "HousekeepingTasks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "InspectionDate",
                table: "HousekeepingTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InspectionRemarks",
                table: "HousekeepingTasks",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_HousekeepingTasks_CheckInId",
                table: "HousekeepingTasks",
                column: "CheckInId");

            migrationBuilder.AddForeignKey(
                name: "FK_HousekeepingTasks_CheckIns_CheckInId",
                table: "HousekeepingTasks",
                column: "CheckInId",
                principalTable: "CheckIns",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HousekeepingTasks_CheckIns_CheckInId",
                table: "HousekeepingTasks");

            migrationBuilder.DropIndex(
                name: "IX_HousekeepingTasks_CheckInId",
                table: "HousekeepingTasks");

            migrationBuilder.DropColumn(
                name: "CheckInId",
                table: "HousekeepingTasks");

            migrationBuilder.DropColumn(
                name: "InspectionCompleted",
                table: "HousekeepingTasks");

            migrationBuilder.DropColumn(
                name: "InspectionDate",
                table: "HousekeepingTasks");

            migrationBuilder.DropColumn(
                name: "InspectionRemarks",
                table: "HousekeepingTasks");

            migrationBuilder.AlterColumn<int>(
                name: "CheckoutId",
                table: "HousekeepingTasks",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
