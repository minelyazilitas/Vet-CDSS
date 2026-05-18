namespace VetCDSS.Application.Interfaces;

public interface IDrugRepository
{
    Task<Drug?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Drug>> GetAllAsync(CancellationToken ct = default);
    Task<Drug> AddAsync(Drug drug, CancellationToken ct = default);
    Task UpdateAsync(Drug drug, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
