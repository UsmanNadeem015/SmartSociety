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
CREATE TABLE [Amenities] (
    [AmenityId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Amenities] PRIMARY KEY ([AmenityId])
);

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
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

CREATE TABLE [Flats] (
    [FlatId] int NOT NULL IDENTITY,
    [BlockName] nvarchar(max) NOT NULL,
    [FlatNumber] nvarchar(max) NOT NULL,
    [OccupancyType] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Flats] PRIMARY KEY ([FlatId])
);

CREATE TABLE [Notices] (
    [NoticeId] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsEmergency] bit NOT NULL,
    CONSTRAINT [PK_Notices] PRIMARY KEY ([NoticeId])
);

CREATE TABLE [Polls] (
    [PollId] int NOT NULL IDENTITY,
    [Question] nvarchar(max) NOT NULL,
    [Options] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Polls] PRIMARY KEY ([PollId])
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [MaintenanceBills] (
    [BillId] int NOT NULL IDENTITY,
    [FlatId] int NOT NULL,
    [AmountDue] decimal(18,2) NOT NULL,
    [DueDate] datetime2 NOT NULL,
    [PaymentStatus] nvarchar(max) NOT NULL,
    [WaterCharges] decimal(18,2) NOT NULL,
    [SecurityCharges] decimal(18,2) NOT NULL,
    [RepairCharges] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_MaintenanceBills] PRIMARY KEY ([BillId]),
    CONSTRAINT [FK_MaintenanceBills_Flats_FlatId] FOREIGN KEY ([FlatId]) REFERENCES [Flats] ([FlatId]) ON DELETE CASCADE
);

CREATE TABLE [Residents] (
    [ResidentId] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [FlatId] int NOT NULL,
    [PhoneNumber] nvarchar(max) NOT NULL,
    [EmergencyContact] nvarchar(max) NOT NULL,
    [ResidentType] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Residents] PRIMARY KEY ([ResidentId]),
    CONSTRAINT [FK_Residents_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Residents_Flats_FlatId] FOREIGN KEY ([FlatId]) REFERENCES [Flats] ([FlatId]) ON DELETE CASCADE
);

CREATE TABLE [Visitors] (
    [VisitorId] int NOT NULL IDENTITY,
    [FlatId] int NOT NULL,
    [VisitorName] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [VehicleNumber] nvarchar(max) NOT NULL,
    [GatePassCode] nvarchar(max) NOT NULL,
    [ValidFrom] datetime2 NOT NULL,
    [ValidUntil] datetime2 NOT NULL,
    [IsUsed] bit NOT NULL,
    CONSTRAINT [PK_Visitors] PRIMARY KEY ([VisitorId]),
    CONSTRAINT [FK_Visitors_Flats_FlatId] FOREIGN KEY ([FlatId]) REFERENCES [Flats] ([FlatId]) ON DELETE CASCADE
);

CREATE TABLE [AmenityBookings] (
    [AmenityBookingId] int NOT NULL IDENTITY,
    [ResidentId] int NOT NULL,
    [AmenityId] int NOT NULL,
    [BookingDate] datetime2 NOT NULL,
    [StartTime] time NOT NULL,
    [EndTime] time NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_AmenityBookings] PRIMARY KEY ([AmenityBookingId]),
    CONSTRAINT [FK_AmenityBookings_Amenities_AmenityId] FOREIGN KEY ([AmenityId]) REFERENCES [Amenities] ([AmenityId]) ON DELETE CASCADE,
    CONSTRAINT [FK_AmenityBookings_Residents_ResidentId] FOREIGN KEY ([ResidentId]) REFERENCES [Residents] ([ResidentId]) ON DELETE CASCADE
);

CREATE TABLE [Complaints] (
    [ComplaintId] int NOT NULL IDENTITY,
    [ResidentId] int NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [PhotoPath] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [AssignedStaffId] nvarchar(max) NULL,
    CONSTRAINT [PK_Complaints] PRIMARY KEY ([ComplaintId]),
    CONSTRAINT [FK_Complaints_Residents_ResidentId] FOREIGN KEY ([ResidentId]) REFERENCES [Residents] ([ResidentId]) ON DELETE CASCADE
);

