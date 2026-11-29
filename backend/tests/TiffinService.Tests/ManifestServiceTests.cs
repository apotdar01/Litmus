using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.BusinessLogicLayer.Services;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Repositories;

namespace TiffinService.Tests;

public class ManifestServiceTests
{
    private TiffinDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<TiffinDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new TiffinDbContext(options);
    }

    [Fact]
    public async Task GenerateDailyManifest_ShouldScheduleActiveStudents_AndMarkAbsences()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var mockQr = new Mock<IQrService>();
        var mockNotif = new Mock<INotificationService>();
        var service = new ManifestService(unitOfWork, mockQr.Object, mockNotif.Object);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var city = new City { Id = Guid.NewGuid(), Name = "Mumbai" };
        var area = new Area { Id = Guid.NewGuid(), Name = "Andheri", CityId = city.Id };
        var school = new School { Id = Guid.NewGuid(), Name = "St. Xavier", Code = "STX", CityId = city.Id };
        context.Cities.Add(city);
        context.Areas.Add(area);
        context.Schools.Add(school);

        var student1 = new Student { Id = Guid.NewGuid(), FullName = "Student Present", SchoolId = school.Id, AreaId = area.Id };
        var student2 = new Student { Id = Guid.NewGuid(), FullName = "Student Absent", SchoolId = school.Id, AreaId = area.Id };
        context.Students.AddRange(student1, student2);

        // Subscriptions
        context.Subscriptions.AddRange(
            new Subscription { Id = Guid.NewGuid(), StudentId = student1.Id, RemainingDays = 20, StartDate = today.AddDays(-5), EndDate = today.AddDays(15), Status = SubscriptionStatus.Active },
            new Subscription { Id = Guid.NewGuid(), StudentId = student2.Id, RemainingDays = 15, StartDate = today.AddDays(-5), EndDate = today.AddDays(15), Status = SubscriptionStatus.Active }
        );

        // Student 2 has marked absent for today
        context.StudentAbsences.Add(new StudentAbsence { Id = Guid.NewGuid(), StudentId = student2.Id, AbsenceDate = today, Reason = "Sick Leave" });

        await context.SaveChangesAsync();

        // Act
        var createdCount = await service.GenerateDailyManifestAsync(today);

        // Assert
        createdCount.Should().Be(2);

        var del1 = await context.DailyDeliveries.FirstAsync(d => d.StudentId == student1.Id && d.DeliveryDate == today);
        del1.Status.Should().Be(DailyTiffinStatus.Scheduled);

        var del2 = await context.DailyDeliveries.FirstAsync(d => d.StudentId == student2.Id && d.DeliveryDate == today);
        del2.Status.Should().Be(DailyTiffinStatus.AbsentByParent);
        del2.NotesOrFailureReason.Should().Contain("absent");
    }

    [Fact]
    public async Task ProcessHubSegregationScan_ShouldAssignSchoolCrate_AndStatusSorted()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var mockQr = new Mock<IQrService>();
        var mockNotif = new Mock<INotificationService>();
        var service = new ManifestService(unitOfWork, mockQr.Object, mockNotif.Object);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var city = new City { Id = Guid.NewGuid(), Name = "Mumbai" };
        var area = new Area { Id = Guid.NewGuid(), Name = "Andheri", CityId = city.Id };
        var school = new School { Id = Guid.NewGuid(), Name = "Delhi Public School", Code = "DPS-01", CityId = city.Id, DropLocation = "Gate 1 Desk" };
        var hub = new Hub { Id = Guid.NewGuid(), Name = "Central Hub", Code = "HUB-01", CityId = city.Id };
        var student = new Student { Id = Guid.NewGuid(), FullName = "Aarav", SchoolId = school.Id, AreaId = area.Id, QrCodeToken = "TIF_AARAV_123", GradeSection = "5-A" };

        context.Cities.Add(city);
        context.Areas.Add(area);
        context.Schools.Add(school);
        context.Hubs.Add(hub);
        context.Students.Add(student);
        await context.SaveChangesAsync();

        // Act
        var result = await service.ProcessHubSegregationScanAsync(hub.Id, "TIF_AARAV_123");

        // Assert
        result.Success.Should().BeTrue();
        result.SchoolName.Should().Be("Delhi Public School");
        result.SchoolCrateLabel.Should().Be("CRATE-DPS-01-01");
        result.TotalSortedForSchoolToday.Should().Be(1);

        var delivery = await context.DailyDeliveries.FirstAsync(d => d.StudentId == student.Id && d.DeliveryDate == today);
        delivery.Status.Should().Be(DailyTiffinStatus.SortedForSchool);
        delivery.SchoolCrateLabel.Should().Be("CRATE-DPS-01-01");
    }

    [Fact]
    public void QrService_GenerateAndValidate_ShouldSucceed()
    {
        // Arrange
        var qrService = new QrService();
        var studentId = Guid.NewGuid();

        // Act
        var token = qrService.GenerateQrToken(studentId);
        var isValid = qrService.ValidateQrToken(token, out var extractedStudentId, out _);

        // Assert
        isValid.Should().BeTrue();
        extractedStudentId.Should().Be(studentId);
    }
}
