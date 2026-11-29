namespace TiffinService.DataEntities.Entities;

public class DailyDelivery
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateOnly DeliveryDate { get; set; }
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public Guid? CollectionRiderId { get; set; }
    public RiderProfile? CollectionRider { get; set; }

    public Guid? HubId { get; set; }
    public Hub? Hub { get; set; }

    public Guid? DeliveryRiderId { get; set; }
    public RiderProfile? DeliveryRider { get; set; }

    public DailyTiffinStatus Status { get; set; } = DailyTiffinStatus.Scheduled;

    // Assigned Crate / Bin identifier during Hub Segregation
    public string? SchoolCrateLabel { get; set; }

    // Timestamps
    public DateTime? CollectedAt { get; set; }
    public DateTime? HubReceivedAt { get; set; }
    public DateTime? HubSortedAt { get; set; }
    public DateTime? DispatchedToSchoolAt { get; set; }
    public DateTime? DeliveredAtSchoolAt { get; set; }

    public string? NotesOrFailureReason { get; set; }
    public string? SchoolReceiverName { get; set; }
}

public class AuditNotificationLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string RecipientPhone { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "DeliveryStatus"; // LowBalanceAlert, DailyPickup, DeliveredAtSchool
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;
}
