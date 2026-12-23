USE FleetPortfolio;
GO
-- Fictional records only; no real fleet or personal data.
IF NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE RegistrationNumber=N'KA01AB1234')
    INSERT dbo.Vehicles (RegistrationNumber, MakeModel, IsActive) VALUES (N'KA01AB1234', N'Demo Van', 1);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Drivers WHERE LicenseNumber=N'DL-DEMO-001')
    INSERT dbo.Drivers (LicenseNumber, FullName, IsActive) VALUES (N'DL-DEMO-001', N'Sample Driver', 1);
GO
