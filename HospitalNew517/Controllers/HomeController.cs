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

    public IActionResult Index(string doctorName, int? specializationId)
    {
        var doctors = _Context.Doctors.Include(d => d.Specialization).AsQueryable();
        if(doctorName is not null)
        {
            doctors = doctors.Where(e => e.Name.Contains(doctorName));
        }
        if (specializationId is not null)
        {
            doctors = doctors.Where(e => e.SpecializationId == specializationId);
        }
        return View(doctors.ToList());
    }
    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Appointments()
    {
        var Appointments = _Context.Appointments.Include(e => e.Doctor).ThenInclude(e => e.Specialization).Include(e => e.Patient);
        return View(Appointments.ToList());
    }
    public IActionResult BookAnAppointment()
    {
        var model = new BookAppointmentVM
        {
            Appointment = new Appointment(),
            Doctors = _Context.Doctors.ToList(),
            Patients = _Context.Patients.ToList()
        };

        return View(model);
    }

    [HttpPost]
    public IActionResult BookAnAppointment(BookAppointmentVM model)
    {
        if (ModelState.IsValid)
        {
            _Context.Appointments.Add(model.Appointment);
            _Context.SaveChanges();
            return RedirectToAction("Appointments"); 
        }

        model.Doctors = _Context.Doctors.ToList();
        model.Patients = _Context.Patients.ToList();
        return View(model);
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
