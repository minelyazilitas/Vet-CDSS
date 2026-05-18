namespace VetCDSS.Application.Services;

public class AppointmentService
{
    private readonly IAppointmentRepository _appointmentRepo;
    private readonly NotificationService _notificationService;

    public AppointmentService(
        IAppointmentRepository appointmentRepo,
        NotificationService notificationService)
    {
        _appointmentRepo = appointmentRepo;
        _notificationService = notificationService;
    }

    public async Task<Appointment> ScheduleAsync(CreateAppointmentDto dto, CancellationToken ct = default)
    {
        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            AnimalId = dto.AnimalId,
            VeterinarianId = dto.VeterinarianId,
            ClinicId = dto.ClinicId,
            ScheduledAt = dto.ScheduledAt,
            DurationMinutes = dto.DurationMinutes,
            Reason = dto.Reason,
            Notes = dto.Notes,
            Status = AppointmentStatus.Scheduled,
            CreatedAt = DateTime.UtcNow
        };

        await _appointmentRepo.AddAsync(appointment, ct);
        return appointment;
    }

    public async Task CancelAsync(Guid appointmentId, CancellationToken ct = default)
    {
        var appt = await _appointmentRepo.GetByIdAsync(appointmentId, ct)
            ?? throw new KeyNotFoundException($"Appointment {appointmentId} not found.");

        appt.Status = AppointmentStatus.Cancelled;
        await _appointmentRepo.UpdateAsync(appt, ct);
    }

    public async Task SendUpcomingRemindersAsync(CancellationToken ct = default)
    {
        var upcoming = await _appointmentRepo.GetUpcomingAsync(DateTime.UtcNow, ct);
        var in24h = upcoming.Where(a => a.ScheduledAt <= DateTime.UtcNow.AddHours(24));

        foreach (var appt in in24h)
        {
            await _notificationService.SendAsync(
                userId: appt.Animal.Owner!.UserId,
                type: NotificationType.AppointmentReminder,
                title: "Upcoming Appointment Reminder",
                message: $"Reminder: {appt.Animal.Name} has an appointment tomorrow at {appt.ScheduledAt:HH:mm}.",
                relatedEntityId: appt.Id,
                relatedEntityType: "Appointment",
                ct: ct);
        }
    }
}
