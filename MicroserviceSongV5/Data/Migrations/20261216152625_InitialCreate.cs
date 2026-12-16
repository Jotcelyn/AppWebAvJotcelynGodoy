using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MicroserviceSongV5.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TBL_SONG",
                columns: table => new
                {
                    ID_SONG = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SONG_NAME = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    SONG_PATH = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    PLAYS = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBL_SONG", x => x.ID_SONG);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TBL_SONG");
        }
    }
}
