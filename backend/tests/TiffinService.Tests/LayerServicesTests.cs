using System.Security.Claims;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Services;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Context;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Repositories;

namespace TiffinService.Tests;

public class LayerServicesTests
{
    private TiffinDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<TiffinDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new TiffinDbContext(options);
    }

    [Fact]
    public async Task AuthService_ResolveOrProvisionEntraUser_ShouldAutoProvisionNewUser()
    {
        using var context = GetInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var authService = new AuthService(unitOfWork);

        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("oid", "entra-oid-001"),
            new Claim("preferred_username", "ops.admin@contoso.com"),
            new Claim("name", "Ops Admin"),
            new Claim("roles", "Admin")
        }, "Bearer"));

        var result = await authService.ResolveOrProvisionEntraUserAsync(principal);

        result.IsSuccess.Should().BeTrue();
        result.Data!.EntraObjectId.Should().Be("entra-oid-001");
        result.Data.Email.Should().Be("ops.admin@contoso.com");
        result.Data.Role.Should().Be("Admin");
    }

    [Fact]
    public async Task AuthService_ResolveOrProvisionEntraUser_ShouldLinkExistingUserByEmail()
    {
        using var context = GetInMemoryDbContext();
        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@tiffin.com",
            FullName = "Operations Admin",
            PhoneNumber = "9999999999",
            Role = UserRole.Admin,
            IsActive = true
        };
        context.Users.Add(existingUser);
        await context.SaveChangesAsync();

        using var unitOfWork = new UnitOfWork(context);
        var authService = new AuthService(unitOfWork);

        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("oid", "entra-oid-linked"),
            new Claim("preferred_username", "admin@tiffin.com"),
            new Claim("name", "Operations Admin"),
            new Claim("roles", "Admin")
        }, "Bearer"));

        var result = await authService.ResolveOrProvisionEntraUserAsync(principal);

        result.IsSuccess.Should().BeTrue();
        result.Data!.Id.Should().Be(existingUser.Id);
        result.Data.EntraObjectId.Should().Be("entra-oid-linked");
    }

    [Fact]
    public async Task AuthService_ResolveOrProvisionEntraUser_MissingOid_ShouldReturnUnauthorized()
    {
        using var context = GetInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var authService = new AuthService(unitOfWork);

        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("preferred_username", "no.oid@contoso.com")
        }, "Bearer"));

        var result = await authService.ResolveOrProvisionEntraUserAsync(principal);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(ServiceStatusCode.Unauthorized);
    }

    [Fact]
    public async Task MasterService_CreateAndListCityAndArea_ShouldSucceed()
    {
        using var context = GetInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var masterService = new MasterService(unitOfWork);

        var city = await masterService.CreateCityAsync(new CreateCityRequest("Pune", "Maharashtra"));
        var areaResult = await masterService.CreateAreaAsync(new CreateAreaRequest("Kothrud", "411038", city.Id));

        areaResult.IsSuccess.Should().BeTrue();
        areaResult.Data!.CityName.Should().Be("Pune");

        var cities = await masterService.GetCitiesAsync();
        cities.Should().ContainSingle(c => c.Name == "Pune" && c.AreaCount == 1);
    }

    [Fact]
    public async Task ParentService_RegisterStudentAndGenerateQrBadge_ShouldSucceed()
    {
        using var context = GetInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var masterService = new MasterService(unitOfWork);
        var parentService = new ParentService(unitOfWork, new QrService());

        var city = await masterService.CreateCityAsync(new CreateCityRequest("Mumbai", "MH"));
        var area = (await masterService.CreateAreaAsync(new CreateAreaRequest("Bandra", "400050", city.Id))).Data!;
        var school = (await masterService.CreateSchoolAsync(new CreateSchoolRequest(
            "St. Andrews", "STA", city.Id, "Hill Rd", "Principal", "022-1234", "Gate 1", "12:00", "12:45"))).Data!;

        var parentId = Guid.NewGuid();
        var studentResult = await parentService.RegisterStudentAsync(parentId, new RegisterStudentRequest(
            "Riya Verma", school.Id, area.Id, "Class 6-A", "12", "Bandra West", null, null, null));

        studentResult.IsSuccess.Should().BeTrue();
        studentResult.Data!.SchoolCode.Should().Be("STA");
        studentResult.Data.ActiveSubscription.Should().NotBeNull();

        var badgeResult = await parentService.GetQrBadgePngAsync(studentResult.Data.Id);
        badgeResult.IsSuccess.Should().BeTrue();
        badgeResult.Data!.Length.Should().BeGreaterThan(0);
    }

    [Fact]
    public void TiffinDbContext_ShouldUseTiffinAsDefaultSchemaForAllEntities()
    {
        using var context = GetInMemoryDbContext();

        context.Model.GetDefaultSchema().Should().Be("tiffin");
        var entityTypes = context.Model.GetEntityTypes().ToList();
        entityTypes.Should().HaveCount(14);
        entityTypes.Should().OnlyContain(e => e.GetSchema() == "tiffin");
    }
}
