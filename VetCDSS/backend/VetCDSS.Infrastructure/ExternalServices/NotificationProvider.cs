namespace VetCDSS.Infrastructure.ExternalServices;

/// <summary>
/// Push notification provider — abstracts FCM / APNs / SignalR in production.
/// </summary>
public class NotificationProvider
{
    public Task SendPushAsync(string deviceToken, string title, string body, CancellationToken ct = default)
    {
        // TODO: integrate with Firebase Cloud Messaging or similar
        Console.WriteLine($"[PUSH] → {deviceToken}: {title} — {body}");
        return Task.CompletedTask;
    }
}
