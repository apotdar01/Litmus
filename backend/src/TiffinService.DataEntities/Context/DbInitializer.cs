using Microsoft.EntityFrameworkCore;
using TiffinService.DataEntities.Entities;

namespace TiffinService.DataEntities.Context;

public static class DbInitializer
{
    public static async Task SeedAsync(TiffinDbContext context)
    {
        // On SQL Server, schema/tables are created manually via SQL script rather than EnsureCreatedAsync()
        // because EnsureCreatedAsync() skips creation if the database already contains tables from another program.
        if (!context.Database.IsSqlServer())
        {
            await context.Database.EnsureCreatedAsync();
        }

        if (await context.Users.AnyAsync())
        {
            return; // DB already seeded
        }

        // 1. Create Admin
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            PhoneNumber = "9999999999",
            FullName = "Operations Admin",
            Email = "admin@tiffin.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            IsActive = true
        };
        context.Users.Add(adminUser);

        // 2. Create City
        var city = new City
        {
            Id = Guid.NewGuid(),
            Name = "Mumbai",
            State = "Maharashtra"
        };
        context.Cities.Add(city);

        // 3. Create Areas
        var areaAndheri = new Area
        {
            Id = Guid.NewGuid(),
            Name = "Andheri East",
            PostalCode = "400069",
            CityId = city.Id
        };
        var areaPowai = new Area
        {
            Id = Guid.NewGuid(),
            Name = "Powai",
            PostalCode = "400076",
            CityId = city.Id
        };
        context.Areas.AddRange(areaAndheri, areaPowai);

        // 4. Create Schools
        var schoolStXaviers = new School
        {
            Id = Guid.NewGuid(),
            Name = "St. Xavier's High School",
            Code = "ST-XAV",
            CityId = city.Id,
            Address = "Fort / Dhobi Talao, Mumbai",
            ContactPerson = "Principal Mrs. Fernandes",
            ContactPhone = "022-22620661",
            DropLocation = "Gate 2 - Student Lunch Counter",
            LunchStartTime = new TimeOnly(12, 0),
            LunchEndTime = new TimeOnly(12, 45)
        };
        var schoolDps = new School
        {
            Id = Guid.NewGuid(),
            Name = "Delhi Public School (DPS)",
            Code = "DPS-MUM",
            CityId = city.Id,
            Address = "Palm Beach Road, Nerul",
            ContactPerson = "Supervisor Mr. Deshmukh",
            ContactPhone = "022-27703355",
            DropLocation = "Administration Porch - Tiffin Racks",
            LunchStartTime = new TimeOnly(12, 15),
            LunchEndTime = new TimeOnly(13, 0)
        };
        context.Schools.AddRange(schoolStXaviers, schoolDps);

        // 5. Create Collection Hub
        var hub = new Hub
        {
            Id = Guid.NewGuid(),
            Name = "Central Sorting Hub (Andheri Junction)",
            Code = "HUB-MUM-01",
            CityId = city.Id,
            Address = "Plot 42, MIDC Industrial Area, Andheri East",
            InchargeName = "Vikram Patil",
            InchargePhone = "9820099999"
        };
        context.Hubs.Add(hub);

