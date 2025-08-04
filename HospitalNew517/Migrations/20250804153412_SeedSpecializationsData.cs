using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalNew517.Migrations
{
    /// <inheritdoc />
    public partial class SeedSpecializationsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    INSERT INTO Specializations (Name) VALUES ('Cardiology');
    INSERT INTO Specializations (Name) VALUES ('Neurology');
    INSERT INTO Specializations (Name) VALUES ('Dermatology');
    INSERT INTO Specializations (Name) VALUES ('Orthopedics');
    INSERT INTO Specializations (Name) VALUES ('Pediatrics');
    INSERT INTO Specializations (Name) VALUES ('Psychiatry');
");


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Specializations");

        }
    }
}
