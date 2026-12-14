#nullable disable

namespace _4EPlatForm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLookupMedalType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSeed",
                table: "Categories");

            migrationBuilder.AddColumn<Guid>(
                name: "LK_MedalTypeId",
                table: "Medals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LK_MedalType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSeed = table.Column<bool>(type: "bit", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LK_MedalType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Medals_LK_MedalTypeId",
                table: "Medals",
                column: "LK_MedalTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Medals_LK_MedalType_LK_MedalTypeId",
                table: "Medals",
                column: "LK_MedalTypeId",
                principalTable: "LK_MedalType",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Medals_LK_MedalType_LK_MedalTypeId",
                table: "Medals");

            migrationBuilder.DropTable(
                name: "LK_MedalType");

            migrationBuilder.DropIndex(
                name: "IX_Medals_LK_MedalTypeId",
                table: "Medals");

            migrationBuilder.DropColumn(
                name: "LK_MedalTypeId",
                table: "Medals");

            migrationBuilder.AddColumn<bool>(
                name: "IsSeed",
                table: "Categories",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
