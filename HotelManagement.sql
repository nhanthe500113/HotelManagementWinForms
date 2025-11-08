CREATE DATABASE HotelManagement;
GO

USE HotelManagement;
GO

CREATE TABLE Room (
    RoomID INT IDENTITY(1,1) PRIMARY KEY,
    RoomName NVARCHAR(50) NOT NULL,
    RoomType NVARCHAR(50) NOT NULL,   -- đơn, đôi, VIP...
    Price DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT N'Trống'  -- Trống, Đang thuê, Đang dọn
);
GO

CREATE TABLE Customer (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    CCCD NVARCHAR(20),
    Address NVARCHAR(200)
);
GO

CREATE TABLE Service (
    ServiceID INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName NVARCHAR(100) NOT NULL,
    Price DECIMAL(18,2) NOT NULL
);
GO

CREATE TABLE Booking (
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    RoomID INT NOT NULL,
    CustomerID INT NOT NULL,
    CheckInDate DATETIME NOT NULL,
    CheckOutDate DATETIME,
    TotalAmount DECIMAL(18,2) DEFAULT 0,
    Status NVARCHAR(20) DEFAULT N'Đang ở',  -- Đang ở, Đã trả, Đã hủy
    FOREIGN KEY (RoomID) REFERENCES Room(RoomID),
    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID)
);
GO

CREATE TABLE BookingDetail (
    BookingID INT NOT NULL,
    ServiceID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    SubTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    PRIMARY KEY (BookingID, ServiceID),
    FOREIGN KEY (BookingID) REFERENCES Booking(BookingID),
    FOREIGN KEY (ServiceID) REFERENCES Service(ServiceID)
);

GO



CREATE TABLE Invoice (
    InvoiceID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    InvoiceDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(18,2),
    FOREIGN KEY (BookingID) REFERENCES Booking(BookingID)
);
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100),
    Role NVARCHAR(20) NOT NULL DEFAULT 'Customer',  -- 'Admin' hoặc 'Customer'
    CreatedAt DATETIME DEFAULT GETDATE();
	Email NVARCHAR(100)
);

-- Tạo sẵn 1 tài khoản admin:
INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES ('admin', 'admin123', N'Quản trị viên', 'Admin');

INSERT INTO Room (RoomName, RoomType, Price, Status)
VALUES (N'101', N'Đơn', 300000, N'Trống'),
       (N'102', N'Đôi', 450000, N'Trống'),
       (N'201', N'VIP', 800000, N'Trống');

INSERT INTO Service (ServiceName, Price)
VALUES (N'Ăn sáng', 50000),
       (N'Giặt ủi', 30000),
       (N'Thuê xe máy', 150000);

	   SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Room';




select* from Invoice

SELECT * FROM BookingDetail WHERE BookingID = 1;


SELECT i.InvoiceID, i.BookingID, c.FullName AS CustomerName, 
       r.RoomName, i.InvoiceDate, i.TotalAmount
FROM Invoice i
JOIN Booking b ON i.BookingID = b.BookingID
JOIN Customer c ON b.CustomerID = c.CustomerID
JOIN Room r ON b.RoomID = r.RoomID;

ALTER TABLE Users
ADD Email NVARCHAR(100);

SELECT BookingID, RoomID, CheckInDate, CheckOutDate, TotalAmount
FROM Booking
WHERE BookingID = 14;

SELECT BookingID, ServiceID, Quantity, SubTotal
FROM BookingDetail
WHERE BookingID = 14;

SELECT 
    i.InvoiceID,
    i.InvoiceDate,
    c.FullName AS CustomerName,
    r.RoomName,
    r.RoomType,
    r.Price AS RoomPrice,
    b.CheckInDate,
    b.CheckOutDate,
    ISNULL(SUM(bd.SubTotal), 0) AS ServiceTotal,
    b.TotalAmount AS TotalAmount
FROM Invoice i
JOIN Booking b ON i.BookingID = b.BookingID
JOIN Customer c ON b.CustomerID = c.CustomerID
JOIN Room r ON b.RoomID = r.RoomID
LEFT JOIN BookingDetail bd ON b.BookingID = bd.BookingID
WHERE i.BookingID = @BookingID
GROUP BY i.InvoiceID, i.InvoiceDate, c.FullName, r.RoomName, r.RoomType, r.Price,
         b.CheckInDate, b.CheckOutDate, b.TotalAmount;

SELECT 
    i.InvoiceID,
    i.InvoiceDate,
    c.FullName AS CustomerName,
    r.RoomName,
    r.RoomType,
    r.Price AS RoomPrice,
    b.CheckInDate,
    b.CheckOutDate,
    ISNULL(SUM(bd.SubTotal), 0) AS ServiceTotal,
    b.TotalAmount AS TotalAmount
FROM Invoice i
JOIN Booking b ON i.BookingID = b.BookingID
JOIN Customer c ON b.CustomerID = c.CustomerID
JOIN Room r ON b.RoomID = r.RoomID
LEFT JOIN BookingDetail bd ON b.BookingID = bd.BookingID
GROUP BY i.InvoiceID, i.InvoiceDate, c.FullName, r.RoomName, r.RoomType, r.Price,
         b.CheckInDate, b.CheckOutDate, b.TotalAmount;

