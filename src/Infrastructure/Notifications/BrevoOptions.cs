namespace Infrastructure.Notifications;

public class BrevoOptions
{
    public const string SectionName = "Brevo";

    public string ApiKey { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string FromName { get; set; } = "GreenCongelados";
    public string BaseUrl { get; set; } = "https://api.brevo.com";
    public int TimeoutSeconds { get; set; } = 15;
}
