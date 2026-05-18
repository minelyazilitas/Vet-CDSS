using Microsoft.EntityFrameworkCore;

namespace VetCDSS.Infrastructure.Repositories;

public class VaccinationRepository : IVaccinationRepository
{
    private readonly VetCDSSDbContext _db;

    public VaccinationRepository(VetCDSSDbContext db) => _db = db;

    public async Task<VaccinationRecord?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.VaccinationRecords.Include(v => v.Animal).FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<IReadOnlyList<VaccinationRecord>> GetByAnimalIdAsync(Guid animalId, CancellationToken ct = default)
        => await _db.VaccinationRecords.Where(v => v.AnimalId == animalId)
                                        .OrderByDescending(v => v.AdministeredAt).ToListAsync(ct);

    public async Task<IReadOnlyList<VaccinationRecord>> GetOverdueAsync(CancellationToken ct = default)
        => await _db.VaccinationRecords
            .Include(v => v.Animal).ThenInclude(a => a.Owner).ThenInclude(o => o!.User)
            .Where(v => v.NextDueAt.HasValue && v.NextDueAt.Value < DateTime.UtcNow)
            .ToListAsync(ct);

    public async Task<VaccinationRecord> AddAsync(VaccinationRecord record, CancellationToken ct = default)
    {
        _db.VaccinationRecords.Add(record);
        await _db.SaveChangesAsync(ct);
        return record;
    }

    public async Task UpdateAsync(VaccinationRecord record, CancellationToken ct = default)
    {
        _db.VaccinationRecords.Update(record);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.VaccinationRecords.FindAsync(new object[] { id }, ct);
        if (entity is not null) { _db.VaccinationRecords.Remove(entity); await _db.SaveChangesAsync(ct); }
    }
}
