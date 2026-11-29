IF SCHEMA_ID(N'tiffin') IS NULL EXEC(N'CREATE SCHEMA [tiffin];');
GO


CREATE TABLE [tiffin].[AuditNotificationLogs] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [RecipientPhone] nvarchar(max) NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [SentAt] datetime2 NOT NULL,
    [IsRead] bit NOT NULL,
    CONSTRAINT [PK_AuditNotificationLogs] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [tiffin].[Cities] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [State] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Cities] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [tiffin].[Users] (
    [Id] uniqueidentifier NOT NULL,
    [EntraObjectId] nvarchar(64) NULL,
    [PhoneNumber] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [tiffin].[Areas] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [PostalCode] nvarchar(max) NULL,
    [CityId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Areas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Areas_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [tiffin].[Cities] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[Hubs] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Code] nvarchar(max) NOT NULL,
    [CityId] uniqueidentifier NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [InchargeName] nvarchar(max) NOT NULL,
    [InchargePhone] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Hubs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Hubs_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [tiffin].[Cities] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[Schools] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Code] nvarchar(max) NOT NULL,
    [CityId] uniqueidentifier NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [ContactPerson] nvarchar(max) NOT NULL,
    [ContactPhone] nvarchar(max) NOT NULL,
    [DropLocation] nvarchar(max) NOT NULL,
    [LunchStartTime] time NOT NULL,
    [LunchEndTime] time NOT NULL,
    CONSTRAINT [PK_Schools] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Schools_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [tiffin].[Cities] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[ParentProfiles] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [AlternatePhone] nvarchar(max) NULL,
    CONSTRAINT [PK_ParentProfiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ParentProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [tiffin].[Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[RiderProfiles] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [RiderType] int NOT NULL,
    [VehicleNumber] nvarchar(max) NULL,
    [DrivingLicenseNumber] nvarchar(max) NULL,
    [PreferredCityId] uniqueidentifier NULL,
    [IsAvailable] bit NOT NULL,
    CONSTRAINT [PK_RiderProfiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RiderProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [tiffin].[Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[Students] (
    [Id] uniqueidentifier NOT NULL,
    [ParentId] uniqueidentifier NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [SchoolId] uniqueidentifier NOT NULL,
    [AreaId] uniqueidentifier NOT NULL,
    [GradeSection] nvarchar(max) NOT NULL,
    [RollNumber] nvarchar(max) NULL,
    [HomeAddress] nvarchar(max) NOT NULL,
    [Landmark] nvarchar(max) NULL,
    [Latitude] float NULL,
    [Longitude] float NULL,
    [QrCodeToken] nvarchar(450) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Students] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Students_Areas_AreaId] FOREIGN KEY ([AreaId]) REFERENCES [tiffin].[Areas] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Students_ParentProfiles_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [tiffin].[ParentProfiles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Students_Schools_SchoolId] FOREIGN KEY ([SchoolId]) REFERENCES [tiffin].[Schools] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [tiffin].[RiderAreas] (
    [Id] uniqueidentifier NOT NULL,
    [RiderId] uniqueidentifier NOT NULL,
    [AreaId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_RiderAreas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RiderAreas_Areas_AreaId] FOREIGN KEY ([AreaId]) REFERENCES [tiffin].[Areas] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_RiderAreas_RiderProfiles_RiderId] FOREIGN KEY ([RiderId]) REFERENCES [tiffin].[RiderProfiles] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[DailyDeliveries] (
    [Id] uniqueidentifier NOT NULL,
    [DeliveryDate] date NOT NULL,
    [StudentId] uniqueidentifier NOT NULL,
    [CollectionRiderId] uniqueidentifier NULL,
    [HubId] uniqueidentifier NULL,
    [DeliveryRiderId] uniqueidentifier NULL,
    [Status] int NOT NULL,
    [SchoolCrateLabel] nvarchar(max) NULL,
    [CollectedAt] datetime2 NULL,
    [HubReceivedAt] datetime2 NULL,
    [HubSortedAt] datetime2 NULL,
    [DispatchedToSchoolAt] datetime2 NULL,
    [DeliveredAtSchoolAt] datetime2 NULL,
    [NotesOrFailureReason] nvarchar(max) NULL,
    [SchoolReceiverName] nvarchar(max) NULL,
    CONSTRAINT [PK_DailyDeliveries] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DailyDeliveries_Hubs_HubId] FOREIGN KEY ([HubId]) REFERENCES [tiffin].[Hubs] ([Id]),
    CONSTRAINT [FK_DailyDeliveries_RiderProfiles_CollectionRiderId] FOREIGN KEY ([CollectionRiderId]) REFERENCES [tiffin].[RiderProfiles] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_DailyDeliveries_RiderProfiles_DeliveryRiderId] FOREIGN KEY ([DeliveryRiderId]) REFERENCES [tiffin].[RiderProfiles] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_DailyDeliveries_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [tiffin].[Students] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[StudentAbsences] (
    [Id] uniqueidentifier NOT NULL,
    [StudentId] uniqueidentifier NOT NULL,
    [AbsenceDate] date NOT NULL,
    [Reason] nvarchar(max) NULL,
    [MarkedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_StudentAbsences] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StudentAbsences_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [tiffin].[Students] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[Subscriptions] (
    [Id] uniqueidentifier NOT NULL,
    [StudentId] uniqueidentifier NOT NULL,
    [PlanName] nvarchar(max) NOT NULL,
    [TotalDays] int NOT NULL,
    [RemainingDays] int NOT NULL,
    [StartDate] date NOT NULL,
    [EndDate] date NOT NULL,
    [Status] int NOT NULL,
    [PricePaid] decimal(18,2) NOT NULL,
    [PaymentRef] nvarchar(max) NULL,
    [LowBalanceAlertSent] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Subscriptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Subscriptions_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [tiffin].[Students] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tiffin].[PaymentRecords] (
    [Id] uniqueidentifier NOT NULL,
    [SubscriptionId] uniqueidentifier NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    [PaymentMethod] nvarchar(max) NOT NULL,
    [TransactionReference] nvarchar(max) NOT NULL,
    [PaidAt] datetime2 NOT NULL,
    CONSTRAINT [PK_PaymentRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PaymentRecords_Subscriptions_SubscriptionId] FOREIGN KEY ([SubscriptionId]) REFERENCES [tiffin].[Subscriptions] ([Id]) ON DELETE CASCADE
);
GO


CREATE INDEX [IX_Areas_CityId] ON [tiffin].[Areas] ([CityId]);
GO


CREATE INDEX [IX_DailyDeliveries_CollectionRiderId] ON [tiffin].[DailyDeliveries] ([CollectionRiderId]);
GO


CREATE UNIQUE INDEX [IX_DailyDeliveries_DeliveryDate_StudentId] ON [tiffin].[DailyDeliveries] ([DeliveryDate], [StudentId]);
GO


CREATE INDEX [IX_DailyDeliveries_DeliveryRiderId] ON [tiffin].[DailyDeliveries] ([DeliveryRiderId]);
GO


CREATE INDEX [IX_DailyDeliveries_HubId] ON [tiffin].[DailyDeliveries] ([HubId]);
GO


CREATE INDEX [IX_DailyDeliveries_StudentId] ON [tiffin].[DailyDeliveries] ([StudentId]);
GO


CREATE INDEX [IX_Hubs_CityId] ON [tiffin].[Hubs] ([CityId]);
GO


CREATE UNIQUE INDEX [IX_ParentProfiles_UserId] ON [tiffin].[ParentProfiles] ([UserId]);
GO


CREATE INDEX [IX_PaymentRecords_SubscriptionId] ON [tiffin].[PaymentRecords] ([SubscriptionId]);
GO


CREATE INDEX [IX_RiderAreas_AreaId] ON [tiffin].[RiderAreas] ([AreaId]);
GO


CREATE UNIQUE INDEX [IX_RiderAreas_RiderId_AreaId] ON [tiffin].[RiderAreas] ([RiderId], [AreaId]);
GO


CREATE UNIQUE INDEX [IX_RiderProfiles_UserId] ON [tiffin].[RiderProfiles] ([UserId]);
GO


CREATE INDEX [IX_Schools_CityId] ON [tiffin].[Schools] ([CityId]);
GO


CREATE INDEX [IX_StudentAbsences_StudentId] ON [tiffin].[StudentAbsences] ([StudentId]);
GO


CREATE INDEX [IX_Students_AreaId] ON [tiffin].[Students] ([AreaId]);
GO


CREATE INDEX [IX_Students_ParentId] ON [tiffin].[Students] ([ParentId]);
GO


CREATE UNIQUE INDEX [IX_Students_QrCodeToken] ON [tiffin].[Students] ([QrCodeToken]);
GO


CREATE INDEX [IX_Students_SchoolId] ON [tiffin].[Students] ([SchoolId]);
GO


CREATE INDEX [IX_Subscriptions_StudentId] ON [tiffin].[Subscriptions] ([StudentId]);
GO


CREATE UNIQUE INDEX [IX_Users_PhoneNumber] ON [tiffin].[Users] ([PhoneNumber]);
GO


