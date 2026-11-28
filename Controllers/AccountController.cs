using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentPortal.Models;
using StudentPortal.ViewModels;

namespace StudentPortal.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;     // пайдаланушы құру, рөл тағайындау
    private readonly SignInManager<ApplicationUser> _signInManager; // кіру / шығу
    private readonly ILogger<AccountController> _logger;

    public AccountController(UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager, ILogger<AccountController> logger)
    {
        _userManager = userManager; _signInManager = signInManager; _logger = logger;
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Register() => View();

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);   // серверлік валидация

        var user = new ApplicationUser
        {
            UserName = model.Email, Email = model.Email,
            FirstName = model.FirstName, LastName = model.LastName
        };

        var result = await _userManager.CreateAsync(user, model.Password); // құпиясөз хэштеледі
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors)
            {
                // Email қайталанса: DuplicateUserName / DuplicateEmail
                var msg = e.Code is "DuplicateUserName" or "DuplicateEmail"
                    ? "Бұл email бұрын тіркелген."
                    : e.Description;
                ModelState.AddModelError(string.Empty, msg);
                _logger.LogWarning("Тіркелу қатесі: {Code} - {Description}", e.Code, e.Description);
            }
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, "Student"); // әдепкі рөл
        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Students");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl) : RedirectToAction("Index", "Students");

        ModelState.AddModelError(string.Empty,
            result.IsLockedOut ? "Аккаунт уақытша бұғатталды." : "Email немесе құпиясөз қате.");
        return View(model);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
