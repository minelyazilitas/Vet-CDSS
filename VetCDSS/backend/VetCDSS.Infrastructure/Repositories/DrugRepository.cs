using Microsoft.EntityFrameworkCore;

namespace VetCDSS.Infrastructure.Repositories;

public class DrugRepository : IDrugRepository
{
    private readonly VetCDSSDbContext _db;

    public DrugRepository(VetCDSSDbContext db) => _db = db;

    public async Task<Drug?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Drugs
            .Include(d => d.RiskFactors)
            .Include(d => d.Contraindications)
            .Include(d => d.AgeRestrictions)
            .Include(d => d.OrganRisks)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<IReadOnlyList<Drug>> GetAllAsync(CancellationToken ct = default)
        => await _db.Drugs.ToListAsync(ct);

    public async Task<Drug> AddAsync(Drug drug, CancellationToken ct = default)
    {
        _db.Drugs.Add(drug);
        await _db.SaveChangesAsync(ct);
        return drug;
    }

    public async Task UpdateAsync(Drug drug, CancellationToken ct = default)
    {
        _db.Drugs.Update(drug);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Drugs.FindAsync(new object[] { id }, ct);
        if (entity is not null) { _db.Drugs.Remove(entity); await _db.SaveChangesAsync(ct); }
    }
}
