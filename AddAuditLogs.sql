IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [Guests] (
        [Id] int NOT NULL IDENTITY,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [ContactNumber] nvarchar(20) NOT NULL,
        [Address] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_Guests] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [RoomAmenities] (
        [Id] int NOT NULL IDENTITY,
        [AmenityName] nvarchar(max) NULL,
        [Icon] nvarchar(max) NULL,
        CONSTRAINT [PK_RoomAmenities] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [RoomTypes] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [MaxAdults] int NOT NULL,
        [MaxChildren] int NOT NULL,
        [BaseRate] decimal(18,2) NULL,
        [BedType] nvarchar(max) NULL,
        [RoomSize] decimal(18,2) NULL,
        [ViewType] nvarchar(max) NULL,
        [CreatedDate] datetime2 NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_RoomTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [Rooms] (
        [Id] int NOT NULL IDENTITY,
        [RoomNumber] nvarchar(max) NOT NULL,
        [RoomTypeId] int NOT NULL,
        [Floor] int NOT NULL,
        [Capacity] int NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [ImagePath] nvarchar(max) NULL,
        [IsSmoking] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedDate] datetime2 NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_Rooms] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Rooms_RoomTypes_RoomTypeId] FOREIGN KEY ([RoomTypeId]) REFERENCES [RoomTypes] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [RoomAmenityAssignments] (
        [Id] int NOT NULL IDENTITY,
        [RoomId] int NULL,
        [AmenityId] int NULL,
        CONSTRAINT [PK_RoomAmenityAssignments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoomAmenityAssignments_RoomAmenities_AmenityId] FOREIGN KEY ([AmenityId]) REFERENCES [RoomAmenities] ([Id]),
        CONSTRAINT [FK_RoomAmenityAssignments_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [RoomImages] (
        [Id] int NOT NULL IDENTITY,
        [RoomId] int NULL,
        [ImagePath] nvarchar(max) NULL,
        [Caption] nvarchar(max) NULL,
        [IsPrimary] bit NULL,
        CONSTRAINT [PK_RoomImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoomImages_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [RoomMaintenances] (
        [Id] int NOT NULL IDENTITY,
        [RoomId] int NULL,
        [Title] nvarchar(max) NULL,
        [Description] nvarchar(max) NULL,
        [StartDate] datetime2 NULL,
        [EndDate] datetime2 NULL,
        [Status] nvarchar(max) NULL,
        [AssignedTo] nvarchar(max) NULL,
        [Cost] decimal(18,2) NULL,
        CONSTRAINT [PK_RoomMaintenances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoomMaintenances_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [RoomPricingHistories] (
        [Id] int NOT NULL IDENTITY,
        [RoomId] int NULL,
        [OldPrice] decimal(18,2) NULL,
        [NewPrice] decimal(18,2) NULL,
        [EffectiveDate] datetime2 NULL,
        [ChangedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_RoomPricingHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoomPricingHistories_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE TABLE [RoomStatusHistories] (
        [Id] int NOT NULL IDENTITY,
        [RoomId] int NULL,
        [OldStatus] nvarchar(max) NULL,
        [NewStatus] nvarchar(max) NULL,
        [ChangedBy] nvarchar(max) NULL,
        [ChangedDate] datetime2 NULL,
        [Remarks] nvarchar(max) NULL,
        CONSTRAINT [PK_RoomStatusHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoomStatusHistories_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoomAmenityAssignments_AmenityId] ON [RoomAmenityAssignments] ([AmenityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoomAmenityAssignments_RoomId] ON [RoomAmenityAssignments] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoomImages_RoomId] ON [RoomImages] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoomMaintenances_RoomId] ON [RoomMaintenances] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoomPricingHistories_RoomId] ON [RoomPricingHistories] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Rooms_RoomTypeId] ON [Rooms] ([RoomTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoomStatusHistories_RoomId] ON [RoomStatusHistories] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622174045_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260622174045_InitialCreate', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622191249_AddReservationTable'
)
BEGIN
    CREATE TABLE [Reservations] (
        [Id] int NOT NULL IDENTITY,
        [ReservationNumber] nvarchar(30) NOT NULL,
        [GuestId] int NOT NULL,
        [RoomId] int NOT NULL,
        [CheckInDate] datetime2 NOT NULL,
        [CheckOutDate] datetime2 NOT NULL,
        [Adults] int NOT NULL,
        [Children] int NOT NULL,
        [SpecialRequest] nvarchar(max) NULL,
        [Status] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_Reservations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reservations_Guests_GuestId] FOREIGN KEY ([GuestId]) REFERENCES [Guests] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Reservations_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622191249_AddReservationTable'
)
BEGIN
    CREATE INDEX [IX_Reservations_GuestId] ON [Reservations] ([GuestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622191249_AddReservationTable'
)
BEGIN
    CREATE INDEX [IX_Reservations_RoomId] ON [Reservations] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622191249_AddReservationTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260622191249_AddReservationTable', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622194501_AddReservationTotalAmount'
)
BEGIN
    ALTER TABLE [Reservations] ADD [TotalAmount] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622194501_AddReservationTotalAmount'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260622194501_AddReservationTotalAmount', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260622195734_UpdateReservationPrecision'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260622195734_UpdateReservationPrecision', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260623063948_AddReservationPaymentStatus'
)
BEGIN
    ALTER TABLE [Reservations] ADD [DownPayment] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260623063948_AddReservationPaymentStatus'
)
BEGIN
    ALTER TABLE [Reservations] ADD [PaymentStatus] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260623063948_AddReservationPaymentStatus'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260623063948_AddReservationPaymentStatus', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260623064321_AddReservationDownPayment'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260623064321_AddReservationDownPayment', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624070159_AddCheckInTable'
)
BEGIN
    CREATE TABLE [CheckIns] (
        [Id] int NOT NULL IDENTITY,
        [GuestId] int NOT NULL,
        [RoomId] int NOT NULL,
        [ReservationId] int NULL,
        [CheckInDate] datetime2 NOT NULL,
        [ExpectedCheckOutDate] datetime2 NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_CheckIns] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624070159_AddCheckInTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260624070159_AddCheckInTable', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624072701_UpdateCheckInAuditFields'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CheckIns]') AND [c].[name] = N'Status');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [CheckIns] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [CheckIns] ALTER COLUMN [Status] nvarchar(50) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624072701_UpdateCheckInAuditFields'
)
BEGIN
    ALTER TABLE [CheckIns] ADD [CreatedBy] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624072701_UpdateCheckInAuditFields'
)
BEGIN
    ALTER TABLE [CheckIns] ADD [UpdatedBy] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624072701_UpdateCheckInAuditFields'
)
BEGIN
    ALTER TABLE [CheckIns] ADD [UpdatedDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260624072701_UpdateCheckInAuditFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260624072701_UpdateCheckInAuditFields', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625162313_AddReservationAuditTrail'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reservations]') AND [c].[name] = N'Status');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Reservations] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [Reservations] ALTER COLUMN [Status] nvarchar(30) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625162313_AddReservationAuditTrail'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Reservations]') AND [c].[name] = N'PaymentStatus');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Reservations] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [Reservations] ALTER COLUMN [PaymentStatus] nvarchar(30) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625162313_AddReservationAuditTrail'
)
BEGIN
    ALTER TABLE [Reservations] ADD [CreatedBy] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625162313_AddReservationAuditTrail'
)
BEGIN
    ALTER TABLE [Reservations] ADD [ReservationSource] nvarchar(30) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625162313_AddReservationAuditTrail'
)
BEGIN
    ALTER TABLE [Reservations] ADD [UpdatedBy] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625162313_AddReservationAuditTrail'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260625162313_AddReservationAuditTrail', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625164809_AddCheckInType'
)
BEGIN
    ALTER TABLE [CheckIns] ADD [ActualCheckOutDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625164809_AddCheckInType'
)
BEGIN
    ALTER TABLE [CheckIns] ADD [CheckInType] nvarchar(30) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625164809_AddCheckInType'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260625164809_AddCheckInType', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625190459_AddHotelSettings'
)
BEGIN
    CREATE TABLE [HotelSettings] (
        [Id] int NOT NULL IDENTITY,
        [StandardCheckInTime] time NOT NULL,
        [StandardCheckOutTime] time NOT NULL,
        [GracePeriodMinutes] int NOT NULL,
        [LateCheckoutFeePerHour] decimal(18,2) NOT NULL,
        [TaxRate] decimal(18,2) NOT NULL,
        [ServiceCharge] decimal(18,2) NOT NULL,
        [Currency] nvarchar(10) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_HotelSettings] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625190459_AddHotelSettings'
)
BEGIN
    CREATE INDEX [IX_CheckIns_GuestId] ON [CheckIns] ([GuestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625190459_AddHotelSettings'
)
BEGIN
    CREATE INDEX [IX_CheckIns_ReservationId] ON [CheckIns] ([ReservationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625190459_AddHotelSettings'
)
BEGIN
    CREATE INDEX [IX_CheckIns_RoomId] ON [CheckIns] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625190459_AddHotelSettings'
)
BEGIN
    ALTER TABLE [CheckIns] ADD CONSTRAINT [FK_CheckIns_Guests_GuestId] FOREIGN KEY ([GuestId]) REFERENCES [Guests] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625190459_AddHotelSettings'
)
BEGIN
    ALTER TABLE [CheckIns] ADD CONSTRAINT [FK_CheckIns_Reservations_ReservationId] FOREIGN KEY ([ReservationId]) REFERENCES [Reservations] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625190459_AddHotelSettings'
)
BEGIN
    ALTER TABLE [CheckIns] ADD CONSTRAINT [FK_CheckIns_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625190459_AddHotelSettings'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260625190459_AddHotelSettings', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [CreatedBy] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [EmployeeNo] nvarchar(30) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [FirstName] nvarchar(100) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [IsOnDuty] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [LastLogin] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [LastLogout] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [LastName] nvarchar(100) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [ProfilePicture] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE TABLE [Checkouts] (
        [Id] int NOT NULL IDENTITY,
        [CheckInId] int NOT NULL,
        [GuestId] int NOT NULL,
        [RoomId] int NOT NULL,
        [ReservationId] int NULL,
        [CheckInDate] datetime2 NOT NULL,
        [ExpectedCheckOutDate] datetime2 NOT NULL,
        [ActualCheckOutDate] datetime2 NOT NULL,
        [CheckoutType] nvarchar(30) NOT NULL,
        [RoomCharge] decimal(18,2) NOT NULL,
        [LateCheckoutFee] decimal(18,2) NOT NULL,
        [OtherCharges] decimal(18,2) NOT NULL,
        [TotalCharge] decimal(18,2) NOT NULL,
        [PaymentStatus] nvarchar(30) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_Checkouts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Checkouts_CheckIns_CheckInId] FOREIGN KEY ([CheckInId]) REFERENCES [CheckIns] ([Id]),
        CONSTRAINT [FK_Checkouts_Guests_GuestId] FOREIGN KEY ([GuestId]) REFERENCES [Guests] ([Id]),
        CONSTRAINT [FK_Checkouts_Reservations_ReservationId] FOREIGN KEY ([ReservationId]) REFERENCES [Reservations] ([Id]),
        CONSTRAINT [FK_Checkouts_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE TABLE [HousekeepingTasks] (
        [Id] int NOT NULL IDENTITY,
        [RoomId] int NOT NULL,
        [GuestId] int NOT NULL,
        [CheckoutId] int NOT NULL,
        [AssignedHousekeeperId] nvarchar(100) NOT NULL,
        [AssignedHousekeeperName] nvarchar(100) NULL,
        [AssignedDate] datetime2 NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [StartedCleaningDate] datetime2 NULL,
        [CompletedCleaningDate] datetime2 NULL,
        [HasDamage] bit NOT NULL,
        [Remarks] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_HousekeepingTasks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HousekeepingTasks_Checkouts_CheckoutId] FOREIGN KEY ([CheckoutId]) REFERENCES [Checkouts] ([Id]),
        CONSTRAINT [FK_HousekeepingTasks_Guests_GuestId] FOREIGN KEY ([GuestId]) REFERENCES [Guests] ([Id]),
        CONSTRAINT [FK_HousekeepingTasks_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE INDEX [IX_Checkouts_CheckInId] ON [Checkouts] ([CheckInId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE INDEX [IX_Checkouts_GuestId] ON [Checkouts] ([GuestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE INDEX [IX_Checkouts_ReservationId] ON [Checkouts] ([ReservationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE INDEX [IX_Checkouts_RoomId] ON [Checkouts] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE INDEX [IX_HousekeepingTasks_CheckoutId] ON [HousekeepingTasks] ([CheckoutId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE INDEX [IX_HousekeepingTasks_GuestId] ON [HousekeepingTasks] ([GuestId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    CREATE INDEX [IX_HousekeepingTasks_RoomId] ON [HousekeepingTasks] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260626161928_UpgradeApplicationUser'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260626161928_UpgradeApplicationUser', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627133217_UpdateHousekeepingWorkflow'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HousekeepingTasks]') AND [c].[name] = N'CheckoutId');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [HousekeepingTasks] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [HousekeepingTasks] ALTER COLUMN [CheckoutId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627133217_UpdateHousekeepingWorkflow'
)
BEGIN
    ALTER TABLE [HousekeepingTasks] ADD [CheckInId] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627133217_UpdateHousekeepingWorkflow'
)
BEGIN
    ALTER TABLE [HousekeepingTasks] ADD [InspectionCompleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627133217_UpdateHousekeepingWorkflow'
)
BEGIN
    ALTER TABLE [HousekeepingTasks] ADD [InspectionDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627133217_UpdateHousekeepingWorkflow'
)
BEGIN
    ALTER TABLE [HousekeepingTasks] ADD [InspectionRemarks] nvarchar(500) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627133217_UpdateHousekeepingWorkflow'
)
BEGIN
    CREATE INDEX [IX_HousekeepingTasks_CheckInId] ON [HousekeepingTasks] ([CheckInId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627133217_UpdateHousekeepingWorkflow'
)
BEGIN
    ALTER TABLE [HousekeepingTasks] ADD CONSTRAINT [FK_HousekeepingTasks_CheckIns_CheckInId] FOREIGN KEY ([CheckInId]) REFERENCES [CheckIns] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260627133217_UpdateHousekeepingWorkflow'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260627133217_UpdateHousekeepingWorkflow', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [HousekeepingTasks] ADD [DamageCharges] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [HotelSettings] ADD [DamageProcessingFee] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [HotelSettings] ADD [ExtraBedFee] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [HotelSettings] ADD [ExtraPersonFee] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [HotelSettings] ADD [LostKeyFee] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [HotelSettings] ADD [ReservationCancellationFee] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [Checkouts] ADD [DamageCharges] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [Address] nvarchar(255) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [HireDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [UpdatedBy] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [UpdatedDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    CREATE TABLE [Billings] (
        [Id] int NOT NULL IDENTITY,
        [CheckoutId] int NOT NULL,
        [ReceiptNumber] nvarchar(50) NOT NULL,
        [PaymentMethod] nvarchar(30) NOT NULL,
        [PaymentStatus] nvarchar(30) NOT NULL,
        [SubTotal] decimal(18,2) NOT NULL,
        [TaxRate] decimal(18,2) NOT NULL,
        [TaxAmount] decimal(18,2) NOT NULL,
        [ServiceChargeRate] decimal(18,2) NOT NULL,
        [ServiceChargeAmount] decimal(18,2) NOT NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [AmountReceived] decimal(18,2) NOT NULL,
        [ChangeAmount] decimal(18,2) NOT NULL,
        [ReferenceNumber] nvarchar(100) NULL,
        [PaymentDate] datetime2 NULL,
        [Remarks] nvarchar(500) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [CreatedBy] nvarchar(100) NULL,
        [UpdatedBy] nvarchar(100) NULL,
        CONSTRAINT [PK_Billings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Billings_Checkouts_CheckoutId] FOREIGN KEY ([CheckoutId]) REFERENCES [Checkouts] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    CREATE INDEX [IX_Billings_CheckoutId] ON [Billings] ([CheckoutId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260628061818_UpdateApplicationUser'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260628061818_UpdateApplicationUser', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260704160547_AddUserDeactivationFields'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [DeactivatedBy] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260704160547_AddUserDeactivationFields'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [DeactivatedDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260704160547_AddUserDeactivationFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260704160547_AddUserDeactivationFields', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260705184317_AddPayMongoReservationFields'
)
BEGIN
    ALTER TABLE [Reservations] ADD [PayMongoCheckoutId] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260705184317_AddPayMongoReservationFields'
)
BEGIN
    ALTER TABLE [Reservations] ADD [PayMongoPaymentId] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260705184317_AddPayMongoReservationFields'
)
BEGIN
    ALTER TABLE [Reservations] ADD [PaymentDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260705184317_AddPayMongoReservationFields'
)
BEGIN
    ALTER TABLE [Reservations] ADD [PaymentReference] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260705184317_AddPayMongoReservationFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260705184317_AddPayMongoReservationFields', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260706175244_AddDownPaymentPercentage'
)
BEGIN
    ALTER TABLE [Reservations] ADD [PaymentDueDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260706175244_AddDownPaymentPercentage'
)
BEGIN
    ALTER TABLE [HotelSettings] ADD [DownPaymentPercentage] decimal(5,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260706175244_AddDownPaymentPercentage'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260706175244_AddDownPaymentPercentage', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260706184129_AddCheckoutUrl'
)
BEGIN
    ALTER TABLE [Reservations] ADD [PayMongoCheckoutUrl] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260706184129_AddCheckoutUrl'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260706184129_AddCheckoutUrl', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260707101849_AddAssignedRoomToReservation'
)
BEGIN
    ALTER TABLE [Reservations] DROP CONSTRAINT [FK_Reservations_Rooms_RoomId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260707101849_AddAssignedRoomToReservation'
)
BEGIN
    ALTER TABLE [Reservations] ADD [AssignedRoomId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260707101849_AddAssignedRoomToReservation'
)
BEGIN
    CREATE INDEX [IX_Reservations_AssignedRoomId] ON [Reservations] ([AssignedRoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260707101849_AddAssignedRoomToReservation'
)
BEGIN
    ALTER TABLE [Reservations] ADD CONSTRAINT [FK_Reservations_Rooms_AssignedRoomId] FOREIGN KEY ([AssignedRoomId]) REFERENCES [Rooms] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260707101849_AddAssignedRoomToReservation'
)
BEGIN
    ALTER TABLE [Reservations] ADD CONSTRAINT [FK_Reservations_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260707101849_AddAssignedRoomToReservation'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260707101849_AddAssignedRoomToReservation', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260712185235_AddUserDeactivationReason'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260712185235_AddUserDeactivationReason', N'10.0.9');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260713141809_AddAuditLogs'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NOT NULL,
        [UserRole] nvarchar(120) NOT NULL,
        [Action] nvarchar(50) NOT NULL,
        [Module] nvarchar(120) NOT NULL,
        [EntityName] nvarchar(120) NOT NULL,
        [EntityId] nvarchar(100) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [ChangedColumns] nvarchar(max) NOT NULL,
        [OldValues] nvarchar(max) NOT NULL,
        [NewValues] nvarchar(max) NOT NULL,
        [IpAddress] nvarchar(80) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260713141809_AddAuditLogs'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_Action] ON [AuditLogs] ([Action]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260713141809_AddAuditLogs'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_CreatedAt] ON [AuditLogs] ([CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260713141809_AddAuditLogs'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_Module] ON [AuditLogs] ([Module]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260713141809_AddAuditLogs'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260713141809_AddAuditLogs', N'10.0.9');
END;

COMMIT;
GO

