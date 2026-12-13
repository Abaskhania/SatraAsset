using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SatraAsset.Migrations
{
    /// <inheritdoc />
    public partial class SelfDeclaration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.AddColumn<string>(
                name: "CreateAt",
                table: "MyAssetCodes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PersonelID",
                table: "MyAssetCodes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsSelfDeclaration",
                table: "AssetRecipient",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_MyAssetCodes_PersonelID",
                table: "MyAssetCodes",
                column: "PersonelID");

            migrationBuilder.AddForeignKey(
                name: "FK_MyAssetCodes_Personels_PersonelID",
                table: "MyAssetCodes",
                column: "PersonelID",
                principalTable: "Personels",
                principalColumn: "ID",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyAssetCodes_Personels_PersonelID",
                table: "MyAssetCodes");

            migrationBuilder.DropIndex(
                name: "IX_MyAssetCodes_PersonelID",
                table: "MyAssetCodes");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Personels");

            migrationBuilder.DropColumn(
                name: "CreateAt",
                table: "MyAssetCodes");

            migrationBuilder.DropColumn(
                name: "PersonelID",
                table: "MyAssetCodes");

            migrationBuilder.DropColumn(
                name: "IsSelfDeclaration",
                table: "AssetRecipient");
        }
    }
}
