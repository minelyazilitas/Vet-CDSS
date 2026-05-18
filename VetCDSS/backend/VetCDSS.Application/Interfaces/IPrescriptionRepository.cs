namespace VetCDSS.Application.Interfaces;

public interface IPrescriptionRepository
{
    Task<Prescription?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Prescription>> GetByAnimalIdAsync(Guid animalId, CancellationToken ct = default);
    Task<Prescription> AddAsync(Prescription prescription, CancellationToken ct = default);
    Task UpdateAsync(Prescription prescription, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
