using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notificationService;

    public NotificationsController(NotificationService notificationService)
        => _notificationService = notificationService;

    [HttpGet("user/{userId:guid}/unread")]
    public async Task<IActionResult> GetUnread(Guid userId, CancellationToken ct)
        => Ok(await _notificationService.GetUnreadAsync(userId, ct));

    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct)
    {
        await _notificationService.MarkAsReadAsync(id, ct);
        return NoContent();
    }
}
