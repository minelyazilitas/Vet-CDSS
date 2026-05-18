namespace VetCDSS.Application.Interfaces;

public interface IVaccinationRepository
{
    Task<VaccinationRecord?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<VaccinationRecord>> GetByAnimalIdAsync(Guid animalId, CancellationToken ct = default);
    Task<IReadOnlyList<VaccinationRecord>> GetOverdueAsync(CancellationToken ct = default);
    Task<VaccinationRecord> AddAsync(VaccinationRecord record, CancellationToken ct = default);
    Task UpdateAsync(VaccinationRecord record, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
