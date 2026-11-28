namespace Infrastructure.Notifications;

public class ResendOptions
{
    public const string SectionName = "Resend";

    public string ApiKey { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string FromName { get; set; } = "GreenCongelados";
    public string BaseUrl { get; set; } = "https://api.resend.com";
    public int TimeoutSeconds { get; set; } = 15;
}
