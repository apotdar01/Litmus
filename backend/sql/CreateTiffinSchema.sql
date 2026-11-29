IF SCHEMA_ID(N'tiffin') IS NULL EXEC(N'CREATE SCHEMA [tiffin];');
GO


IF OBJECT_ID(N'[tiffin].[AuditNotificationLogs]', N'U') IS NULL
BEGIN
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
END;
GO


IF OBJECT_ID(N'[tiffin].[Cities]', N'U') IS NULL
BEGIN
    CREATE TABLE [tiffin].[Cities] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [State] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Cities] PRIMARY KEY ([Id])
    );
END;
GO


IF OBJECT_ID(N'[tiffin].[Users]', N'U') IS NULL
BEGIN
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
END;
GO


IF OBJECT_ID(N'[tiffin].[Areas]', N'U') IS NULL
BEGIN
    CREATE TABLE [tiffin].[Areas] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [PostalCode] nvarchar(max) NULL,
        [CityId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Areas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Areas_Cities_CityId' AND parent_object_id = OBJECT_ID(N'[tiffin].[Areas]'))
BEGIN
    ALTER TABLE [tiffin].[Areas] ADD CONSTRAINT [FK_Areas_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [tiffin].[Cities] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[Hubs]', N'U') IS NULL
BEGIN
    CREATE TABLE [tiffin].[Hubs] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [CityId] uniqueidentifier NOT NULL,
        [Address] nvarchar(max) NOT NULL,
        [InchargeName] nvarchar(max) NOT NULL,
        [InchargePhone] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Hubs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Hubs_Cities_CityId' AND parent_object_id = OBJECT_ID(N'[tiffin].[Hubs]'))
BEGIN
    ALTER TABLE [tiffin].[Hubs] ADD CONSTRAINT [FK_Hubs_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [tiffin].[Cities] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[Schools]', N'U') IS NULL
BEGIN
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
        CONSTRAINT [PK_Schools] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Schools_Cities_CityId' AND parent_object_id = OBJECT_ID(N'[tiffin].[Schools]'))
BEGIN
    ALTER TABLE [tiffin].[Schools] ADD CONSTRAINT [FK_Schools_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [tiffin].[Cities] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[ParentProfiles]', N'U') IS NULL
BEGIN
    CREATE TABLE [tiffin].[ParentProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [AlternatePhone] nvarchar(max) NULL,
        CONSTRAINT [PK_ParentProfiles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ParentProfiles_Users_UserId' AND parent_object_id = OBJECT_ID(N'[tiffin].[ParentProfiles]'))
BEGIN
    ALTER TABLE [tiffin].[ParentProfiles] ADD CONSTRAINT [FK_ParentProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [tiffin].[Users] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[RiderProfiles]', N'U') IS NULL
BEGIN
    CREATE TABLE [tiffin].[RiderProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [RiderType] int NOT NULL,
        [VehicleNumber] nvarchar(max) NULL,
        [DrivingLicenseNumber] nvarchar(max) NULL,
        [PreferredCityId] uniqueidentifier NULL,
        [IsAvailable] bit NOT NULL,
        CONSTRAINT [PK_RiderProfiles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RiderProfiles_Users_UserId' AND parent_object_id = OBJECT_ID(N'[tiffin].[RiderProfiles]'))
BEGIN
    ALTER TABLE [tiffin].[RiderProfiles] ADD CONSTRAINT [FK_RiderProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [tiffin].[Users] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[Students]', N'U') IS NULL
BEGIN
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
        CONSTRAINT [PK_Students] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Students_Areas_AreaId' AND parent_object_id = OBJECT_ID(N'[tiffin].[Students]'))
BEGIN
    ALTER TABLE [tiffin].[Students] ADD CONSTRAINT [FK_Students_Areas_AreaId] FOREIGN KEY ([AreaId]) REFERENCES [tiffin].[Areas] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Students_ParentProfiles_ParentId' AND parent_object_id = OBJECT_ID(N'[tiffin].[Students]'))
BEGIN
    ALTER TABLE [tiffin].[Students] ADD CONSTRAINT [FK_Students_ParentProfiles_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [tiffin].[ParentProfiles] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Students_Schools_SchoolId' AND parent_object_id = OBJECT_ID(N'[tiffin].[Students]'))
BEGIN
    ALTER TABLE [tiffin].[Students] ADD CONSTRAINT [FK_Students_Schools_SchoolId] FOREIGN KEY ([SchoolId]) REFERENCES [tiffin].[Schools] ([Id]) ON DELETE NO ACTION;
END;
GO


IF OBJECT_ID(N'[tiffin].[RiderAreas]', N'U') IS NULL
BEGIN
    CREATE TABLE [tiffin].[RiderAreas] (
        [Id] uniqueidentifier NOT NULL,
        [RiderId] uniqueidentifier NOT NULL,
        [AreaId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_RiderAreas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RiderAreas_Areas_AreaId' AND parent_object_id = OBJECT_ID(N'[tiffin].[RiderAreas]'))
BEGIN
    ALTER TABLE [tiffin].[RiderAreas] ADD CONSTRAINT [FK_RiderAreas_Areas_AreaId] FOREIGN KEY ([AreaId]) REFERENCES [tiffin].[Areas] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RiderAreas_RiderProfiles_RiderId' AND parent_object_id = OBJECT_ID(N'[tiffin].[RiderAreas]'))
BEGIN
    ALTER TABLE [tiffin].[RiderAreas] ADD CONSTRAINT [FK_RiderAreas_RiderProfiles_RiderId] FOREIGN KEY ([RiderId]) REFERENCES [tiffin].[RiderProfiles] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[DailyDeliveries]', N'U') IS NULL
BEGIN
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
        CONSTRAINT [PK_DailyDeliveries] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DailyDeliveries_Hubs_HubId' AND parent_object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    ALTER TABLE [tiffin].[DailyDeliveries] ADD CONSTRAINT [FK_DailyDeliveries_Hubs_HubId] FOREIGN KEY ([HubId]) REFERENCES [tiffin].[Hubs] ([Id]);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DailyDeliveries_RiderProfiles_CollectionRiderId' AND parent_object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    ALTER TABLE [tiffin].[DailyDeliveries] ADD CONSTRAINT [FK_DailyDeliveries_RiderProfiles_CollectionRiderId] FOREIGN KEY ([CollectionRiderId]) REFERENCES [tiffin].[RiderProfiles] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DailyDeliveries_RiderProfiles_DeliveryRiderId' AND parent_object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    ALTER TABLE [tiffin].[DailyDeliveries] ADD CONSTRAINT [FK_DailyDeliveries_RiderProfiles_DeliveryRiderId] FOREIGN KEY ([DeliveryRiderId]) REFERENCES [tiffin].[RiderProfiles] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_DailyDeliveries_Students_StudentId' AND parent_object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    ALTER TABLE [tiffin].[DailyDeliveries] ADD CONSTRAINT [FK_DailyDeliveries_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [tiffin].[Students] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[StudentAbsences]', N'U') IS NULL
BEGIN
    CREATE TABLE [tiffin].[StudentAbsences] (
        [Id] uniqueidentifier NOT NULL,
        [StudentId] uniqueidentifier NOT NULL,
        [AbsenceDate] date NOT NULL,
        [Reason] nvarchar(max) NULL,
        [MarkedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_StudentAbsences] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_StudentAbsences_Students_StudentId' AND parent_object_id = OBJECT_ID(N'[tiffin].[StudentAbsences]'))
BEGIN
    ALTER TABLE [tiffin].[StudentAbsences] ADD CONSTRAINT [FK_StudentAbsences_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [tiffin].[Students] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[Subscriptions]', N'U') IS NULL
BEGIN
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
        CONSTRAINT [PK_Subscriptions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Subscriptions_Students_StudentId' AND parent_object_id = OBJECT_ID(N'[tiffin].[Subscriptions]'))
BEGIN
    ALTER TABLE [tiffin].[Subscriptions] ADD CONSTRAINT [FK_Subscriptions_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [tiffin].[Students] ([Id]) ON DELETE CASCADE;
END;
GO


IF OBJECT_ID(N'[tiffin].[PaymentRecords]', N'U') IS NULL
BEGIN
    CREATE TABLE [tiffin].[PaymentRecords] (
        [Id] uniqueidentifier NOT NULL,
        [SubscriptionId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Status] int NOT NULL,
        [PaymentMethod] nvarchar(max) NOT NULL,
        [TransactionReference] nvarchar(max) NOT NULL,
        [PaidAt] datetime2 NOT NULL,
        CONSTRAINT [PK_PaymentRecords] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PaymentRecords_Subscriptions_SubscriptionId' AND parent_object_id = OBJECT_ID(N'[tiffin].[PaymentRecords]'))
BEGIN
    ALTER TABLE [tiffin].[PaymentRecords] ADD CONSTRAINT [FK_PaymentRecords_Subscriptions_SubscriptionId] FOREIGN KEY ([SubscriptionId]) REFERENCES [tiffin].[Subscriptions] ([Id]) ON DELETE CASCADE;
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Areas_CityId' AND object_id = OBJECT_ID(N'[tiffin].[Areas]'))
BEGIN
    CREATE INDEX [IX_Areas_CityId] ON [tiffin].[Areas] ([CityId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DailyDeliveries_CollectionRiderId' AND object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    CREATE INDEX [IX_DailyDeliveries_CollectionRiderId] ON [tiffin].[DailyDeliveries] ([CollectionRiderId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DailyDeliveries_DeliveryDate_StudentId' AND object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    CREATE UNIQUE INDEX [IX_DailyDeliveries_DeliveryDate_StudentId] ON [tiffin].[DailyDeliveries] ([DeliveryDate], [StudentId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DailyDeliveries_DeliveryRiderId' AND object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    CREATE INDEX [IX_DailyDeliveries_DeliveryRiderId] ON [tiffin].[DailyDeliveries] ([DeliveryRiderId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DailyDeliveries_HubId' AND object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    CREATE INDEX [IX_DailyDeliveries_HubId] ON [tiffin].[DailyDeliveries] ([HubId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DailyDeliveries_StudentId' AND object_id = OBJECT_ID(N'[tiffin].[DailyDeliveries]'))
BEGIN
    CREATE INDEX [IX_DailyDeliveries_StudentId] ON [tiffin].[DailyDeliveries] ([StudentId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Hubs_CityId' AND object_id = OBJECT_ID(N'[tiffin].[Hubs]'))
BEGIN
    CREATE INDEX [IX_Hubs_CityId] ON [tiffin].[Hubs] ([CityId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ParentProfiles_UserId' AND object_id = OBJECT_ID(N'[tiffin].[ParentProfiles]'))
BEGIN
    CREATE UNIQUE INDEX [IX_ParentProfiles_UserId] ON [tiffin].[ParentProfiles] ([UserId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PaymentRecords_SubscriptionId' AND object_id = OBJECT_ID(N'[tiffin].[PaymentRecords]'))
BEGIN
    CREATE INDEX [IX_PaymentRecords_SubscriptionId] ON [tiffin].[PaymentRecords] ([SubscriptionId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RiderAreas_AreaId' AND object_id = OBJECT_ID(N'[tiffin].[RiderAreas]'))
BEGIN
    CREATE INDEX [IX_RiderAreas_AreaId] ON [tiffin].[RiderAreas] ([AreaId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RiderAreas_RiderId_AreaId' AND object_id = OBJECT_ID(N'[tiffin].[RiderAreas]'))
BEGIN
    CREATE UNIQUE INDEX [IX_RiderAreas_RiderId_AreaId] ON [tiffin].[RiderAreas] ([RiderId], [AreaId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RiderProfiles_UserId' AND object_id = OBJECT_ID(N'[tiffin].[RiderProfiles]'))
BEGIN
    CREATE UNIQUE INDEX [IX_RiderProfiles_UserId] ON [tiffin].[RiderProfiles] ([UserId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Schools_CityId' AND object_id = OBJECT_ID(N'[tiffin].[Schools]'))
BEGIN
    CREATE INDEX [IX_Schools_CityId] ON [tiffin].[Schools] ([CityId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_StudentAbsences_StudentId' AND object_id = OBJECT_ID(N'[tiffin].[StudentAbsences]'))
BEGIN
    CREATE INDEX [IX_StudentAbsences_StudentId] ON [tiffin].[StudentAbsences] ([StudentId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Students_AreaId' AND object_id = OBJECT_ID(N'[tiffin].[Students]'))
BEGIN
    CREATE INDEX [IX_Students_AreaId] ON [tiffin].[Students] ([AreaId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Students_ParentId' AND object_id = OBJECT_ID(N'[tiffin].[Students]'))
BEGIN
    CREATE INDEX [IX_Students_ParentId] ON [tiffin].[Students] ([ParentId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Students_QrCodeToken' AND object_id = OBJECT_ID(N'[tiffin].[Students]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Students_QrCodeToken] ON [tiffin].[Students] ([QrCodeToken]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Students_SchoolId' AND object_id = OBJECT_ID(N'[tiffin].[Students]'))
BEGIN
    CREATE INDEX [IX_Students_SchoolId] ON [tiffin].[Students] ([SchoolId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Subscriptions_StudentId' AND object_id = OBJECT_ID(N'[tiffin].[Subscriptions]'))
BEGIN
    CREATE INDEX [IX_Subscriptions_StudentId] ON [tiffin].[Subscriptions] ([StudentId]);
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Users_PhoneNumber' AND object_id = OBJECT_ID(N'[tiffin].[Users]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Users_PhoneNumber] ON [tiffin].[Users] ([PhoneNumber]);
END;
GO
