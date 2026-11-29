namespace TiffinService.DataEntities.Entities;

public class Student
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ParentId { get; set; }
    public ParentProfile Parent { get; set; } = null!;
    public string FullName { get; set; } = string.Empty;
    public Guid SchoolId { get; set; }
    public School School { get; set; } = null!;
    public Guid AreaId { get; set; }
    public Area Area { get; set; } = null!;
    public string GradeSection { get; set; } = string.Empty; // e.g. "Class 7-B"
    public string? RollNumber { get; set; }
    public string HomeAddress { get; set; } = string.Empty;
    public string? Landmark { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string QrCodeToken { get; set; } = Guid.NewGuid().ToString("N");
    public bool IsActive { get; set; } = true;

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<StudentAbsence> Absences { get; set; } = new List<StudentAbsence>();
    public ICollection<DailyDelivery> Deliveries { get; set; } = new List<DailyDelivery>();
}

public class Subscription
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public string PlanName { get; set; } = "Monthly Standard (22 Days)";
    public int TotalDays { get; set; } = 22;
    public int RemainingDays { get; set; } = 22;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    public decimal PricePaid { get; set; } = 2200;
    public string? PaymentRef { get; set; }
    public bool LowBalanceAlertSent { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PaymentRecord> PaymentRecords { get; set; } = new List<PaymentRecord>();
}

public class StudentAbsence
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public DateOnly AbsenceDate { get; set; }
    public string? Reason { get; set; }
    public DateTime MarkedAt { get; set; } = DateTime.UtcNow;
}

public class PaymentRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SubscriptionId { get; set; }
    public Subscription Subscription { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Completed;
    public string PaymentMethod { get; set; } = "UPI"; // UPI, NetBanking, Card, Cash
    public string TransactionReference { get; set; } = string.Empty;
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
}
