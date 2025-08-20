using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Prototipo180.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly ILogger<LogoutModel> _logger;

        public LogoutModel(ILogger<LogoutModel> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync(string returnUrl = "/")
        {
            _logger.LogInformation("Iniciando logout...");

            // Limpia la autenticación principal
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Limpia todas las cookies relacionadas con autenticación
            foreach (var cookie in Request.Cookies.Keys)
            {
                if (cookie.StartsWith(".AspNetCore.") || cookie.StartsWith("idsrv.") || cookie.StartsWith("Microsoft.Authentication"))
                {
                    Response.Cookies.Delete(cookie);
                }
            }

            // Limpia la sesión
            HttpContext.Session.Clear();

            _logger.LogInformation("Logout completado. Cookies y sesión limpiadas.");

            // Redirige al inicio o login
            return LocalRedirect(returnUrl);
        }
    }
}
