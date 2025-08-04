using HospitalNew517.Models;

namespace HospitalNew517.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
       
        public string Img { get; set; }
        public int SpecializationId { get; set; }
        public Specialization Specialization { get; set; }
        public ICollection<Patient> Patients { get; set; }
        public ICollection<Appointment> Appointments { get; set; }
    }
}
