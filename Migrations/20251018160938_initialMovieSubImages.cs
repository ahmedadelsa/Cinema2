using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class initialMovieSubImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO MovieSubImageas (Img, MovieId) VALUES('dark_knight_1.jpg', 1),('titanic_1.jpg', 2),('avengers_1.jpg', 3),('inception_1.jpg', 4),('joker_1.jpg', 5),('frozen_1.jpg', 6),('it_1.jpg', 7),('mi_1.jpg', 8),('interstellar_1.jpg', 9),('notebook_1.jpg', 10);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE MovieSubImageas");
        }
    }
}
