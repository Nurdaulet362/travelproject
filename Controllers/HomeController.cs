using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TravelProject.Models;

namespace TravelProject.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View(new HomeIndexViewModel
        {
            Destinations = DestinationCatalog.GetAll(),
            IsAuthenticated = User.Identity?.IsAuthenticated == true,
            CurrentUserName = User.Identity?.Name ?? string.Empty
        });
    }

    [HttpGet("destinations/{slug}")]
    public IActionResult Destination(string slug)
    {
        var destination = DestinationCatalog.FindBySlug(slug);
        if (destination is null)
        {
            return NotFound();
        }

        return View(destination);
    }

    public IActionResult Privacy()
    {
        var viewModel = new PrivacyPageViewModel();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SendFeedback([Bind(Prefix = "Feedback")] FeedbackFormModel feedback)
    {
        if (!ModelState.IsValid)
        {
            return View("Privacy", new PrivacyPageViewModel
            {
                Feedback = feedback
            });
        }

        TempData["FeedbackSuccess"] = "Хабарыңыз қабылданды. Жақын уақытта жауап береміз.";
        return RedirectToAction(nameof(Privacy));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RegisterInterest([Bind(Prefix = "Registration")] RegistrationFormModel registration)
    {
        if (!ModelState.IsValid)
        {
            return View("Privacy", new PrivacyPageViewModel
            {
                Registration = registration
            });
        }

        TempData["RegistrationSuccess"] = "Тіркелу өтінімі қабылданды. Менеджер сізбен байланысады.";
        return RedirectToAction(nameof(Privacy));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
