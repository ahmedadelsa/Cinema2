using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class initialCinema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO CinemaNames (Name, Img) VALUES('Cinema Cairo', 'cairo.jpg'),('Galaxy Mall', 'galaxy.jpg'),('IMAX October', 'imax.jpg'),('Renaissance', 'renaissance.jpg'),('Vox Mall Egypt', 'vox.jpg'),('City Stars Cinema', 'citystars.jpg'),('Plaza Mall Cinema', 'plaza.jpg'),('Sun City Cinema', 'suncity.jpg'),('Zamalek Cinema', 'zamalek.jpg'),('Green Plaza', 'greenplaza.jpg');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE cinemanames");
        }
    }
}
