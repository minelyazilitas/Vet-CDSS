using Microsoft.EntityFrameworkCore;

namespace VetCDSS.Infrastructure.Repositories;

public class AnimalRepository : IAnimalRepository
{
    private readonly VetCDSSDbContext _db;

    public AnimalRepository(VetCDSSDbContext db) => _db = db;

    public async Task<Animal?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _db.Animals
            .Include(a => a.Species)
            .Include(a => a.AnimalSubtype)
            .Include(a => a.Conditions).ThenInclude(c => c.Disease).ThenInclude(d => d.OrganSystem)
            .FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Animal>> GetAllAsync(CancellationToken ct = default)
        => await _db.Animals.Include(a => a.Species).ToListAsync(ct);

    public async Task<Animal> AddAsync(Animal animal, CancellationToken ct = default)
    {
        _db.Animals.Add(animal);
        await _db.SaveChangesAsync(ct);
        return animal;
    }

    public async Task UpdateAsync(Animal animal, CancellationToken ct = default)
    {
        _db.Animals.Update(animal);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var animal = await _db.Animals.FindAsync(new object[] { id }, ct);
        if (animal is not null)
        {
            _db.Animals.Remove(animal);
            await _db.SaveChangesAsync(ct);
        }
    }
}
