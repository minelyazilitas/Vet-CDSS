using Microsoft.EntityFrameworkCore;

namespace VetCDSS.Infrastructure.Repositories;

public class RiskAssessmentRepository
{
    private readonly VetCDSSDbContext _db;

    public RiskAssessmentRepository(VetCDSSDbContext db) => _db = db;

    public async Task<RiskAssessment?> GetByPrescriptionIdAsync(Guid prescriptionId, CancellationToken ct = default)
        => await _db.RiskAssessments.FirstOrDefaultAsync(r => r.PrescriptionId == prescriptionId, ct);

    public async Task<RiskAssessment> AddAsync(RiskAssessment assessment, CancellationToken ct = default)
    {
        _db.RiskAssessments.Add(assessment);
        await _db.SaveChangesAsync(ct);
        return assessment;
    }
}
