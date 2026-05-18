using Microsoft.EntityFrameworkCore;

namespace VetCDSS.Infrastructure.Repositories;

public class PrescriptionRepository : IPrescriptionRepository
{
    private readonly VetCDSSDbContext _db;

    public PrescriptionRepository(VetCDSSDbContext db) => _db = db;

    public async Task<Prescription?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Prescriptions
            .Include(p => p.Animal)
            .Include(p => p.Drug)
            .Include(p => p.RiskAssessment)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Prescription>> GetByAnimalIdAsync(Guid animalId, CancellationToken ct = default)
        => await _db.Prescriptions.Where(p => p.AnimalId == animalId).ToListAsync(ct);

    public async Task<Prescription> AddAsync(Prescription prescription, CancellationToken ct = default)
    {
        _db.Prescriptions.Add(prescription);
        await _db.SaveChangesAsync(ct);
        return prescription;
    }

    public async Task UpdateAsync(Prescription prescription, CancellationToken ct = default)
    {
        _db.Prescriptions.Update(prescription);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Prescriptions.FindAsync(new object[] { id }, ct);
        if (entity is not null) { _db.Prescriptions.Remove(entity); await _db.SaveChangesAsync(ct); }
    }
}
