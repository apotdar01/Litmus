using TiffinService.DataEntities.Entities;

namespace TiffinService.RepositoryLayer.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByPhoneWithProfilesAsync(string phoneNumber, CancellationToken cancellationToken = default);
    Task<bool> PhoneExistsAsync(string phoneNumber, CancellationToken cancellationToken = default);
    Task<User?> GetByParentIdAsync(Guid parentId, CancellationToken cancellationToken = default);
}

public interface IMasterRepository
{
    Task<List<City>> GetCitiesWithCountsAsync(CancellationToken cancellationToken = default);
    Task<City?> GetCityByIdAsync(Guid cityId, CancellationToken cancellationToken = default);
    Task AddCityAsync(City city, CancellationToken cancellationToken = default);

    Task<List<Area>> GetAreasWithCityAndStudentsAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task<Area?> GetAreaByIdAsync(Guid areaId, CancellationToken cancellationToken = default);
    Task AddAreaAsync(Area area, CancellationToken cancellationToken = default);

    Task<List<School>> GetSchoolsWithCityAndStudentsAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task<School?> GetSchoolByIdAsync(Guid schoolId, CancellationToken cancellationToken = default);
    Task AddSchoolAsync(School school, CancellationToken cancellationToken = default);

    Task<List<Hub>> GetHubsWithCityAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task AddHubAsync(Hub hub, CancellationToken cancellationToken = default);
}

public interface IStudentRepository : IRepository<Student>
{
    Task<List<Student>> GetStudentsForParentAsync(Guid parentId, DateOnly deliveryDate, CancellationToken cancellationToken = default);
    Task<Student?> GetWithSubscriptionsAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<Student?> GetWithSchoolAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<Student?> GetByQrTokenAsync(string qrToken, bool includeSchool = false, CancellationToken cancellationToken = default);
    Task<int> CountActiveAsync(CancellationToken cancellationToken = default);
    Task<StudentAbsence?> GetAbsenceAsync(Guid studentId, DateOnly date, CancellationToken cancellationToken = default);
    Task<List<Guid>> GetAbsentStudentIdsForDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task AddAbsenceAsync(StudentAbsence absence, CancellationToken cancellationToken = default);
}

public interface ISubscriptionRepository : IRepository<Subscription>
{
    Task<List<Subscription>> GetActiveSubscriptionsForDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<Subscription?> GetActiveSubscriptionForStudentAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<int> CountExpiringSoonAsync(int thresholdDays = 3, CancellationToken cancellationToken = default);
    Task AddPaymentRecordAsync(PaymentRecord paymentRecord, CancellationToken cancellationToken = default);
}

public interface IRiderRepository : IRepository<RiderProfile>
{
    Task<List<RiderProfile>> GetAllWithUserAndAreasAsync(CancellationToken cancellationToken = default);
    Task<List<RiderArea>> GetRiderAreasAsync(Guid riderId, CancellationToken cancellationToken = default);
    Task<List<Guid>> GetAssignedAreaIdsAsync(Guid riderId, CancellationToken cancellationToken = default);
    Task AddRiderAreaAsync(RiderArea riderArea, CancellationToken cancellationToken = default);
    void RemoveRiderAreas(IEnumerable<RiderArea> riderAreas);
}

public interface IDeliveryRepository : IRepository<DailyDelivery>
{
    Task<List<Guid>> GetExistingDeliveryStudentIdsForDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<List<DailyDelivery>> GetRiderPickupManifestAsync(List<Guid> areaIds, DateOnly date, CancellationToken cancellationToken = default);
    Task<DailyDelivery?> GetForStudentAndDateAsync(Guid studentId, DateOnly date, CancellationToken cancellationToken = default);
    Task<List<DailyDelivery>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken = default);
    Task<List<DailyDelivery>> GetByDateAsync(DateOnly date, bool includeStudentAndSchool = false, CancellationToken cancellationToken = default);
    Task<List<DailyDelivery>> GetReadyForSchoolDispatchAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<List<DailyDelivery>> GetReadyForSchoolDeliveryAsync(Guid schoolId, DateOnly date, CancellationToken cancellationToken = default);
    Task<int> CountSortedForSchoolAsync(Guid schoolId, DateOnly date, CancellationToken cancellationToken = default);
}

public interface IAuditNotificationRepository : IRepository<AuditNotificationLog>
{
}
