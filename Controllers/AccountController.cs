using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DevPortfolio.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DevPortfolio.Controllers;

public class AccountController : Controller
{
    private readonly AdminSettings _admin;

    public AccountController(IOptions<AdminSettings> admin)
    {
        _admin = admin.Value;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Refuse to log in until a real password has been configured.
        if (string.IsNullOrWhiteSpace(_admin.Password) || _admin.Password == "CHANGE_ME")
        {
            ModelState.AddModelError("", "No admin password is set yet. See 'Protecting the admin area' in the README.");
            return View(model);
        }

        var correct = SafeEquals(model.Username, _admin.Username) && SafeEquals(model.Password, _admin.Password);
        if (!correct)
        {
            ModelState.AddModelError("", "Username or password is incorrect.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, _admin.Username),
            new(ClaimTypes.Role, "Admin")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        // Only follow local return URLs, so nobody can bounce you to another site.
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Manage", "Projects");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    // Compares in constant time so response speed does not leak how many characters matched.
    private static bool SafeEquals(string a, string b)
    {
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
    }
}
