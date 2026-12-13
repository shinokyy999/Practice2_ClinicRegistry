using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signIn;
    public LoginModel(SignInManager<IdentityUser> signIn) => _signIn = signIn;

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    // Куди повернутися після входу (наприклад, /Appointments/Create)
    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public class LoginInput
    {
        [Required(ErrorMessage = "Вкажіть email.")]
        [EmailAddress(ErrorMessage = "Неправильний email.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Вкажіть пароль.")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = "";

        [Display(Name = "Запам'ятати мене")]
        public bool RememberMe { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        // Перевіряємо email і пароль. lockoutOnFailure: після 5 помилок обліковий запис блокується
        var result = await _signIn.PasswordSignInAsync(Input.Email, Input.Password,
                                                       Input.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            // LocalRedirect - тільки на адреси нашого сайту (захист від підміни ReturnUrl)
            return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/");
        }
        if (result.IsLockedOut)
            ModelState.AddModelError(string.Empty, "Забагато невдалих спроб. Спробуйте через 5 хвилин.");
        else
            ModelState.AddModelError(string.Empty, "Неправильний email або пароль.");
        return Page();
    }
}
