using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiDocumentationApp.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveCreatedOnUpdatedOnToAllTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "UserProjectRights",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(getutcdate())");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "UserProjectRights",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "UserProjectRights",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "RefreshToken",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(getutcdate())",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "RefreshToken",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "RefreshToken",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ProjectConfiguration",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(getutcdate())");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ProjectConfiguration",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "AppConfiguration",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(getutcdate())");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "AppConfiguration",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "AppConfiguration",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "UserProjectRights");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "UserProjectRights");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "UserProjectRights");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RefreshToken");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "RefreshToken");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ProjectConfiguration");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ProjectConfiguration");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "AppConfiguration");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "AppConfiguration");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "AppConfiguration");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "RefreshToken",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "(getutcdate())");
        }
    }
}
