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
CREATE TABLE [Doctors] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Specialty] nvarchar(50) NOT NULL,
    [Cabinet] int NOT NULL,
    CONSTRAINT [PK_Doctors] PRIMARY KEY ([Id])
);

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

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cabinet', N'FullName', N'Specialty') AND [object_id] = OBJECT_ID(N'[Doctors]'))
    SET IDENTITY_INSERT [Doctors] ON;
INSERT INTO [Doctors] ([Id], [Cabinet], [FullName], [Specialty])
VALUES (1, 101, N'Мельник Ольга Василівна', N'терапевт'),
(2, 205, N'Бойко Сергій Миколайович', N'кардіолог'),
(3, 210, N'Кравець Наталія Іванівна', N'невролог');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cabinet', N'FullName', N'Specialty') AND [object_id] = OBJECT_ID(N'[Doctors]'))
    SET IDENTITY_INSERT [Doctors] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BirthDate', N'CardNumber', N'DoctorId', N'FullName', N'IsArchived', N'Phone') AND [object_id] = OBJECT_ID(N'[Patients]'))
    SET IDENTITY_INSERT [Patients] ON;
INSERT INTO [Patients] ([Id], [BirthDate], [CardNumber], [DoctorId], [FullName], [IsArchived], [Phone])
VALUES (1, '1958-02-14T00:00:00.0000000', N'10000001', 1, N'Коваленко Іван Петрович', CAST(0 AS bit), N'+380501112233'),
(2, '1990-07-03T00:00:00.0000000', N'10000002', 2, N'Сидоренко Марія Олегівна', CAST(0 AS bit), N'+380672223344'),
(3, '1975-11-21T00:00:00.0000000', N'10000003', 1, N'Ткаченко Олег Іванович', CAST(0 AS bit), N'+380933334455'),
(4, '2001-05-09T00:00:00.0000000', N'10000004', 3, N'Литвин Анна Сергіївна', CAST(0 AS bit), N'+380664445566'),
(5, '1949-01-30T00:00:00.0000000', N'10000005', 2, N'Гончар Петро Миколайович', CAST(0 AS bit), N'+380505556677'),
(6, '1985-09-17T00:00:00.0000000', N'10000006', 3, N'Савчук Ірина Василівна', CAST(0 AS bit), N'+380976667788'),
(7, '1962-04-02T00:00:00.0000000', N'10000007', 1, N'Бондар Василь Андрійович', CAST(0 AS bit), N'+380687778899'),
(8, '2004-12-25T00:00:00.0000000', N'10000008', 2, N'Остапенко Юлія Романівна', CAST(0 AS bit), N'+380638889900'),
(9, '1955-08-08T00:00:00.0000000', N'10000009', 2, N'Шевчук Андрій Олегович', CAST(0 AS bit), N'+380951231231'),
(10, '1998-03-19T00:00:00.0000000', N'10000010', 3, N'Кузьменко Дарина Ігорівна', CAST(0 AS bit), N'+380731112244');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BirthDate', N'CardNumber', N'DoctorId', N'FullName', N'IsArchived', N'Phone') AND [object_id] = OBJECT_ID(N'[Patients]'))
    SET IDENTITY_INSERT [Patients] OFF;

CREATE UNIQUE INDEX [IX_Patients_CardNumber] ON [Patients] ([CardNumber]);

CREATE INDEX [IX_Patients_DoctorId] ON [Patients] ([DoctorId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261209061254_InitialCreate', N'10.0.16');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Patients] ADD [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE());

UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Patients] SET [CreatedAt] = '2026-12-01T00:00:00.0000000'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261209061432_AddCreatedAt', N'10.0.16');

COMMIT;
GO

