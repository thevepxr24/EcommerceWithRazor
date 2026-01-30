using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommercer.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AlterTableOrderPaymentIntentIdSessionId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TransactionId",
                table: "Orders",
                newName: "SessionId");

            migrationBuilder.AddColumn<string>(
                name: "PaymentIntentId",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentIntentId",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "SessionId",
                table: "Orders",
                newName: "TransactionId");
        }
    }
}
