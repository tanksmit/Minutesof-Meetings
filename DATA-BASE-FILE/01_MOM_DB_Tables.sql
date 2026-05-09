-- ============================================================
-- FILE    : 01_MOM_DB_Tables.sql
-- PROJECT : MOM (Minutes of Meeting) Database
-- DESC    : Creates all tables. Run this file FIRST.
-- ============================================================

--CREATE DATABASE MOM_DB
--GO
--USE MOM_DB
--GO

-- =====================
-- TABLE : [User]
-- =====================
CREATE TABLE [User]
(
    UserID       INT           IDENTITY(1,1) PRIMARY KEY,
    UserName     NVARCHAR(100) NOT NULL,
    UserPassword NVARCHAR(100) NOT NULL
);
GO

-- =====================
-- TABLE : MOM_Department
-- =====================
CREATE TABLE MOM_Department (
    DepartmentID   INT           IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL,
    UserID         INT           NOT NULL,
    Created        DATETIME      DEFAULT GETDATE(),
    Modified       DATETIME      NOT NULL,
    FOREIGN KEY (UserID) REFERENCES [User](UserID)
);
GO

-- =====================
-- TABLE : MOM_MeetingType
-- =====================
CREATE TABLE MOM_MeetingType (
    MeetingTypeID   INT           IDENTITY(1,1) PRIMARY KEY,
    MeetingTypeName NVARCHAR(100) NOT NULL,
    Remarks         NVARCHAR(100) NOT NULL,
    UserID          INT           NOT NULL,
    Created         DATETIME      DEFAULT GETDATE(),
    Modified        DATETIME      NOT NULL,
    FOREIGN KEY (UserID) REFERENCES [User](UserID)
);
GO

-- =====================
-- TABLE : MOM_MeetingVenue
-- =====================
CREATE TABLE MOM_MeetingVenue (
    MeetingVenueID   INT           IDENTITY(1,1) PRIMARY KEY,
    MeetingVenueName NVARCHAR(100) NOT NULL,
    UserID           INT           NOT NULL,
    Created          DATETIME      DEFAULT GETDATE(),
    Modified         DATETIME      NOT NULL,
    FOREIGN KEY (UserID) REFERENCES [User](UserID)
);
GO

-- =====================
-- TABLE : MOM_Staff
-- =====================
CREATE TABLE MOM_Staff (
    StaffID      INT           IDENTITY(1,1) PRIMARY KEY,
    DepartmentID INT           NOT NULL,
    StaffName    NVARCHAR(50)  NOT NULL,
    MobileNo     NVARCHAR(20)  NOT NULL,
    EmailAddress NVARCHAR(50)  NOT NULL,
    Remarks      NVARCHAR(250),
    UserID       INT           NOT NULL,
    Created      DATETIME      DEFAULT GETDATE() NOT NULL,
    Modified     DATETIME      NOT NULL,
    FOREIGN KEY (DepartmentID) REFERENCES MOM_Department(DepartmentID),
    FOREIGN KEY (UserID)       REFERENCES [User](UserID)
);
GO

-- =====================
-- TABLE : MOM_Meetings
-- =====================
CREATE TABLE MOM_Meetings (
    MeetingID            INT           IDENTITY(1,1) PRIMARY KEY,
    MeetingDate          DATETIME      NOT NULL,
    MeetingVenueID       INT           NOT NULL,
    MeetingTypeID        INT           NOT NULL,
    DepartmentID         INT           NOT NULL,
    MeetingDescription   NVARCHAR(250),
    DocumentPath         NVARCHAR(250),
    UserID               INT           NOT NULL,
    Created              DATETIME      DEFAULT GETDATE(),
    Modified             DATETIME      NOT NULL,
    IsCancelled          BIT,
    CancellationDateTime DATETIME,
    CancellationReason   NVARCHAR(250),
    FOREIGN KEY (MeetingVenueID) REFERENCES MOM_MeetingVenue(MeetingVenueID),
    FOREIGN KEY (MeetingTypeID)  REFERENCES MOM_MeetingType(MeetingTypeID),
    FOREIGN KEY (DepartmentID)   REFERENCES MOM_Department(DepartmentID),
    FOREIGN KEY (UserID)         REFERENCES [User](UserID)
);
GO

-- =====================
-- TABLE : MOM_MeetingMember
-- =====================
CREATE TABLE MOM_MeetingMember (
    MeetingMemberID INT           IDENTITY(1,1) PRIMARY KEY,
    MeetingID       INT           NOT NULL,
    StaffID         INT           NOT NULL,
    IsPresent       BIT           NOT NULL,
    Remarks         NVARCHAR(250),
    UserID          INT           NOT NULL,
    Created         DATETIME      DEFAULT GETDATE() NOT NULL,
    Modified        DATETIME      NOT NULL,
    FOREIGN KEY (MeetingID) REFERENCES MOM_Meetings(MeetingID),
    FOREIGN KEY (StaffID)   REFERENCES MOM_Staff(StaffID),
    FOREIGN KEY (UserID)    REFERENCES [User](UserID)
);
GO
