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
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130182626_InitialCreate'
)
BEGIN
    CREATE TABLE [Personas] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(80) NOT NULL,
        [Apellido] nvarchar(80) NOT NULL,
        [Email] nvarchar(120) NOT NULL,
        [Telefono] nvarchar(30) NOT NULL,
        [TipoPersona] nvarchar(8) NOT NULL,
        [Especialidad] nvarchar(100) NULL,
        [NumeroSocio] nvarchar(30) NULL,
        [FechaVencimiento] date NULL,
        CONSTRAINT [PK_Personas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130182626_InitialCreate'
)
BEGIN
    CREATE TABLE [Clases] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NOT NULL,
        [Descripcion] nvarchar(300) NOT NULL,
        [FechaHora] datetime2 NOT NULL,
        [DuracionMinutos] int NOT NULL,
        [CupoMaximo] int NOT NULL,
        [ProfesorId] int NOT NULL,
        CONSTRAINT [PK_Clases] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Clases_Personas_ProfesorId] FOREIGN KEY ([ProfesorId]) REFERENCES [Personas] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130182626_InitialCreate'
)
BEGIN
    CREATE TABLE [Inscripciones] (
        [Id] int NOT NULL IDENTITY,
        [SocioId] int NOT NULL,
        [ClaseId] int NOT NULL,
        [FechaInscripcion] datetime2 NOT NULL,
        [Estado] int NOT NULL,
        CONSTRAINT [PK_Inscripciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Inscripciones_Clases_ClaseId] FOREIGN KEY ([ClaseId]) REFERENCES [Clases] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Inscripciones_Personas_SocioId] FOREIGN KEY ([SocioId]) REFERENCES [Personas] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130182626_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Clases_ProfesorId] ON [Clases] ([ProfesorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130182626_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Inscripciones_ClaseId] ON [Inscripciones] ([ClaseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130182626_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Inscripciones_SocioId] ON [Inscripciones] ([SocioId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130182626_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261130182626_InitialCreate', N'8.0.5');
END;
GO

COMMIT;
GO

