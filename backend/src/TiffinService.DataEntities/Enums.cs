namespace TiffinService.DataEntities;

public enum UserRole
{
    Admin = 1,
    HubOperator = 2,
    Rider = 3,
    Parent = 4
}

public enum RiderType
{
    CollectionRider = 1, // Morning home pickup -> Hub
    DeliveryRider = 2,   // Hub -> School delivery
    DualRole = 3         // Can perform both legs
}

public enum SubscriptionStatus
{
    Active = 1,
    Paused = 2,
    Expired = 3,
    PendingPayment = 4
}

public enum DailyTiffinStatus
{
    Scheduled = 1,
    AbsentByParent = 2,
    CollectedFromHome = 3,
    PickupFailed = 4,
    AtCollectionHub = 5,
    SortedForSchool = 6,
    OutForSchoolDelivery = 7,
    DeliveredToSchool = 8
}

public enum PaymentStatus
{
    Pending = 1,
    Completed = 2,
    Failed = 3
}
