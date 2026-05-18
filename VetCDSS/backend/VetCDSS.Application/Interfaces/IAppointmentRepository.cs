namespace VetCDSS.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Appointment>> GetByAnimalIdAsync(Guid animalId, CancellationToken ct = default);
    Task<IReadOnlyList<Appointment>> GetByVeterinarianIdAsync(Guid vetId, CancellationToken ct = default);
    Task<IReadOnlyList<Appointment>> GetUpcomingAsync(DateTime from, CancellationToken ct = default);
    Task<Appointment> AddAsync(Appointment appointment, CancellationToken ct = default);
    Task UpdateAsync(Appointment appointment, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
