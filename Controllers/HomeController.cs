using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortfolioWebApp.Models;
using PortfolioWebApp.Services;

namespace PortfolioWebApp.Controllers;

public sealed class HomeController : Controller
{
    private readonly IPortfolioService _portfolioService;
    private readonly IContactMessageStore _contactMessageStore;
    private readonly IEmailNotificationService _emailNotificationService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        IPortfolioService portfolioService,
        IContactMessageStore contactMessageStore,
        IEmailNotificationService emailNotificationService,
        ILogger<HomeController> logger)
    {
        _portfolioService = portfolioService;
        _contactMessageStore = contactMessageStore;
        _emailNotificationService = emailNotificationService;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var portfolio = _portfolioService.GetPortfolio();
        ViewData["Portfolio"] = portfolio;

        var viewModel = new PortfolioViewModel
        {
            Portfolio = portfolio,
            ProjectCategories = _portfolioService.GetProjectCategories()
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult SearchIndex()
    {
        var p = _portfolioService.GetPortfolio();
        var homeUrl = Url.Action(nameof(Index), "Home") ?? "/";
        var highlightsText = string.Join(' ', p.About.Highlights.Select(h => $"{h.Label} {h.Value}"));
        var items = new List<object>
        {
            new { type = "Section", title = "About Me", subtitle = p.About.Subtitle, url = $"{homeUrl}#about", keywords = $"{p.Profile.FullName} {p.Profile.ShortBio} {p.Profile.Location} {string.Join(' ', p.About.Paragraphs)} {highlightsText}", external = false },
            new { type = "Section", title = "Skills & Technologies", subtitle = "Languages, frameworks, databases, APIs & tools", url = $"{homeUrl}#skills", keywords = "skills stack tech", external = false },
            new { type = "Section", title = "Projects", subtitle = $"{p.Projects.Count} featured systems & applications", url = $"{homeUrl}#projects", keywords = "portfolio work case study", external = false },
            new { type = "Section", title = "Experience & Education", subtitle = "Career journey, NIT Nagaland & certifications", url = $"{homeUrl}#experience", keywords = "career job resume education", external = false },
            new { type = "Section", title = "Contact", subtitle = $"Reach {p.Profile.FullName} by email, phone, or message", url = $"{homeUrl}#contact", keywords = $"hire message {p.Profile.Email} {p.Profile.Phone} {p.Profile.Location}", external = false }
        };

        foreach (var h in p.About.Highlights)
        {
            items.Add(new
            {
                type = "About",
                title = $"{h.Label}: {h.Value}",
                subtitle = "Profile Highlight · About Me",
                url = $"{homeUrl}#about",
                keywords = $"{h.Label} {h.Value}",
                external = false
            });
        }

        foreach (var proj in p.Projects)
        {
            var url = Url.Action(nameof(Project), "Home", new { id = proj.Id }) ?? $"/Home/Project/{proj.Id}";
            items.Add(new
            {
                type = "Project",
                title = proj.Title,
                subtitle = $"{proj.Category} · {proj.Summary}",
                url,
                keywords = $"{proj.Description} {string.Join(' ', proj.Highlights)} {string.Join(' ', proj.TechStack)} {proj.Year}",
                external = false
            });
        }

        foreach (var cat in p.SkillCategories)
        {
            foreach (var skill in cat.Items)
            {
                items.Add(new
                {
                    type = "Skill",
                    title = skill.Name,
                    subtitle = $"{cat.Name} · {skill.Level}%",
                    url = $"{homeUrl}#skills",
                    keywords = $"{cat.Name} {skill.Name}",
                    external = false
                });
            }
        }

        foreach (var service in p.Services)
        {
            items.Add(new
            {
                type = "Service",
                title = service.Title,
                subtitle = service.Description,
                url = $"{homeUrl}#about",
                keywords = service.Description,
                external = false
            });
        }

        foreach (var exp in p.Experience)
        {
            items.Add(new
            {
                type = "Experience",
                title = $"{exp.Role} — {exp.Company}",
                subtitle = $"{exp.Period} · {exp.Location}",
                url = $"{homeUrl}#experience",
                keywords = $"{exp.Summary} {string.Join(' ', exp.Achievements)} {string.Join(' ', exp.Tech)}",
                external = false
            });
        }

        foreach (var edu in p.Education)
        {
            items.Add(new
            {
                type = "Education",
                title = edu.Institution,
                subtitle = $"{edu.Degree} · {edu.Period}",
                url = $"{homeUrl}#experience",
                keywords = $"{edu.Degree} {edu.Details}",
                external = false
            });
        }

        foreach (var cert in p.Certifications)
        {
            items.Add(new
            {
                type = "Certification",
                title = cert,
                subtitle = "Certification & Achievement",
                url = $"{homeUrl}#experience",
                keywords = cert,
                external = false
            });
        }

        foreach (var link in p.Profile.SocialLinks)
        {
            items.Add(new
            {
                type = "Contact",
                title = link.Name,
                subtitle = link.Handle,
                url = link.Url,
                keywords = $"{link.Name} {link.Handle} {p.Profile.Email} {p.Profile.Phone}",
                external = link.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            });
        }

        return Json(items);
    }

    [HttpGet]
    public IActionResult Project(string id)
    {
        var portfolio = _portfolioService.GetPortfolio();
        var project = _portfolioService.GetProjectById(id);

        if (project is null)
        {
            return NotFound();
        }

        ViewData["Portfolio"] = portfolio;

        var related = portfolio.Projects
            .Where(p => !string.Equals(p.Id, project.Id, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(p => string.Equals(p.Category, project.Category, StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(p => p.Featured)
            .Take(2)
            .ToList();

        return View(new ProjectDetailViewModel
        {
            Portfolio = portfolio,
            Project = project,
            RelatedProjects = related
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact([FromForm] ContactFormModel model, CancellationToken cancellationToken)
    {
        var isAjax = string.Equals(Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
            || Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);

        if (!ModelState.IsValid)
        {
            if (isAjax)
            {
                var errors = ModelState
                    .Where(entry => entry.Value?.Errors.Count > 0)
                    .ToDictionary(
                        entry => entry.Key,
                        entry => entry.Value!.Errors.Select(e => e.ErrorMessage).FirstOrDefault() ?? "Invalid value.");

                return BadRequest(new
                {
                    success = false,
                    message = "Please fix the highlighted fields and try again.",
                    errors
                });
            }

            TempData["ContactError"] = "Please fix the highlighted fields and try again.";
            return Redirect($"{Url.Action(nameof(Index))}#contact");
        }

        try
        {
            await _contactMessageStore.SaveAsync(model, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist contact submission from {Email}", model.Email);

            if (isAjax)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Something went wrong while saving your message. Please try emailing directly."
                });
            }

            TempData["ContactError"] = "Something went wrong while saving your message. Please try again.";
            return Redirect($"{Url.Action(nameof(Index))}#contact");
        }

        var emailSent = await _emailNotificationService.SendContactNotificationAsync(model, cancellationToken);

        var successText = emailSent
            ? $"Thanks {model.Name.Trim()}! Your message has been sent. I'll reply soon."
            : $"Thanks {model.Name.Trim()}! Your message has been received and saved. I'll get back to you soon.";

        if (isAjax)
        {
            return Ok(new { success = true, message = successText });
        }

        TempData["ContactSuccess"] = successText;
        return Redirect($"{Url.Action(nameof(Index))}#contact");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewData["Portfolio"] = _portfolioService.GetPortfolio();
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
