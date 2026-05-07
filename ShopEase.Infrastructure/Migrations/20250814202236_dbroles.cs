using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShopEase.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class dbroles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Description", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("82f8cb9f-cf67-46fc-b614-f61e233ac570"), null, "Full access to manage the system", "Admin", "ADMIN" },
                    { new Guid("96bd8623-a791-4776-9166-47c528b2ebc3"), null, "Can use the application with limited permissions", "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("82f8cb9f-cf67-46fc-b614-f61e233ac570"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("96bd8623-a791-4776-9166-47c528b2ebc3"));
        }
    }
}
