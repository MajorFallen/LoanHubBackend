using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoanHubAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLoanOfferIdToOffer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LoanOfferId",
                table: "Offers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoanOfferId",
                table: "Offers");
        }
    }
}
