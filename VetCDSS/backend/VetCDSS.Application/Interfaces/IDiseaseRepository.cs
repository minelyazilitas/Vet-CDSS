namespace VetCDSS.Application.Interfaces;

public interface IDiseaseRepository
{
    Task<Disease?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Disease>> GetAllAsync(CancellationToken ct = default);
    Task<Disease> AddAsync(Disease disease, CancellationToken ct = default);
    Task UpdateAsync(Disease disease, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
