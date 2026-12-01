-- ======================================================================================
-- AUTONEX - SISTEMA DE MANTENIMIENTO AUTOMOTRIZ
-- MÓDULO AA01: AUTENTICACIÓN SEGURA Y GESTIÓN DE ROLES CON ASP.NET CORE IDENTITY
-- INSTITUTO SUPERIOR TECNOLÓGICO CORDILLERA - CARRERA DE DESARROLLO DE SOFTWARE
-- BASE DE DATOS EXCLUSIVA: MantenimientosAutos
-- ======================================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'MantenimientosAutos')
BEGIN
    CREATE DATABASE [MantenimientosAutos];
    PRINT 'Base de datos MantenimientosAutos creada exitosamente.';
END
GO

USE [MantenimientosAutos];
GO

-- 1. TABLA: AspNetRoles (Roles del Sistema)
IF OBJECT_ID(N'[dbo].[AspNetRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetRoles] (
        [Id] NVARCHAR(450) NOT NULL,
        [Name] NVARCHAR(256) NULL,
        [NormalizedName] NVARCHAR(256) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    CREATE UNIQUE NONCLUSTERED INDEX [RoleNameIndex] 
        ON [dbo].[AspNetRoles]([NormalizedName] ASC) 
        WHERE [NormalizedName] IS NOT NULL;

    PRINT 'Tabla AspNetRoles creada.';
END
GO

-- 2. TABLA: AspNetUsers (Usuarios con Campos Personalizados: Cedula, NombreCompleto, Telefono, EstaActivo, FechaRegistro)
IF OBJECT_ID(N'[dbo].[AspNetUsers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUsers] (
        [Id] NVARCHAR(450) NOT NULL,
        [UserName] NVARCHAR(256) NULL,
        [NormalizedUserName] NVARCHAR(256) NULL,
        [Email] NVARCHAR(256) NULL,
        [NormalizedEmail] NVARCHAR(256) NULL,
        [EmailConfirmed] BIT NOT NULL,
        [PasswordHash] NVARCHAR(MAX) NULL,
        [SecurityStamp] NVARCHAR(MAX) NULL,
        [ConcurrencyStamp] NVARCHAR(MAX) NULL,
        [PhoneNumber] NVARCHAR(MAX) NULL,
        [PhoneNumberConfirmed] BIT NOT NULL,
        [TwoFactorEnabled] BIT NOT NULL,
        [LockoutEnd] DATETIMEOFFSET NULL,
        [LockoutEnabled] BIT NOT NULL,
        [AccessFailedCount] INT NOT NULL,
        -- Campos adicionales de negocio para el proyecto AUTONEX
        [NombreCompleto] NVARCHAR(100) NOT NULL,
        [Cedula] NVARCHAR(10) NOT NULL,
        [Telefono] NVARCHAR(15) NULL,
        [FechaRegistro] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        [EstaActivo] BIT NOT NULL DEFAULT 1,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    CREATE NONCLUSTERED INDEX [EmailIndex] 
        ON [dbo].[AspNetUsers]([NormalizedEmail] ASC);

    CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex] 
        ON [dbo].[AspNetUsers]([NormalizedUserName] ASC) 
        WHERE [NormalizedUserName] IS NOT NULL;

    -- Índice único para la cédula ecuatoriana de 10 dígitos
    CREATE UNIQUE NONCLUSTERED INDEX [IX_ApplicationUsers_Cedula] 
        ON [dbo].[AspNetUsers]([Cedula] ASC);

    PRINT 'Tabla AspNetUsers creada con campos extendidos e índices de unicidad.';
END
GO

-- 3. TABLA: AspNetUserRoles (Relación Muchos a Muchos entre Usuarios y Roles)
IF OBJECT_ID(N'[dbo].[AspNetUserRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserRoles] (
        [UserId] NVARCHAR(450) NOT NULL,
        [RoleId] NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) 
            REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) 
            REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_AspNetUserRoles_RoleId] 
        ON [dbo].[AspNetUserRoles]([RoleId] ASC);

    PRINT 'Tabla AspNetUserRoles creada.';
END
GO

-- 4. TABLA: AspNetRoleClaims (Reclamos de Roles)
IF OBJECT_ID(N'[dbo].[AspNetRoleClaims]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetRoleClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [RoleId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) 
            REFERENCES [dbo].[AspNetRoles] ([Id]) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_AspNetRoleClaims_RoleId] 
        ON [dbo].[AspNetRoleClaims]([RoleId] ASC);

    PRINT 'Tabla AspNetRoleClaims creada.';
END
GO

-- 5. TABLA: AspNetUserClaims (Reclamos de Usuarios)
IF OBJECT_ID(N'[dbo].[AspNetUserClaims]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserClaims] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [UserId] NVARCHAR(450) NOT NULL,
        [ClaimType] NVARCHAR(MAX) NULL,
        [ClaimValue] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) 
            REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_AspNetUserClaims_UserId] 
        ON [dbo].[AspNetUserClaims]([UserId] ASC);

    PRINT 'Tabla AspNetUserClaims creada.';
END
GO

-- 6. TABLA: AspNetUserLogins (Inicios de Sesión Externos)
IF OBJECT_ID(N'[dbo].[AspNetUserLogins]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserLogins] (
        [LoginProvider] NVARCHAR(450) NOT NULL,
        [ProviderKey] NVARCHAR(450) NOT NULL,
        [ProviderDisplayName] NVARCHAR(MAX) NULL,
        [UserId] NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED ([LoginProvider] ASC, [ProviderKey] ASC),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) 
            REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_AspNetUserLogins_UserId] 
        ON [dbo].[AspNetUserLogins]([UserId] ASC);

    PRINT 'Tabla AspNetUserLogins creada.';
END
GO

-- 7. TABLA: AspNetUserTokens (Tokens para Recuperación de Contraseña y 2FA)
IF OBJECT_ID(N'[dbo].[AspNetUserTokens]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserTokens] (
        [UserId] NVARCHAR(450) NOT NULL,
        [LoginProvider] NVARCHAR(450) NOT NULL,
        [Name] NVARCHAR(450) NOT NULL,
        [Value] NVARCHAR(MAX) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED ([UserId] ASC, [LoginProvider] ASC, [Name] ASC),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) 
            REFERENCES [dbo].[AspNetUsers] ([Id]) ON DELETE CASCADE
    );

    PRINT 'Tabla AspNetUserTokens creada.';
END
GO

-- 8. SEMBRADO DE ROLES BASE ('Administrador' y 'Cliente')
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'ADMINISTRADOR')
BEGIN
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES ('r-admin-001', 'Administrador', 'ADMINISTRADOR', NEWID());
    PRINT 'Rol Administrador insertado.';
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'CLIENTE')
BEGIN
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES ('r-cliente-002', 'Cliente', 'CLIENTE', NEWID());
    PRINT 'Rol Cliente insertado.';
END
GO

PRINT '========================================================================';
PRINT 'Estructura de Base de Datos para Módulo AA01 Autenticación Segura lista.';
PRINT 'Base de Datos Exclusiva: MantenimientosAutos en SQL Server.';
PRINT '========================================================================';
