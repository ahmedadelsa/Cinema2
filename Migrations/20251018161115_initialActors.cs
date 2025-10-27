using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class initialActors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Actors (Name, Img) VALUES('Leonardo DiCaprio', 'leo.jpg'),('Christian Bale', 'bale.jpg'),('Heath Ledger', 'ledger.jpg'),('Robert Downey Jr.', 'rdj.jpg'),('Chris Evans', 'evans.jpg'),('Anne Hathaway', 'anne.jpg'),('Joaquin Phoenix', 'joaquin.jpg'),('Tom Cruise', 'cruise.jpg'),('Matthew McConaughey', 'matthew.jpg'),('Rachel McAdams', 'rachel.jpg');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Actors");
        }
    }
}
