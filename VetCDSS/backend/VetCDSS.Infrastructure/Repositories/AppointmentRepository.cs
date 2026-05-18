using Microsoft.EntityFrameworkCore;

namespace VetCDSS.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly VetCDSSDbContext _db;

    public AppointmentRepository(VetCDSSDbContext db) => _db = db;

    public async Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Appointments
            .Include(a => a.Animal)
            .Include(a => a.Veterinarian).ThenInclude(v => v.User)
            .Include(a => a.Clinic)
            .FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Appointment>> GetByAnimalIdAsync(Guid animalId, CancellationToken ct = default)
        => await _db.Appointments.Where(a => a.AnimalId == animalId)
                                  .OrderByDescending(a => a.ScheduledAt).ToListAsync(ct);

    public async Task<IReadOnlyList<Appointment>> GetByVeterinarianIdAsync(Guid vetId, CancellationToken ct = default)
        => await _db.Appointments.Where(a => a.VeterinarianId == vetId)
                                  .OrderBy(a => a.ScheduledAt).ToListAsync(ct);

    public async Task<IReadOnlyList<Appointment>> GetUpcomingAsync(DateTime from, CancellationToken ct = default)
        => await _db.Appointments
            .Include(a => a.Animal).ThenInclude(a => a.Owner).ThenInclude(o => o!.User)
            .Where(a => a.ScheduledAt >= from && a.Status == AppointmentStatus.Scheduled)
            .OrderBy(a => a.ScheduledAt).ToListAsync(ct);

    public async Task<Appointment> AddAsync(Appointment appointment, CancellationToken ct = default)
    {
        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync(ct);
        return appointment;
    }

    public async Task UpdateAsync(Appointment appointment, CancellationToken ct = default)
    {
        _db.Appointments.Update(appointment);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Appointments.FindAsync(new object[] { id }, ct);
        if (entity is not null) { _db.Appointments.Remove(entity); await _db.SaveChangesAsync(ct); }
    }
}
