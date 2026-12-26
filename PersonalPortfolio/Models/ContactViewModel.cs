using System.ComponentModel.DataAnnotations;

namespace PersonalPortfolio.Models;

public class ContactViewModel
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a subject.")]
    [StringLength(150, ErrorMessage = "Subject cannot exceed 150 characters.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please write your message.")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 1500 characters.")]
    public string Message { get; set; } = string.Empty;
}

public class PortfolioViewModel
{
    public List<ProjectItem> Projects { get; set; } = new();
    public ContactViewModel Contact { get; set; } = new();
}
