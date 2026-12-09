using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages;

// Тестова сторінка: навмисно кидає помилку,
// щоб порівняти сторінку помилки в Development і Production
public class ErrorTestModel : PageModel
{
    public void OnGet()
    {
        throw new Exception("Тест");
    }
}
