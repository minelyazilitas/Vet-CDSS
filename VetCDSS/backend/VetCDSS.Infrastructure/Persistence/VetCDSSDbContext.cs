using Microsoft.EntityFrameworkCore;

namespace VetCDSS.Infrastructure.Persistence;

public class VetCDSSDbContext : DbContext
{
    public VetCDSSDbContext(DbContextOptions<VetCDSSDbContext> options) : base(options) { }

    // Identity
    public DbSet<User> Users => Set<User>();
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<Clinic> Clinics => Set<Clinic>();

    // Animals
    public DbSet<Animal> Animals => Set<Animal>();
    public DbSet<Species> Species => Set<Species>();
    public DbSet<AnimalSubtype> AnimalSubtypes => Set<AnimalSubtype>();

    // Medical Records
    public DbSet<VaccinationRecord> VaccinationRecords => Set<VaccinationRecord>();
    public DbSet<MedicationRecord> MedicationRecords => Set<MedicationRecord>();
    public DbSet<ClinicalNote> ClinicalNotes => Set<ClinicalNote>();

    // Clinical Domain
    public DbSet<Disease> Diseases => Set<Disease>();
    public DbSet<OrganSystem> OrganSystems => Set<OrganSystem>();
    public DbSet<PatientCondition> PatientConditions => Set<PatientCondition>();

    // Drugs & Prescriptions
    public DbSet<Drug> Drugs => Set<Drug>();
    public DbSet<DrugRiskFactor> DrugRiskFactors => Set<DrugRiskFactor>();
    public DbSet<DrugContraindication> DrugContraindications => Set<DrugContraindication>();
    public DbSet<DrugAgeRestriction> DrugAgeRestrictions => Set<DrugAgeRestriction>();
    public DbSet<DrugOrganRisk> DrugOrganRisks => Set<DrugOrganRisk>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<RiskAssessment> RiskAssessments => Set<RiskAssessment>();

    // Scheduling & Notifications
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VetCDSSDbContext).Assembly);
    }
}
