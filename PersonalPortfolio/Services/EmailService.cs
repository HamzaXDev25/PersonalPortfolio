using System.Net.Http.Json;
using PersonalPortfolio.Models;

namespace PersonalPortfolio.Services;

public interface IEmailService
{
    Task SendContactEmailAsync(ContactViewModel contact);
}

public class EmailService : IEmailService
{
    private readonly HttpClient _httpClient = new();
    private const string AccessKey = "PASTE_YOUR_WEB3FORMS_ACCESS_KEY_HERE";

    public async Task SendContactEmailAsync(ContactViewModel contact)
    {
        var payload = new
        {
            access_key = AccessKey,
            subject = $"[Portfolio] {contact.Subject}",
            from_name = contact.Name,
            email = contact.Email,
            message = contact.Message
        };

        var response = await _httpClient.PostAsJsonAsync("https://api.web3forms.com/submit", payload);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Web3Forms error: {body}");
        }
    }
}
