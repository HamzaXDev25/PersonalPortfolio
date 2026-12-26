using Microsoft.AspNetCore.Mvc;
using PersonalPortfolio.Models;
using PersonalPortfolio.Services;

namespace PersonalPortfolio.Controllers;

public class HomeController : Controller
{
    private readonly IEmailService _emailService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IEmailService emailService, ILogger<HomeController> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = new PortfolioViewModel
        {
            Projects = GetProjects(),
            Contact = new ContactViewModel()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact([Bind(Prefix = "Contact")] ContactViewModel contact)
    {
        if (!ModelState.IsValid)
        {
            var invalidModel = new PortfolioViewModel
            {
                Projects = GetProjects(),
                Contact = contact
            };

            ViewBag.ScrollToContact = true;
            return View("Index", invalidModel);
        }

        try
        {
            await _emailService.SendContactEmailAsync(contact);
            TempData["SuccessMessage"] = $"Thanks, {contact.Name}! Your message has been sent to hamzaawaris24@gmail.com.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send contact form email from {Email}", contact.Email);
            var detail = ex.InnerException?.Message ?? ex.Message;
            TempData["ErrorMessage"] = $"Email could not be sent: {detail}";

            var errorModel = new PortfolioViewModel
            {
                Projects = GetProjects(),
                Contact = contact
            };

            ViewBag.ScrollToContact = true;
            return View("Index", errorModel);
        }

        return RedirectToAction(nameof(Index), null, "contact");
    }

    private static List<ProjectItem> GetProjects() => new()
    {
        new ProjectItem(
            Title: "Restaurant Management System",
            Category: "Full-Stack Web Platform",
            Description: "An end-to-end restaurant operations platform built with ASP.NET Core MVC (.NET 10) designed to streamline front-of-house ordering, kitchen coordination, and back-office inventory and billing.",
            KeyFeatures: new[]
            {
                "Digital menu management with dynamic pricing and category filtering",
                "Table reservations and real-time dine-in / takeaway order tracking",
                "Kitchen order workflow board for live preparation status updates",
                "Automated billing, invoicing, tax calculation, and daily sales reports",
                "Role-based dashboards for Admin, Manager, Waiter, and Kitchen staff"
            },
            TechStack: new[] { ".NET 10", "ASP.NET Core MVC", "C#", "EF Core", "SQL Server", "Bootstrap 5" },
            IconClass: "bi-shop-window",
            GitHubUrl: "https://github.com/HamzaXDev25"
        ),
        new ProjectItem(
            Title: "Banking Financial Software",
            Category: "Enterprise Financial Application",
            Description: "A secure, high-integrity financial management system developed in ASP.NET Core MVC (.NET 10) to handle customer accounts, double-entry transaction ledgers, loan tracking, and compliance-ready reporting.",
            KeyFeatures: new[]
            {
                "Customer onboarding, KYC profile management, and multi-account support",
                "Atomic deposit, withdrawal, and fund transfer ledger processing",
                "Loan lifecycle management with interest calculation and repayment schedules",
                "Automated financial statements, balance summaries, and exportable reports",
                "Strict role-based authentication, authorization, and full audit logging"
            },
            TechStack: new[] { ".NET 10", "ASP.NET Core MVC", "C#", "EF Core", "SQL Server", "Identity" },
            IconClass: "bi-bank2",
            GitHubUrl: "https://github.com/HamzaXDev25"
        )
    };
}
