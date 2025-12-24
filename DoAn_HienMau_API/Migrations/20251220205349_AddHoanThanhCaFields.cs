using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_HienMau_API.Migrations
{
    /// <inheritdoc />
    public partial class AddHoanThanhCaFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DaHoanThanhCaHien",
                table: "LichHienMau",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayHoanThanhCaHien",
                table: "LichHienMau",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DaHoanThanhCaHien",
                table: "LichHienMau");

            migrationBuilder.DropColumn(
                name: "NgayHoanThanhCaHien",
                table: "LichHienMau");
        }
    }
}
