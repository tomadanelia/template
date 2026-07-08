using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace final1_auth.Controllers
{
    public class SecurityController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        static Dictionary<String, String> users = new Dictionary<string, string>
        {
            {"test","123" },
            {"test2","123" }
        };

        [HttpPost]
        public IActionResult Login(String UID, String PWD)
        {
            if (users.ContainsKey(UID) && users[UID] == PWD) // UID == "test" || PWD == "123"
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, UID) };
                var claimidentity = new  ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimidentity)).Wait();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Msg = "incorrect username or password";
                return Login();

            }

        }


        public IActionResult Logout()
        {
            HttpContext.SignOutAsync().Wait();
            return RedirectToAction("Login");
        }
    }
}
