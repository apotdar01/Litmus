using TiffinService.BusinessEntities.DTOs;
using TiffinService.DataEntities.Entities;

namespace TiffinService.BusinessEntities.Mappings;

public static class ParentMappings
{
    public static SubscriptionDto ToDto(this Subscription sub) => new(
        sub.Id,
        sub.StudentId,
        sub.PlanName,
        sub.TotalDays,
        sub.RemainingDays,
        sub.StartDate.ToString("yyyy-MM-dd"),
        sub.EndDate.ToString("yyyy-MM-dd"),
        sub.Status.ToString(),
        sub.PricePaid,
        sub.RemainingDays <= 3
    );

    public static TodayDeliveryDto ToTodayDeliveryDto(this DailyDelivery delivery) => new(
        delivery.Id,
        delivery.DeliveryDate.ToString("yyyy-MM-dd"),
        delivery.Status.ToString(),
        delivery.SchoolCrateLabel,
        delivery.CollectedAt,
        delivery.HubReceivedAt,
        delivery.HubSortedAt,
        delivery.DeliveredAtSchoolAt,
        delivery.NotesOrFailureReason
    );

    public static StudentDto ToDto(this Student student, School? schoolOverride = null, Area? areaOverride = null)
    {
        var school = schoolOverride ?? student.School;
        var area = areaOverride ?? student.Area;
        var activeSub = student.Subscriptions
            .OrderByDescending(sub => sub.CreatedAt)
            .FirstOrDefault();
        var todayDel = student.Deliveries.FirstOrDefault();

        return new StudentDto(
            Id: student.Id,
            FullName: student.FullName,
            SchoolId: student.SchoolId,
            SchoolName: school?.Name ?? string.Empty,
            SchoolCode: school?.Code ?? string.Empty,
            AreaId: student.AreaId,
            AreaName: area?.Name ?? string.Empty,
            GradeSection: student.GradeSection,
            RollNumber: student.RollNumber,
            HomeAddress: student.HomeAddress,
            Landmark: student.Landmark,
            QrCodeToken: student.QrCodeToken,
            IsActive: student.IsActive,
            ActiveSubscription: activeSub?.ToDto(),
            TodayDelivery: todayDel?.ToTodayDeliveryDto()
        );
    }
}
