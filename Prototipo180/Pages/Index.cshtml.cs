using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Prototipo180.Pages;

public class IndexModel : PageModel
{
    public void OnGet() { }

    public IActionResult OnPostReservarCita()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            // Si está autenticado, ir al calendario
            return RedirectToPage("/Calendar");
        }
        else
        {
            // Si no está autenticado, ir al login con redirect
            return RedirectToPage("/Account/Login", new { ReturnUrl = "/Calendar" });
        }
    }

}


