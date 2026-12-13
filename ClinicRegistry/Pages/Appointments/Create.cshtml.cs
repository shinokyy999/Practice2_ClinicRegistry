using System.Security.Claims;
using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;

namespace ClinicRegistry.Pages.Appointments;

public class CreateModel : PageModel
{
    private readonly IAppointmentService _appointments;
    private readonly IDoctorService _doctors;

    public CreateModel(IAppointmentService appointments, IDoctorService doctors, IOptions<ClinicOptions> options)
    {
        _appointments = appointments;
        _doctors = doctors;
        Options = options.Value;
    }

    public ClinicOptions Options { get; }

    [BindProperty]
    public Appointment Appointment { get; set; } = new();

    public async Task OnGetAsync(int? doctorId)
    {
        // За замовчуванням - завтра о 09:00
        Appointment.VisitTime = DateTime.Today.AddDays(1).AddHours(9);
        if (doctorId.HasValue) Appointment.DoctorId = doctorId.Value;
        await LoadDoctorsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Власника запису беремо з cookie входу, а НЕ з форми
        Appointment.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        Appointment.UserEmail = User.Identity?.Name;

        if (ModelState.IsValid)
        {
            // Усі правила (минулий час, вихідні, години роботи, зайнятий час) - у сервісі
            string? error = await _appointments.CreateAsync(Appointment);
            if (error == null)
            {
                TempData["Message"] = $"Вас записано на {Appointment.VisitTime:dd.MM.yyyy HH:mm}.";
                return RedirectToPage("./Index");
            }
            ModelState.AddModelError("Appointment.VisitTime", error);
        }

        await LoadDoctorsAsync();
        return Page();
    }

    private async Task LoadDoctorsAsync()
    {
        ViewData["Doctors"] = new SelectList(await _doctors.GetAllAsync(), "Id", "FullTitle");
    }
}
