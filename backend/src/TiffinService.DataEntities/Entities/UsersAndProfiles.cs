namespace TiffinService.DataEntities.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? EntraObjectId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ParentProfile? ParentProfile { get; set; }
    public RiderProfile? RiderProfile { get; set; }
}

public class ParentProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string? AlternatePhone { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}

public class RiderProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public RiderType RiderType { get; set; } = RiderType.DualRole;
    public string? VehicleNumber { get; set; }
    public string? DrivingLicenseNumber { get; set; }
    public Guid? PreferredCityId { get; set; }
    public bool IsAvailable { get; set; } = true;

    public ICollection<RiderArea> AssignedAreas { get; set; } = new List<RiderArea>();
    public ICollection<DailyDelivery> AssignedPickups { get; set; } = new List<DailyDelivery>();
    public ICollection<DailyDelivery> AssignedSchoolDeliveries { get; set; } = new List<DailyDelivery>();
}

public class RiderArea
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RiderId { get; set; }
    public RiderProfile Rider { get; set; } = null!;
    public Guid AreaId { get; set; }
    public Area Area { get; set; } = null!;
}
