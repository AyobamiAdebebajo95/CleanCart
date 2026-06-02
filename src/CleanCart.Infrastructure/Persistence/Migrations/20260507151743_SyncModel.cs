using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleanCart.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SyncModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$11$Ql3bZbCnPAoGCHCGCHCGCOeK9vQ1234567890abcdefghijklmnop");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$11$WFH/lpvZkhrFii0sckk2IOYTAmlustfwsYXq3LrVqvqYWjpwKY.DK");
        }
    }
}
