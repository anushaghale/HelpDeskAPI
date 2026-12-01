using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HelpDeskAPI.Migrations;

/// <inheritdoc />
public partial class _20261125094114_AddUserRelationship : Migration
{
    /// <inheritdoc />

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Tickets_Users_UserId",
            table: "Tickets");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Tickets_UserId",
            table: "Tickets");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Tickets");
    }

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // 1. Create Users table first
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy",
                    NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                Name = table.Column<string>(type: "text", nullable: false),

                Email = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        // 2. Add UserId temporarily as nullable
        migrationBuilder.AddColumn<int>(
            name: "UserId",
            table: "Tickets",
            type: "integer",
            nullable: true);

        // 3. Create a placeholder user and assign existing tickets
        migrationBuilder.Sql("""
        WITH new_user AS (
            INSERT INTO "Users" ("Name", "Email")
            VALUES ('Legacy Ticket Owner', 'legacy-owner@helpdesk.local')
            RETURNING "Id"
        )
        UPDATE "Tickets"
        SET "UserId" = (SELECT "Id" FROM new_user)
        WHERE "UserId" IS NULL;
        """);

        // 4. Make UserId required
        migrationBuilder.AlterColumn<int>(
            name: "UserId",
            table: "Tickets",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        // 5. Create index
        migrationBuilder.CreateIndex(
            name: "IX_Tickets_UserId",
            table: "Tickets",
            column: "UserId");

        // 6. Create Foreign Key
        migrationBuilder.AddForeignKey(
            name: "FK_Tickets_Users_UserId",
            table: "Tickets",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}