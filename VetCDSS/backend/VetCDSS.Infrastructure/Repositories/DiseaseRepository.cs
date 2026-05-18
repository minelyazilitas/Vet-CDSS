using Microsoft.EntityFrameworkCore;

namespace VetCDSS.Infrastructure.Repositories;

public class DiseaseRepository : IDiseaseRepository
{
    private readonly VetCDSSDbContext _db;

    public DiseaseRepository(VetCDSSDbContext db) => _db = db;

    public async Task<Disease?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Diseases.Include(d => d.OrganSystem).FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<IReadOnlyList<Disease>> GetAllAsync(CancellationToken ct = default)
        => await _db.Diseases.Include(d => d.OrganSystem).ToListAsync(ct);

    public async Task<Disease> AddAsync(Disease disease, CancellationToken ct = default)
    {
        _db.Diseases.Add(disease);
        await _db.SaveChangesAsync(ct);
        return disease;
    }

    public async Task UpdateAsync(Disease disease, CancellationToken ct = default)
    {
        _db.Diseases.Update(disease);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.Diseases.FindAsync(new object[] { id }, ct);
        if (entity is not null) { _db.Diseases.Remove(entity); await _db.SaveChangesAsync(ct); }
    }
}
