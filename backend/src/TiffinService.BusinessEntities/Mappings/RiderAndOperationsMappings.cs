using TiffinService.BusinessEntities.DTOs;
using TiffinService.DataEntities.Entities;

namespace TiffinService.BusinessEntities.Mappings;

public static class RiderAndOperationsMappings
{
    public static RiderDto ToDto(this RiderProfile rider) => new(
        Id: rider.Id,
        UserId: rider.UserId,
        FullName: rider.User.FullName,
        PhoneNumber: rider.User.PhoneNumber,
        Email: rider.User.Email,
        RiderType: rider.RiderType.ToString(),
        VehicleNumber: rider.VehicleNumber,
        DrivingLicenseNumber: rider.DrivingLicenseNumber,
        PreferredCityId: rider.PreferredCityId,
        PreferredCityName: null,
        IsAvailable: rider.IsAvailable,
        AssignedAreas: rider.AssignedAreas.Select(ra => new AreaDto(
            ra.Area.Id,
            ra.Area.Name,
            ra.Area.PostalCode,
            ra.Area.CityId,
            ra.Area.City.Name,
            0
        )).ToList()
    );

    public static RiderPickupItemDto ToRiderPickupItemDto(this DailyDelivery delivery) => new(
        DeliveryId: delivery.Id,
        StudentId: delivery.StudentId,
        StudentName: delivery.Student.FullName,
        GradeSection: delivery.Student.GradeSection,
        SchoolName: delivery.Student.School.Name,
        SchoolCode: delivery.Student.School.Code,
        HomeAddress: delivery.Student.HomeAddress,
        Landmark: delivery.Student.Landmark,
        ParentName: delivery.Student.Parent.User.FullName,
        ParentPhone: delivery.Student.Parent.User.PhoneNumber,
        Latitude: delivery.Student.Latitude,
        Longitude: delivery.Student.Longitude,
        Status: delivery.Status.ToString(),
        QrCodeToken: delivery.Student.QrCodeToken
    );

    public static SchoolDeliveryDispatchDto ToSchoolDispatchDto(this IGrouping<School, DailyDelivery> group) => new(
        SchoolId: group.Key.Id,
        SchoolName: group.Key.Name,
        SchoolCode: group.Key.Code,
        DropLocation: group.Key.DropLocation,
        ReadyTiffinsCount: group.Count(),
        Tiffins: group.Select(d => new SchoolTiffinItemDto(
            d.Id,
            d.Student.FullName,
            d.Student.GradeSection,
            d.Status.ToString()
        )).ToList()
    );
}
