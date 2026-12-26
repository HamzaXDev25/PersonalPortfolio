namespace PersonalPortfolio.Models;

public record ProjectItem(
    string Title,
    string Category,
    string Description,
    string[] KeyFeatures,
    string[] TechStack,
    string IconClass,
    string GitHubUrl = "#",
    string? LiveUrl = null
);
