using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HospitalNew517.Models;
using Hospital.DataAccess;
using Microsoft.EntityFrameworkCore;
using HospitalNew517.Models.ViewModel;


namespace HospitalNew517.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private ApplicationDbContext _Context = new();

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var Appointments = _Context.Appointments.Include(e => e.Doctor).Include(e => e.Patient);
        return View(Appointments.ToList());
    }
    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Appointments(ProductFilterVM productFilterVM,int page=1)
    {
        var Appointments = _Context.Appointments.Include(e => e.Doctor).ThenInclude(e => e.Specialization).Include(e => e.Patient).AsQueryable();
        if (productFilterVM.DoctorName is not null)
        {
            Appointments = Appointments.Where(e => e.Doctor.Name.Contains(productFilterVM.DoctorName));
            ViewBag.DoctorName = productFilterVM.DoctorName;
        }
        if (productFilterVM.SpecializationId is not null)
        {
            Appointments = Appointments.Where(e => e.Doctor.SpecializationId == productFilterVM.SpecializationId);
            ViewBag.SpecializationId = productFilterVM.SpecializationId;
        }

        //pagination
        double totalPages =Math.Ceiling(Appointments.Count() / 8.0);
        int CurrentPage = page;
        ViewBag.totalPages = totalPages;
        ViewBag.CurrentPage = CurrentPage;

        Appointments = Appointments.Skip((page-1) * 2).Take(4);



        //Returned data
       var Specializations= _Context.Specializations.ToList();
        ViewBag.Specializations = Specializations;
        return View(Appointments.ToList());
    }
   
    public IActionResult Enroll(int id)
    {
        var appointment = _Context.Appointments
                .Include(e => e.Doctor) //  Õ„Ì· »Ì«‰«  «·œﬂ Ê—
                .FirstOrDefault(e => e.Id == id);
        if (appointment == null)
        {
            return NotFound();
        }

        return View(appointment);
    }
    [HttpPost]
    public IActionResult Enroll(int drId, string patientName, DateTime appointmentDate)
    {
        // ≈‰‘«¡ «·„—Ì÷ Ê—»ÿÂ »«·œﬂ Ê—
        var patient = new Patient
        {
            Name = patientName,
            DoctorId = drId // „Â„ Ãœ« ⁄·‘«‰ «· FK Ì‘ €·
        };
        _Context.Patients.Add(patient);
        _Context.SaveChanges();

        // ≈‰‘«¡ «·„Ê⁄œ
        var appointment = new Appointment
        {
            DoctorId = drId,
            PatientId = patient.Id,
            AppointmentDate = appointmentDate
        };
        _Context.Appointments.Add(appointment);
        _Context.SaveChanges();

        return RedirectToAction("Index");
    }


    public IActionResult ViewAllAppointment()
    {
        return Redirect("/Home/Index#appointments");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
