using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpDeskAPI.Migrations;

/// <inheritdoc />
public partial class _20261202064649_AddTechnicianAssignmentAndTicketDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Tickets_Users_UserId",
            table: "Tickets");

        migrationBuilder.DropIndex(
            name: "IX_Users_Email",
            table: "Users");

        migrationBuilder.AddColumn<int>(
            name: "AssignedTechnicianId",
            table: "Tickets",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Category",
            table: "Tickets",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<DateTime>(
            name: "CreatedAt",
            table: "Tickets",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<string>(
            name: "Priority",
            table: "Tickets",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<DateTime>(
            name: "UpdatedAt",
            table: "Tickets",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_AssignedTechnicianId",
            table: "Tickets",
            column: "AssignedTechnicianId");

        migrationBuilder.AddForeignKey(
            name: "FK_Tickets_Users_AssignedTechnicianId",
            table: "Tickets",
            column: "AssignedTechnicianId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Tickets_Users_UserId",
            table: "Tickets",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Tickets_Users_AssignedTechnicianId",
            table: "Tickets");

        migrationBuilder.DropForeignKey(
            name: "FK_Tickets_Users_UserId",
            table: "Tickets");

        migrationBuilder.DropIndex(
            name: "IX_Tickets_AssignedTechnicianId",
            table: "Tickets");

        migrationBuilder.DropColumn(
            name: "AssignedTechnicianId",
            table: "Tickets");

        migrationBuilder.DropColumn(
            name: "Category",
            table: "Tickets");

        migrationBuilder.DropColumn(
            name: "CreatedAt",
            table: "Tickets");

        migrationBuilder.DropColumn(
            name: "Priority",
            table: "Tickets");

        migrationBuilder.DropColumn(
            name: "UpdatedAt",
            table: "Tickets");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Tickets_Users_UserId",
            table: "Tickets",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
