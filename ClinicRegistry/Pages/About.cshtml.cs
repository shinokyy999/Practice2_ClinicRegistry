using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages;

public class AboutModel : PageModel
{
    // Час сервера, який покажемо на сторінці
    public string ServerTime { get; private set; } = "";

    // OnGet викликається, коли сторінку відкривають у браузері
    public void OnGet()
    {
        ServerTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }
}
