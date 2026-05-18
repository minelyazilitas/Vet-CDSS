namespace VetCDSS.Application.Services;

public class VaccinationReminderService
{
    private readonly IVaccinationRepository _vaccinationRepo;
    private readonly NotificationService _notificationService;

    public VaccinationReminderService(
        IVaccinationRepository vaccinationRepo,
        NotificationService notificationService)
    {
        _vaccinationRepo = vaccinationRepo;
        _notificationService = notificationService;
    }

    /// <summary>
    /// Checks for overdue or upcoming vaccinations and sends reminders.
    /// Intended to be called by a background scheduler.
    /// </summary>
    public async Task SendRemindersAsync(CancellationToken ct = default)
    {
        var overdue = await _vaccinationRepo.GetOverdueAsync(ct);

        foreach (var record in overdue)
        {
            var daysOverdue = (DateTime.UtcNow - record.NextDueAt!.Value).Days;
            await _notificationService.SendAsync(
                userId: record.Animal.Owner!.UserId,
                type: NotificationType.VaccinationReminder,
                title: $"Vaccination Overdue: {record.VaccineName}",
                message: $"{record.Animal.Name}'s {record.VaccineName} vaccination is {daysOverdue} day(s) overdue.",
                relatedEntityId: record.Id,
                relatedEntityType: "VaccinationRecord",
                ct: ct);
        }
    }

    public async Task<IReadOnlyList<VaccinationRecord>> GetUpcomingAsync(
        Guid animalId, int withinDays = 30, CancellationToken ct = default)
    {
        var all = await _vaccinationRepo.GetByAnimalIdAsync(animalId, ct);
        var cutoff = DateTime.UtcNow.AddDays(withinDays);
        return all.Where(v => v.NextDueAt.HasValue && v.NextDueAt.Value <= cutoff && v.NextDueAt.Value >= DateTime.UtcNow)
                  .OrderBy(v => v.NextDueAt)
                  .ToList();
    }
}
