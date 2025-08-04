using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalNew517.Migrations
{
    /// <inheritdoc />
    public partial class SeedDoctorData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    INSERT INTO Doctors (Name, Img, SpecializationId) VALUES ('Bliss Roth', '6.png', 1);
    INSERT INTO Doctors (Name, Img, SpecializationId) VALUES ('Monro Goracci', '1.png', 3);
    INSERT INTO Doctors (Name, Img, SpecializationId) VALUES ('Jarvis Longmaid', '2.png', 2);
    INSERT INTO Doctors (Name, Img, SpecializationId) VALUES ('Derek Gorring', '2.png', 6);
    INSERT INTO Doctors (Name, Img, SpecializationId) VALUES ('Cati Batcheldor', '4.png', 4);
    INSERT INTO Doctors (Name, Img, SpecializationId) VALUES ('Evangeline Saunder', '4.png', 6);
");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Doctors");
        }
    }
}
