namespace VetCDSS.Domain.Entities;

public class Clinic
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public ICollection<Veterinarian> Veterinarians { get; set; } = new List<Veterinarian>();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