        // 6. Create Riders
        var riderUser1 = new User
        {
            Id = Guid.NewGuid(),
            PhoneNumber = "9820011111",
            FullName = "Ramesh Kumar (Area Rider)",
            Email = "ramesh.rider@tiffin.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Rider@123"),
            Role = UserRole.Rider,
            IsActive = true
        };
        var riderProfile1 = new RiderProfile
        {
            Id = Guid.NewGuid(),
            UserId = riderUser1.Id,
            RiderType = RiderType.DualRole,
            VehicleNumber = "MH-02-BT-4512",
            DrivingLicenseNumber = "DL-MH02-2019-00341",
            PreferredCityId = city.Id,
            IsAvailable = true
        };
        riderUser1.RiderProfile = riderProfile1;
        context.Users.Add(riderUser1);

        // Assign Rider Ramesh to Andheri East
        var assignment1 = new RiderArea
        {
            Id = Guid.NewGuid(),
            RiderId = riderProfile1.Id,
            AreaId = areaAndheri.Id
        };
        context.RiderAreas.Add(assignment1);

        // 7. Create Parent
        var parentUser = new User
        {
            Id = Guid.NewGuid(),
            PhoneNumber = "9820033333",
            FullName = "Priya Sharma (Parent)",
            Email = "priya.sharma@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Parent@123"),
            Role = UserRole.Parent,
            IsActive = true
        };
        var parentProfile = new ParentProfile
        {
            Id = Guid.NewGuid(),
            UserId = parentUser.Id,
            AlternatePhone = "9820044444"
        };
        parentUser.ParentProfile = parentProfile;
        context.Users.Add(parentUser);

        // 8. Create Students
        var student1 = new Student
        {
            Id = Guid.NewGuid(),
            ParentId = parentProfile.Id,
            FullName = "Aarav Sharma",
            SchoolId = schoolStXaviers.Id,
            AreaId = areaAndheri.Id,
            GradeSection = "Grade 7-B",
            RollNumber = "24",
            HomeAddress = "Flat 402, Sunshine Heights, Mahakali Caves Rd, Andheri East",
            Landmark = "Near Holy Family Church",
            Latitude = 19.1215,
            Longitude = 72.8687,
            QrCodeToken = $"TIF_AARAV_STXAV_01",
            IsActive = true
        };

        var student2 = new Student
        {
            Id = Guid.NewGuid(),
            ParentId = parentProfile.Id,
            FullName = "Ananya Sharma",
            SchoolId = schoolDps.Id,
            AreaId = areaAndheri.Id,
            GradeSection = "Grade 4-A",
            RollNumber = "11",
            HomeAddress = "Flat 402, Sunshine Heights, Mahakali Caves Rd, Andheri East",
            Landmark = "Near Holy Family Church",
            Latitude = 19.1215,
            Longitude = 72.8687,
            QrCodeToken = $"TIF_ANANYA_DPS_02",
            IsActive = true
        };

        context.Students.AddRange(student1, student2);

        // 9. Create Active Subscriptions
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var sub1 = new Subscription
        {
            Id = Guid.NewGuid(),
            StudentId = student1.Id,
            PlanName = "Monthly Regular (22 Meals)",
            TotalDays = 22,
            RemainingDays = 18,
            StartDate = today.AddDays(-4),
            EndDate = today.AddDays(20),
            Status = SubscriptionStatus.Active,
            PricePaid = 2200,
            PaymentRef = "UPI-REF-9921448"
        };

        var sub2 = new Subscription
        {
            Id = Guid.NewGuid(),
            StudentId = student2.Id,
            PlanName = "Monthly Regular (22 Meals)",
            TotalDays = 22,
            RemainingDays = 3, // Low balance alert test case!
            StartDate = today.AddDays(-19),
            EndDate = today.AddDays(3),
            Status = SubscriptionStatus.Active,
            PricePaid = 2200,
            PaymentRef = "UPI-REF-8841219",
            LowBalanceAlertSent = true
        };

        context.Subscriptions.AddRange(sub1, sub2);

        // 10. Generate Initial Daily Deliveries for Today
        var del1 = new DailyDelivery
        {
            Id = Guid.NewGuid(),
            DeliveryDate = today,
            StudentId = student1.Id,
            Status = DailyTiffinStatus.Scheduled,
            CollectionRiderId = riderProfile1.Id
        };
        var del2 = new DailyDelivery
        {
            Id = Guid.NewGuid(),
            DeliveryDate = today,
            StudentId = student2.Id,
            Status = DailyTiffinStatus.Scheduled,
            CollectionRiderId = riderProfile1.Id
        };
        context.DailyDeliveries.AddRange(del1, del2);

        await context.SaveChangesAsync();
    }
}
