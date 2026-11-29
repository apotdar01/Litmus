namespace TiffinService.DataEntities.Entities;

public class City
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Area> Areas { get; set; } = new List<Area>();
    public ICollection<School> Schools { get; set; } = new List<School>();
    public ICollection<Hub> Hubs { get; set; } = new List<Hub>();
}

public class Area
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public Guid CityId { get; set; }
    public City City { get; set; } = null!;

    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<RiderArea> RiderAssignments { get; set; } = new List<RiderArea>();
}

public class School
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty; // e.g. "DPS-RKP", "ST-XAV-01"
    public Guid CityId { get; set; }
    public City City { get; set; } = null!;
    public string Address { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string DropLocation { get; set; } = "Gate 1 Main Reception";
    public TimeOnly LunchStartTime { get; set; } = new TimeOnly(12, 0);
    public TimeOnly LunchEndTime { get; set; } = new TimeOnly(12, 45);

    public ICollection<Student> Students { get; set; } = new List<Student>();
}

public class Hub
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty; // e.g. "HUB-MUM-WEST"
    public Guid CityId { get; set; }
    public City City { get; set; } = null!;
    public string Address { get; set; } = string.Empty;
    public string InchargeName { get; set; } = string.Empty;
    public string InchargePhone { get; set; } = string.Empty;
}
