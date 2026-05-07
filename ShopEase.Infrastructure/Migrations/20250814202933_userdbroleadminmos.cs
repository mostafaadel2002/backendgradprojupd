using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopEase.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class userdbroleadminmos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("82f8cb9f-cf67-46fc-b614-f61e233ac570"), new Guid("20c9154b-6c2d-4c2b-4254-08dddb7074ac") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("82f8cb9f-cf67-46fc-b614-f61e233ac570"), new Guid("20c9154b-6c2d-4c2b-4254-08dddb7074ac") });
        }
    }
}
