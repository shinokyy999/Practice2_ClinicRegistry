using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Account;

// Вихід - тільки POST-запитом (кнопка у меню), щоб чужий сайт не міг "розлогінити" посиланням
public class LogoutModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signIn;
    public LogoutModel(SignInManager<IdentityUser> signIn) => _signIn = signIn;

    public IActionResult OnGet() => RedirectToPage("/Index");

    public async Task<IActionResult> OnPostAsync()
    {
        await _signIn.SignOutAsync();
        TempData["Message"] = "Ви вийшли з облікового запису.";
        return RedirectToPage("/Index");
    }
}
