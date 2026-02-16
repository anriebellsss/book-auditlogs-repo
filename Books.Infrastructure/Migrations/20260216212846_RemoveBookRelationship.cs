using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Books.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBookRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookAuditLogs_Books_BookId",
                table: "BookAuditLogs");

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuditLogs_Books_BookId",
                table: "BookAuditLogs",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookAuditLogs_Books_BookId",
                table: "BookAuditLogs");

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuditLogs_Books_BookId",
                table: "BookAuditLogs",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id");
        }
    }
}
