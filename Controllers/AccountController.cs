using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelProject.Data;
using TravelProject.Models;

namespace TravelProject.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly PasswordHasher<UserAccount> _passwordHasher = new();

    public AccountController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(Profile));
        }

        return View(new RegisterAccountViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterAccountViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();

        var existingUser = await _dbContext.UserAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Email == normalizedEmail);

        if (existingUser is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "Бұл email-пен аккаунт бұрыннан бар.");
            return View(model);
        }

        var user = new UserAccount
        {
            FullName = model.FullName.Trim(),
            Email = normalizedEmail,
            Phone = model.Phone.Trim()
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        try
        {
            _dbContext.UserAccounts.Add(user);
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Тіркеу кезінде база қатесі орын алды. Email бұрыннан тіркелген болуы мүмкін.");
            return View(model);
        }

        await SignInUserAsync(user);
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(Profile));
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        UserAccount? user;
        try
        {
            user = await _dbContext.UserAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(account => account.Email == email);
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty, "Базаға қосылу кезінде қате орын алды. Кейінірек қайта көріңіз.");
            return View(model);
        }

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Email немесе құпиясөз қате.");
            return View(model);
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Email немесе құпиясөз қате.");
            return View(model);
        }

        await SignInUserAsync(user);
        return RedirectToAction(nameof(Profile));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userId, out var parsedUserId))
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        var user = await _dbContext.UserAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(account => account.Id == parsedUserId);

        if (user is null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        return View(user);
    }

    private async Task SignInUserAsync(UserAccount user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(claimsIdentity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true
            });
    }
}
