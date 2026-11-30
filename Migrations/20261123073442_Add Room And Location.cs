using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SatraAsset.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomAndLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssetRoom",
                table: "MyAssetCodes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "LocationID",
                table: "MyAssetCodes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MyAssetCodes_LocationID",
                table: "MyAssetCodes",
                column: "LocationID");

            migrationBuilder.AddForeignKey(
                name: "FK_MyAssetCodes_ServiceLocations_LocationID",
                table: "MyAssetCodes",
                column: "LocationID",
                principalTable: "ServiceLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyAssetCodes_ServiceLocations_LocationID",
                table: "MyAssetCodes");

            migrationBuilder.DropIndex(
                name: "IX_MyAssetCodes_LocationID",
                table: "MyAssetCodes");

            migrationBuilder.DropColumn(
                name: "AssetRoom",
                table: "MyAssetCodes");

            migrationBuilder.DropColumn(
                name: "LocationID",
                table: "MyAssetCodes");
        }
    }
}
