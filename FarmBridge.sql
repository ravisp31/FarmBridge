CREATE DATABASE FarmBridgeDB;
GO

USE FarmBridgeDB;
GO
CREATE TABLE UserAccounts (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(MAX) NOT NULL,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NOT NULL,
    Password NVARCHAR(MAX) NOT NULL,
    Role NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Crops (
    CropId INT IDENTITY(1,1) PRIMARY KEY,
    FarmerName NVARCHAR(MAX) NOT NULL,
    CropName NVARCHAR(MAX) NOT NULL,
    Category NVARCHAR(MAX) NOT NULL,
    Location NVARCHAR(MAX) NOT NULL,
    AvailableQuantityKg INT NOT NULL,
    PricePerKg DECIMAL(18,2) NOT NULL,
    FarmerPhone NVARCHAR(MAX) NOT NULL
);
GO

CREATE TABLE BulkOrders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    CropId INT NOT NULL FOREIGN KEY REFERENCES Crops(CropId) ON DELETE CASCADE,
    BuyerName NVARCHAR(MAX) NOT NULL,
    BuyerPhone NVARCHAR(MAX) NOT NULL,
    OrderQuantityKg INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(MAX) NOT NULL DEFAULT 'Confirmed'
);
GO

CREATE PROCEDURE sp_CreateUserAccount
    @FullName NVARCHAR(MAX),
    @Username NVARCHAR(100),
    @Email NVARCHAR(150),
    @Phone NVARCHAR(20),
    @Password NVARCHAR(MAX),
    @Role NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO UserAccounts (FullName, Username, Email, Phone, Password, Role)
    VALUES (@FullName, @Username, @Email, @Phone, @Password, @Role);
END
GO

CREATE PROCEDURE sp_LoginUser
    @LoginId NVARCHAR(150),
    @Password NVARCHAR(MAX),
    @Role NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, FullName, Username, Email, Phone, Role
    FROM UserAccounts
    WHERE (LOWER(Username) = LOWER(@LoginId) OR LOWER(Email) = LOWER(@LoginId))
      AND Password = @Password
      AND Role = @Role;
END
GO


CREATE PROCEDURE sp_UpdateUserPassword
    @LoginId NVARCHAR(150),
    @Phone NVARCHAR(20),
    @NewPassword NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE UserAccounts
    SET Password = @NewPassword
    WHERE (LOWER(Username) = LOWER(@LoginId) OR LOWER(Email) = LOWER(@LoginId))
      AND Phone = @Phone;
END
GO


CREATE PROCEDURE sp_DeleteUserAccount
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM UserAccounts WHERE UserId = @UserId;
END
GO


CREATE PROCEDURE sp_AddCrop
    @FarmerName NVARCHAR(MAX),
    @CropName NVARCHAR(MAX),
    @Category NVARCHAR(MAX),
    @Location NVARCHAR(MAX),
    @AvailableQuantityKg INT,
    @PricePerKg DECIMAL(18,2),
    @FarmerPhone NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Crops (FarmerName, CropName, Category, Location, AvailableQuantityKg, PricePerKg, FarmerPhone)
    VALUES (@FarmerName, @CropName, @Category, @Location, @AvailableQuantityKg, @PricePerKg, @FarmerPhone);
END
GO

CREATE PROCEDURE sp_GetCrops
    @Category NVARCHAR(100) = '',
    @Location NVARCHAR(100) = ''
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CropId, FarmerName, CropName, Category, Location, AvailableQuantityKg, PricePerKg, FarmerPhone
    FROM Crops
    WHERE (@Category = '' OR Category = @Category)
      AND (@Location = '' OR Location LIKE '%' + @Location + '%')
    ORDER BY CropId DESC;
END
GO

CREATE PROCEDURE sp_UpdateCrop
    @CropId INT,
    @FarmerName NVARCHAR(MAX),
    @CropName NVARCHAR(MAX),
    @Category NVARCHAR(MAX),
    @Location NVARCHAR(MAX),
    @AvailableQuantityKg INT,
    @PricePerKg DECIMAL(18,2),
    @FarmerPhone NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Crops
    SET FarmerName = @FarmerName,
        CropName = @CropName,
        Category = @Category,
        Location = @Location,
        AvailableQuantityKg = @AvailableQuantityKg,
        PricePerKg = @PricePerKg,
        FarmerPhone = @FarmerPhone
    WHERE CropId = @CropId;
END
GO


CREATE PROCEDURE sp_DeleteCrop
    @CropId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Crops WHERE CropId = @CropId;
END
GO

CREATE PROCEDURE sp_PlaceBulkOrder
    @CropId INT,
    @BuyerName NVARCHAR(MAX),
    @BuyerPhone NVARCHAR(MAX),
    @OrderQuantityKg INT,
    @TotalAmount DECIMAL(18,2),
    @Status NVARCHAR(MAX) = 'Confirmed'
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO BulkOrders (CropId, BuyerName, BuyerPhone, OrderQuantityKg, TotalAmount, OrderDate, Status)
    VALUES (@CropId, @BuyerName, @BuyerPhone, @OrderQuantityKg, @TotalAmount, GETDATE(), @Status);

    
    UPDATE Crops
    SET AvailableQuantityKg = AvailableQuantityKg - @OrderQuantityKg
    WHERE CropId = @CropId;
END
GO

CREATE PROCEDURE sp_GetBulkOrders
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        o.OrderId,
        o.CropId,
        c.CropName,
        c.FarmerName,
        c.FarmerPhone,
        o.BuyerName,
        o.BuyerPhone,
        o.OrderQuantityKg,
        o.TotalAmount,
        o.OrderDate,
        o.Status
    FROM BulkOrders o
    INNER JOIN Crops c ON o.CropId = c.CropId
    ORDER BY o.OrderDate DESC;
END
GO

CREATE PROCEDURE sp_UpdateBulkOrderStatus
    @OrderId INT,
    @Status NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE BulkOrders
    SET Status = @Status
    WHERE OrderId = @OrderId;
END
GO
CREATE PROCEDURE sp_DeleteBulkOrder
    @OrderId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM BulkOrders WHERE OrderId = @OrderId;
END
GO
SELECT * FROM UserAccounts;
SELECT * FROM Crops;
SELECT * FROM BulkOrders;
GO
