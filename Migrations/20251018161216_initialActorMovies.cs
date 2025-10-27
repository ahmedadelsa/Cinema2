using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class initialActorMovies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO ActorMovies (MovieId, ActorId) VALUES(1, 2), (1, 3),(2, 1), (2, 10),(3, 4), (3, 5),(4, 6), (4, 1),(5, 7), (5, 2),(6, 10),(7, 3),(8, 8),(9, 9), (9, 6),(10, 1), (10, 10);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE ActorMovies");
        }
    }
}
