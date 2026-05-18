namespace VetCDSS.Domain.Entities;

public class Owner
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public ICollection<Animal> Animals { get; set; } = new List<Animal>();
}
