namespace HospitalNew517.Models.ViewModel
{
    public class BookAppointmentVM
    {
        public Appointment Appointment { get; set; }

        public List<Doctor> Doctors { get; set; }

        public List<Patient> Patients { get; set; }
    }
}
