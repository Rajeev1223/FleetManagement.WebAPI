USE FleetPortfolio;
GO
CREATE OR ALTER PROCEDURE dbo.User_FindByEmail @Email NVARCHAR(254)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Email, PasswordHash, Role FROM dbo.AppUsers WHERE Email = @Email;
END;
GO
-- Used only by local provisioning CLI. Restrict EXECUTE on this procedure in deployed environments.
CREATE OR ALTER PROCEDURE dbo.User_Upsert
    @Email NVARCHAR(254), @PasswordHash NVARCHAR(512), @Role NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    UPDATE dbo.AppUsers WITH (UPDLOCK, SERIALIZABLE)
    SET PasswordHash=@PasswordHash, Role=@Role WHERE Email=@Email;
    IF @@ROWCOUNT=0
        INSERT dbo.AppUsers (Email, PasswordHash, Role) VALUES (@Email,@PasswordHash,@Role);
    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Vehicle_List @Offset INT=0, @PageSize INT=20
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, RegistrationNumber, MakeModel, IsActive FROM dbo.Vehicles
    ORDER BY Id OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Vehicle_Get @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, RegistrationNumber, MakeModel, IsActive FROM dbo.Vehicles WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Vehicle_Create @RegistrationNumber NVARCHAR(20), @MakeModel NVARCHAR(80), @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Vehicles (RegistrationNumber, MakeModel, IsActive)
    OUTPUT inserted.Id, inserted.RegistrationNumber, inserted.MakeModel, inserted.IsActive
    VALUES (@RegistrationNumber, @MakeModel, @IsActive);
END;
GO
CREATE OR ALTER PROCEDURE dbo.Vehicle_Update @Id INT, @RegistrationNumber NVARCHAR(20), @MakeModel NVARCHAR(80), @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Vehicles SET RegistrationNumber=@RegistrationNumber, MakeModel=@MakeModel, IsActive=@IsActive
    OUTPUT inserted.Id, inserted.RegistrationNumber, inserted.MakeModel, inserted.IsActive
    WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Vehicle_Delete @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.Vehicles WHERE Id=@Id;
    SELECT @@ROWCOUNT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.Driver_List @Offset INT=0, @PageSize INT=20
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, LicenseNumber, FullName, IsActive FROM dbo.Drivers
    ORDER BY Id OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Driver_Get @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, LicenseNumber, FullName, IsActive FROM dbo.Drivers WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Driver_Create @LicenseNumber NVARCHAR(30), @FullName NVARCHAR(100), @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Drivers (LicenseNumber, FullName, IsActive)
    OUTPUT inserted.Id, inserted.LicenseNumber, inserted.FullName, inserted.IsActive
    VALUES (@LicenseNumber, @FullName, @IsActive);
END;
GO
CREATE OR ALTER PROCEDURE dbo.Driver_Update @Id INT, @LicenseNumber NVARCHAR(30), @FullName NVARCHAR(100), @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Drivers SET LicenseNumber=@LicenseNumber, FullName=@FullName, IsActive=@IsActive
    OUTPUT inserted.Id, inserted.LicenseNumber, inserted.FullName, inserted.IsActive
    WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.Driver_Delete @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.Drivers WHERE Id=@Id;
    SELECT @@ROWCOUNT;
END;
GO