CREATE TABLE [GateLogs] (
    [GateLogId] int NOT NULL IDENTITY,
    [VisitorId] int NOT NULL,
    [GuardId] nvarchar(450) NOT NULL,
    [EntryTime] datetime2 NOT NULL,
    [ExitTime] datetime2 NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_GateLogs] PRIMARY KEY ([GateLogId]),
    CONSTRAINT [FK_GateLogs_AspNetUsers_GuardId] FOREIGN KEY ([GuardId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_GateLogs_Visitors_VisitorId] FOREIGN KEY ([VisitorId]) REFERENCES [Visitors] ([VisitorId]) ON DELETE CASCADE
);

CREATE INDEX [IX_AmenityBookings_AmenityId] ON [AmenityBookings] ([AmenityId]);

CREATE INDEX [IX_AmenityBookings_ResidentId] ON [AmenityBookings] ([ResidentId]);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

CREATE INDEX [IX_Complaints_ResidentId] ON [Complaints] ([ResidentId]);

CREATE INDEX [IX_GateLogs_GuardId] ON [GateLogs] ([GuardId]);

CREATE INDEX [IX_GateLogs_VisitorId] ON [GateLogs] ([VisitorId]);

CREATE INDEX [IX_MaintenanceBills_FlatId] ON [MaintenanceBills] ([FlatId]);

CREATE INDEX [IX_Residents_FlatId] ON [Residents] ([FlatId]);

CREATE INDEX [IX_Residents_UserId] ON [Residents] ([UserId]);

CREATE INDEX [IX_Visitors_FlatId] ON [Visitors] ([FlatId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260813214304_InitialCreate', N'10.0.11');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Residents] DROP CONSTRAINT [FK_Residents_Flats_FlatId];

DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Residents]') AND [c].[name] = N'FlatId');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Residents] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Residents] ALTER COLUMN [FlatId] int NULL;

ALTER TABLE [Residents] ADD CONSTRAINT [FK_Residents_Flats_FlatId] FOREIGN KEY ([FlatId]) REFERENCES [Flats] ([FlatId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260816091627_MakeResidentFlatOptional', N'10.0.11');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[Notices].[IsEmergency]', N'IsPublished', 'COLUMN';

EXEC sp_rename N'[Notices].[Content]', N'Description', 'COLUMN';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260816154422_UpdateNoticeModel', N'10.0.11');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [PollVotes] (
    [PollVoteId] int NOT NULL IDENTITY,
    [PollId] int NOT NULL,
    [ResidentId] int NOT NULL,
    [SelectedOption] nvarchar(max) NOT NULL,
    [VotedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_PollVotes] PRIMARY KEY ([PollVoteId]),
    CONSTRAINT [FK_PollVotes_Polls_PollId] FOREIGN KEY ([PollId]) REFERENCES [Polls] ([PollId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PollVotes_Residents_ResidentId] FOREIGN KEY ([ResidentId]) REFERENCES [Residents] ([ResidentId]) ON DELETE CASCADE
);

CREATE INDEX [IX_PollVotes_PollId] ON [PollVotes] ([PollId]);

CREATE INDEX [IX_PollVotes_ResidentId] ON [PollVotes] ([ResidentId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260816182834_AddPollVoting', N'10.0.11');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [EmergencyContacts] (
    [EmergencyContactId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [PhoneNumber] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_EmergencyContacts] PRIMARY KEY ([EmergencyContactId])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260817062040_AddEmergencyContacts', N'10.0.11');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [EmergencyAlerts] (
    [EmergencyAlertId] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_EmergencyAlerts] PRIMARY KEY ([EmergencyAlertId])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260817065906_AddEmergencyAlerts', N'10.0.11');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Vehicles] (
    [VehicleId] int NOT NULL IDENTITY,
    [ResidentId] int NOT NULL,
    [VehicleType] nvarchar(max) NOT NULL,
    [Make] nvarchar(max) NOT NULL,
    [Model] nvarchar(max) NOT NULL,
    [RegistrationNumber] nvarchar(max) NOT NULL,
    [Color] nvarchar(max) NULL,
    CONSTRAINT [PK_Vehicles] PRIMARY KEY ([VehicleId]),
    CONSTRAINT [FK_Vehicles_Residents_ResidentId] FOREIGN KEY ([ResidentId]) REFERENCES [Residents] ([ResidentId]) ON DELETE CASCADE
);

CREATE INDEX [IX_Vehicles_ResidentId] ON [Vehicles] ([ResidentId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260817071707_AddVehicles', N'10.0.11');

COMMIT;
GO

