SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

IF OBJECT_ID(N'dbo.Bookings', N'U') IS NULL
CREATE TABLE dbo.Bookings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(16) NOT NULL,
    ServiceName NVARCHAR(100) NOT NULL,
    StylistName NVARCHAR(100) NOT NULL,
    BookingTimeUtc DATETIME2 NOT NULL,
    Status NVARCHAR(20) NOT NULL
);

-- One active booking per stylist per time. Cancelled bookings free the slot.
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_Bookings_Stylist_Time' AND object_id = OBJECT_ID(N'dbo.Bookings'))
CREATE UNIQUE INDEX IX_Bookings_Stylist_Time
    ON dbo.Bookings (StylistName, BookingTimeUtc)
    WHERE Status <> 'Cancelled';
