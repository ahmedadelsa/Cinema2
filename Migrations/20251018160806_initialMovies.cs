using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class initialMovies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Movies (Title, Description, Price, ShowTime, Status, MainImg, CategoryId, CinemaId)VALUES('The Dark Knight', 'Batman vs Joker', 150, '2025-10-20', 1, 'dark_knight.jpg', 1, 1),('Titanic', 'Love story on a ship', 120, '2025-10-22', 1, 'titanic.jpg', 5, 2),('Avengers', 'Superheroes unite', 200, '2025-10-25', 1, 'avengers.jpg', 6, 3),('Inception', 'Dream within a dream', 180, '2025-10-24', 1, 'inception.jpg', 3, 4),('Joker', 'A man becomes a symbol', 170, '2025-10-26', 1, 'joker.jpg', 3, 5),('Frozen', 'Animated magic adventure', 100, '2025-10-21', 1, 'frozen.jpg', 10, 6),('It', 'A terrifying clown returns', 130, '2025-10-28', 1, 'it.jpg', 4, 7),('Mission Impossible', 'Spy action adventure', 160, '2025-10-27', 1, 'mi.jpg', 1, 8),('Interstellar', 'Space and time journey', 190, '2025-10-30', 1, 'interstellar.jpg', 6, 9),('The Notebook', 'An unforgettable romance', 110, '2025-10-29', 1, 'notebook.jpg', 5, 10);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE movies");
        }
    }
}
