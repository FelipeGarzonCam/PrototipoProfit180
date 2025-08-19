using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Prototipo180.Models;
using System.ComponentModel.DataAnnotations;

namespace Prototipo180.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signIn;
    public LoginModel(SignInManager<ApplicationUser> signIn) => _signIn = signIn;

    [BindProperty] public InputModel Input { get; set; } = new();
    public class InputModel
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var res = await _signIn.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, false);
        if (res.Succeeded) return RedirectToPage("/Index");
        ModelState.AddModelError(string.Empty, "Credenciales inválidas");
        return Page();
    }
}
