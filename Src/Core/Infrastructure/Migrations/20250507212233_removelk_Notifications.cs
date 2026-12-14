#nullable disable

namespace _4EPlatForm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class removelk_Notifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Medals_LK_Notification_LK_NotificationId",
                table: "Medals");

            migrationBuilder.DropTable(
                name: "LK_Notification");

            migrationBuilder.DropIndex(
                name: "IX_Medals_LK_NotificationId",
                table: "Medals");

            migrationBuilder.DropColumn(
                name: "LK_NotificationId",
                table: "Medals");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LK_NotificationId",
                table: "Medals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LK_Notification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LK_Notification", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Medals_LK_NotificationId",
                table: "Medals",
                column: "LK_NotificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Medals_LK_Notification_LK_NotificationId",
                table: "Medals",
                column: "LK_NotificationId",
                principalTable: "LK_Notification",
                principalColumn: "Id");
        }
    }
}
