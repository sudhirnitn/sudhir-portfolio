namespace PortfolioWebApp.Models;

public sealed class PortfolioData
{
    public ProfileInfo Profile { get; set; } = new();
    public List<StatItem> Stats { get; set; } = [];
    public AboutInfo About { get; set; } = new();
    public List<ServiceItem> Services { get; set; } = [];
    public List<SkillCategory> SkillCategories { get; set; } = [];
    public List<ProjectItem> Projects { get; set; } = [];
    public List<ExperienceItem> Experience { get; set; } = [];
    public List<EducationItem> Education { get; set; } = [];
    public List<string> Certifications { get; set; } = [];
    public ContactInfo Contact { get; set; } = new();
}

public sealed class ProfileInfo
{
    public string FullName { get; set; } = "Your Name";
    public string BrandText { get; set; } = "DevPortfolio";
    public string Monogram { get; set; } = "YN";
    public string Greeting { get; set; } = "Hello, I'm";
    public string HeadlinePrefix { get; set; } = "Building reliable";
    public string HeadlineHighlight { get; set; } = ".NET & Web";
    public string HeadlineSuffix { get; set; } = "experiences.";
    public List<string> RotatingRoles { get; set; } = [];
    public string ShortBio { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string AvailabilityText { get; set; } = "Open to opportunities";
    public bool IsAvailable { get; set; } = true;
    public DateOnly? CareerStartDate { get; set; }
    public string Email { get; set; } = "you@example.com";
    public string Phone { get; set; } = string.Empty;
    public string ResumeUrl { get; set; } = "#";
    public List<SocialLink> SocialLinks { get; set; } = [];
    public List<string> CodeCardLines { get; set; } = [];
}

public sealed class SocialLink
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Url { get; set; } = "#";
    public string Handle { get; set; } = string.Empty;
}

public sealed class StatItem
{
    public int Value { get; set; }
    public string Suffix { get; set; } = "+";
    public string Label { get; set; } = string.Empty;
}

public sealed class AboutInfo
{
    public string Heading { get; set; } = "About Me";
    public string Subtitle { get; set; } = string.Empty;
    public List<string> Paragraphs { get; set; } = [];
    public List<HighlightItem> Highlights { get; set; } = [];
}

public sealed class HighlightItem
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public sealed class ServiceItem
{
    public string Icon { get; set; } = "code";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class SkillCategory
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = "layers";
    public List<SkillItem> Items { get; set; } = [];
}

public sealed class SkillItem
{
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
}

public sealed class ProjectItem
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "Web App";
    public string Year { get; set; } = "2026";
    public bool Featured { get; set; }
    public string Accent { get; set; } = "indigo";
    public string Summary { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Highlights { get; set; } = [];
    public List<string> TechStack { get; set; } = [];
    public string Role { get; set; } = string.Empty;
    public string LiveUrl { get; set; } = "#";
    public string RepoUrl { get; set; } = "#";
}

public sealed class ExperienceItem
{
    public string Role { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<string> Achievements { get; set; } = [];
    public List<string> Tech { get; set; } = [];
}

public sealed class EducationItem
{
    public string Degree { get; set; } = string.Empty;
    public string Institution { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}

public sealed class ContactInfo
{
    public string Heading { get; set; } = "Let's build something great";
    public string Subtitle { get; set; } = string.Empty;
    public string ResponseTime { get; set; } = "Usually replies within 24 hours";
}
