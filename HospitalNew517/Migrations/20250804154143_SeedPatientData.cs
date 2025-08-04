using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalNew517.Migrations
{
    /// <inheritdoc />
    public partial class SeedPatientData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    INSERT INTO Patients (Name, DoctorId) VALUES 
    ('Omar Khaled', 7),
    ('Ahmed Mostafa', 12),
    ('Mohamed Adel', 10),
    ('Yasser Mahmoud', 8),
    ('Tamer Nabil', 9),
    ('Hany Youssef', 11);
");


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Patient");

        }
    }
}
