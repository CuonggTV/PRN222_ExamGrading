using LionPetManagement_CuongTV.Service;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace LionPetManagement_CuongTV.Pages
{
    public class LoginModel : PageModel
    {
        public LionAccountService _accountService;
        public LoginModel() => _accountService ??= new LionAccountService();
        [BindProperty]
        public string Email { get; set; }
        [BindProperty]
        public string Password { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            var account = await _accountService.GetUserAccount(Email, Password);
            if (account != null) {
                var claim = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Email),
                    new Claim(ClaimTypes.Role, account.RoleId.ToString())
                };

                var identity = new ClaimsIdentity(claim, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                Response.Cookies.Append("EMAIL", account.Email);
                return RedirectToPage("/LionProfile/Index");
            }
            else
            {
                TempData["Message"] = "Invalid Email or Password";
            }
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Page();

        }
    }
}
