using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalNew517.Migrations
{
    /// <inheritdoc />
    public partial class SeedAppointmentData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    INSERT INTO Appointments (AppointmentDate, DoctorId, PatientId) VALUES 
    ('2025-08-05 10:00:00', 7, 2),
    ('2025-08-06 11:30:00', 12, 3),
    ('2025-08-07 09:45:00', 10, 4),
    ('2025-08-08 14:00:00', 8, 5),
    ('2025-08-09 16:15:00', 9, 6),
    ('2025-08-10 13:30:00', 11, 7);
");


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Appointments");

        }
    }
}
