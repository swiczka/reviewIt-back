using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace review_microservice.Migrations
{
    /// <inheritdoc />
    public partial class UniqueReviewPerUserAlbum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Reviews_AppUserId_AlbumId",
                table: "Reviews",
                columns: new[] { "AppUserId", "AlbumId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reviews_AppUserId_AlbumId",
                table: "Reviews");
        }
    }
}
