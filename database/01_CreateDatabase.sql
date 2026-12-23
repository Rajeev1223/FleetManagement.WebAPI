-- Run on a local SQL Server / LocalDB instance from SSMS.
USE master;
GO
IF DB_ID(N'FleetPortfolio') IS NULL CREATE DATABASE FleetPortfolio;
GO
USE FleetPortfolio;
GO
IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NULL
CREATE TABLE dbo.AppUsers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(254) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(512) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN (N'Admin', N'Reader'))
);
GO
IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
CREATE TABLE dbo.Vehicles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RegistrationNumber NVARCHAR(20) NOT NULL UNIQUE,
    MakeModel NVARCHAR(80) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
GO
IF OBJECT_ID(N'dbo.Drivers', N'U') IS NULL
CREATE TABLE dbo.Drivers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LicenseNumber NVARCHAR(30) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
GO
