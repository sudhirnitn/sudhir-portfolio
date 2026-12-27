using System.ComponentModel.DataAnnotations;

namespace PortfolioWebApp.Models;

public sealed class ContactFormModel
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100, ErrorMessage = "Name must be under 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email must be under 150 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please add a short subject.")]
    [StringLength(150, ErrorMessage = "Subject must be under 150 characters.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please write your message.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Message should be between 10 and 2000 characters.")]
    public string Message { get; set; } = string.Empty;
}

public sealed class ContactSubmission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset SubmittedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public sealed class PortfolioViewModel
{
    public required PortfolioData Portfolio { get; init; }
    public List<string> ProjectCategories { get; init; } = [];
    public ContactFormModel ContactForm { get; init; } = new();
}

public sealed class ProjectDetailViewModel
{
    public required PortfolioData Portfolio { get; init; }
    public required ProjectItem Project { get; init; }
    public List<ProjectItem> RelatedProjects { get; init; } = [];
}
