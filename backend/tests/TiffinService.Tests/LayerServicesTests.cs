using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Services;
using TiffinService.DataEntities.Context;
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
    public async Task AuthService_RegisterAndLoginParent_ShouldSucceed()
    {
        using var context = GetInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["Jwt:Secret"]).Returns("TiffinSuperSecretSigningKeyForEnterpriseAzurePlatform2026!#SecureToken123456");
        mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("TiffinServiceApi");
        mockConfig.Setup(c => c["Jwt:Audience"]).Returns("TiffinServiceClients");

        var tokenService = new TokenService(mockConfig.Object);
        var authService = new AuthService(unitOfWork, tokenService);

        var registerResult = await authService.RegisterParentAsync(new RegisterParentRequest(
            "9876543210", "Test Parent", "parent@test.com", "Secret@123", null));

        registerResult.IsSuccess.Should().BeTrue();
        registerResult.Data!.Token.Should().NotBeNullOrWhiteSpace();
        registerResult.Data.Role.Should().Be("Parent");

        var loginResult = await authService.LoginAsync(new LoginRequest("9876543210", "Secret@123"));
        loginResult.IsSuccess.Should().BeTrue();
        loginResult.Data!.UserId.Should().Be(registerResult.Data.UserId);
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
