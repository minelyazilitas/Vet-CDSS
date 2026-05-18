namespace VetCDSS.Application.Interfaces;

public interface IAnimalRepository
{
    Task<Animal?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Animal>> GetAllAsync(CancellationToken ct = default);
    Task<Animal> AddAsync(Animal animal, CancellationToken ct = default);
    Task UpdateAsync(Animal animal, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
