IF NOT EXISTS (SELECT 1 FROM [Personas])
BEGIN
    SET IDENTITY_INSERT [Personas] ON;

    INSERT INTO [Personas] ([Id], [Nombre], [Apellido], [Email], [Telefono], [TipoPersona], [Especialidad], [NumeroSocio], [FechaVencimiento])
    VALUES
        (1, N'Ana', N'López', N'ana.lopez@gimnasio.com', N'555-1001', N'Profesor', N'Yoga y pilates', NULL, NULL),
        (2, N'Carlos', N'Ruiz', N'carlos.ruiz@gimnasio.com', N'555-1002', N'Profesor', N'Fuerza y musculación', NULL, NULL),
        (3, N'Lucía', N'Torres', N'lucia.torres@gimnasio.com', N'555-1003', N'Profesor', N'Cardio y functional', NULL, NULL),
        (4, N'Martina', N'Gómez', N'martina.gomez@mail.com', N'555-2001', N'Socio', NULL, N'S-001', DATEADD(DAY, 45, CAST(GETDATE() AS date))),
        (5, N'Joaquín', N'Pérez', N'joaquin.perez@mail.com', N'555-2002', N'Socio', NULL, N'S-002', DATEADD(DAY, 60, CAST(GETDATE() AS date))),
        (6, N'Valeria', N'Sosa', N'valeria.sosa@mail.com', N'555-2003', N'Socio', NULL, N'S-003', DATEADD(DAY, -5, CAST(GETDATE() AS date))),
        (7, N'Nicolás', N'Díaz', N'nicolas.diaz@mail.com', N'555-2004', N'Socio', NULL, N'S-004', DATEADD(DAY, 90, CAST(GETDATE() AS date)));

    SET IDENTITY_INSERT [Personas] OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM [Clases])
BEGIN
    SET IDENTITY_INSERT [Clases] ON;

    INSERT INTO [Clases] ([Id], [Nombre], [Descripcion], [FechaHora], [DuracionMinutos], [CupoMaximo], [ProfesorId])
    VALUES
        (1, N'Yoga para principiantes', N'Clase de introducción al yoga', DATEADD(HOUR, 9, CAST(DATEADD(DAY, 2, CAST(GETDATE() AS date)) AS datetime2)), 60, 3, 1),
        (2, N'Funcional', N'Entrenamiento funcional en circuito', DATEADD(HOUR, 18, CAST(DATEADD(DAY, 3, CAST(GETDATE() AS date)) AS datetime2)), 45, 2, 3),
        (3, N'Musculación', N'Rutina de fuerza para todos los niveles', DATEADD(HOUR, 10, CAST(DATEADD(DAY, 4, CAST(GETDATE() AS date)) AS datetime2)), 60, 5, 2);

    SET IDENTITY_INSERT [Clases] OFF;
END;
GO

IF NOT EXISTS (SELECT 1 FROM [Inscripciones])
BEGIN
    SET IDENTITY_INSERT [Inscripciones] ON;

    INSERT INTO [Inscripciones] ([Id], [SocioId], [ClaseId], [FechaInscripcion], [Estado])
    VALUES
        (1, 4, 1, GETDATE(), 0),
        (2, 5, 1, GETDATE(), 0);

    SET IDENTITY_INSERT [Inscripciones] OFF;
END;
GO
