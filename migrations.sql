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
    WHERE [MigrationId] = N'20261209061254_InitialCreate'
)
BEGIN
    CREATE TABLE [Doctors] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(100) NOT NULL,
        [Specialty] nvarchar(50) NOT NULL,
        [Cabinet] int NOT NULL,
        CONSTRAINT [PK_Doctors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061254_InitialCreate'
)
BEGIN
    CREATE TABLE [Patients] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(100) NOT NULL,
        [BirthDate] datetime2 NOT NULL,
        [Phone] nvarchar(13) NOT NULL,
        [CardNumber] nvarchar(8) NOT NULL,
        [IsArchived] bit NOT NULL,
        [DoctorId] int NOT NULL,
        CONSTRAINT [PK_Patients] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Patients_Doctors_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061254_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cabinet', N'FullName', N'Specialty') AND [object_id] = OBJECT_ID(N'[Doctors]'))
        SET IDENTITY_INSERT [Doctors] ON;
    EXEC(N'INSERT INTO [Doctors] ([Id], [Cabinet], [FullName], [Specialty])
    VALUES (1, 101, N''Мельник Ольга Василівна'', N''терапевт''),
    (2, 205, N''Бойко Сергій Миколайович'', N''кардіолог''),
    (3, 210, N''Кравець Наталія Іванівна'', N''невролог'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cabinet', N'FullName', N'Specialty') AND [object_id] = OBJECT_ID(N'[Doctors]'))
        SET IDENTITY_INSERT [Doctors] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061254_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BirthDate', N'CardNumber', N'DoctorId', N'FullName', N'IsArchived', N'Phone') AND [object_id] = OBJECT_ID(N'[Patients]'))
        SET IDENTITY_INSERT [Patients] ON;
    EXEC(N'INSERT INTO [Patients] ([Id], [BirthDate], [CardNumber], [DoctorId], [FullName], [IsArchived], [Phone])
    VALUES (1, ''1958-02-14T00:00:00.0000000'', N''10000001'', 1, N''Коваленко Іван Петрович'', CAST(0 AS bit), N''+380501112233''),
    (2, ''1990-07-03T00:00:00.0000000'', N''10000002'', 2, N''Сидоренко Марія Олегівна'', CAST(0 AS bit), N''+380672223344''),
    (3, ''1975-11-21T00:00:00.0000000'', N''10000003'', 1, N''Ткаченко Олег Іванович'', CAST(0 AS bit), N''+380933334455''),
    (4, ''2001-05-09T00:00:00.0000000'', N''10000004'', 3, N''Литвин Анна Сергіївна'', CAST(0 AS bit), N''+380664445566''),
    (5, ''1949-01-30T00:00:00.0000000'', N''10000005'', 2, N''Гончар Петро Миколайович'', CAST(0 AS bit), N''+380505556677''),
    (6, ''1985-09-17T00:00:00.0000000'', N''10000006'', 3, N''Савчук Ірина Василівна'', CAST(0 AS bit), N''+380976667788''),
    (7, ''1962-04-02T00:00:00.0000000'', N''10000007'', 1, N''Бондар Василь Андрійович'', CAST(0 AS bit), N''+380687778899''),
    (8, ''2004-12-25T00:00:00.0000000'', N''10000008'', 2, N''Остапенко Юлія Романівна'', CAST(0 AS bit), N''+380638889900''),
    (9, ''1955-08-08T00:00:00.0000000'', N''10000009'', 2, N''Шевчук Андрій Олегович'', CAST(0 AS bit), N''+380951231231''),
    (10, ''1998-03-19T00:00:00.0000000'', N''10000010'', 3, N''Кузьменко Дарина Ігорівна'', CAST(0 AS bit), N''+380731112244'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BirthDate', N'CardNumber', N'DoctorId', N'FullName', N'IsArchived', N'Phone') AND [object_id] = OBJECT_ID(N'[Patients]'))
        SET IDENTITY_INSERT [Patients] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061254_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Patients_CardNumber] ON [Patients] ([CardNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061254_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Patients_DoctorId] ON [Patients] ([DoctorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061254_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209061254_InitialCreate', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    ALTER TABLE [Patients] ADD [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE());
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    EXEC(N'UPDATE [Patients] SET [CreatedAt] = ''2026-12-01T00:00:00.0000000''
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209061432_AddCreatedAt'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209061432_AddCreatedAt', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213103838_AddRowVersion'
)
BEGIN
    ALTER TABLE [Patients] ADD [RowVersion] rowversion NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213103838_AddRowVersion'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261213103838_AddRowVersion', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    CREATE TABLE [Appointments] (
        [Id] int NOT NULL IDENTITY,
        [DoctorId] int NOT NULL,
        [VisitTime] datetime2 NOT NULL,
        [PatientName] nvarchar(100) NOT NULL,
        [Phone] nvarchar(13) NOT NULL,
        [Complaint] nvarchar(200) NULL,
        [UserId] nvarchar(450) NOT NULL,
        [UserEmail] nvarchar(256) NULL,
        CONSTRAINT [PK_Appointments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Appointments_Doctors_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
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
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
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
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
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
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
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
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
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
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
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
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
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
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Appointments_DoctorId_VisitTime] ON [Appointments] ([DoctorId], [VisitTime]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261213105047_AddIdentityAndAppointments'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261213105047_AddIdentityAndAppointments', N'10.0.16');
END;

COMMIT;
GO

