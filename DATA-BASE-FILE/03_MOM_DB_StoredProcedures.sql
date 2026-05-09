-- ==============================================
-- ============================================================

--USE MOM_DB
--GO


-- ============================================================
-- SP : User Login
-- ============================================================

-- Validates login credentials and returns UserID, UserName
CREATE PROCEDURE PR_User_Login
    @UserName     NVARCHAR(100),
    @UserPassword NVARCHAR(100)
AS
BEGIN
    SELECT UserID, UserName
    FROM   [User]
    WHERE  UserName     = @UserName
      AND  UserPassword = @UserPassword
END
GO


-- ============================================================
-- SP : MOM_Department
-- ============================================================

-- Inserts a new department for the logged-in user
CREATE PROCEDURE PR_MOM_Department_Insert
    @DepartmentName NVARCHAR(100),
    @UserID         INT
AS
BEGIN
    INSERT INTO MOM_Department (DepartmentName, UserID, Created, Modified)
    VALUES (@DepartmentName, @UserID, GETDATE(), GETDATE())
END
GO

-- Updates department name for the logged-in user's record
CREATE PROCEDURE PR_MOM_Department_Update
    @DepartmentID   INT,
    @DepartmentName NVARCHAR(100),
    @UserID         INT
AS
BEGIN
    UPDATE MOM_Department
    SET    DepartmentName = @DepartmentName,
           Modified       = GETDATE()
    WHERE  DepartmentID   = @DepartmentID
      AND  UserID         = @UserID
END
GO

-- Deletes a department record of the logged-in user
CREATE PROCEDURE PR_MOM_Department_Delete
    @DepartmentID INT,
    @UserID       INT
AS
BEGIN
    DELETE FROM MOM_Department
    WHERE  DepartmentID = @DepartmentID
      AND  UserID       = @UserID
END
GO

-- Returns all departments of the logged-in user
CREATE PROCEDURE PR_MOM_Department_SelectAll
    @UserID INT
AS
BEGIN
    SELECT DepartmentID, DepartmentName, Created, Modified
    FROM   MOM_Department
    WHERE  UserID = @UserID
    ORDER BY DepartmentName
END
GO

-- Returns a single department by primary key for the logged-in user
CREATE PROCEDURE PR_MOM_Department_SelectByPK
    @DepartmentID INT,
    @UserID       INT
AS
BEGIN
    SELECT DepartmentID, DepartmentName
    FROM   MOM_Department
    WHERE  DepartmentID = @DepartmentID
      AND  UserID       = @UserID
END
GO


-- ============================================================
-- SP : MOM_MeetingType
-- ============================================================

-- Inserts a new meeting type for the logged-in user
CREATE PROCEDURE PR_MOM_MeetingType_Insert
    @MeetingTypeName NVARCHAR(100),
    @Remarks         NVARCHAR(100),
    @UserID          INT
AS
BEGIN
    INSERT INTO MOM_MeetingType (MeetingTypeName, Remarks, UserID, Created, Modified)
    VALUES (@MeetingTypeName, @Remarks, @UserID, GETDATE(), GETDATE())
END
GO

-- Updates meeting type for the logged-in user's record
CREATE PROCEDURE PR_MOM_MeetingType_Update
    @MeetingTypeID   INT,
    @MeetingTypeName NVARCHAR(100),
    @Remarks         NVARCHAR(100),
    @UserID          INT
AS
BEGIN
    UPDATE MOM_MeetingType
    SET    MeetingTypeName = @MeetingTypeName,
           Remarks         = @Remarks,
           Modified        = GETDATE()
    WHERE  MeetingTypeID   = @MeetingTypeID
      AND  UserID          = @UserID
END
GO

-- Deletes a meeting type record of the logged-in user
CREATE PROCEDURE PR_MOM_MeetingType_Delete
    @MeetingTypeID INT,
    @UserID        INT
AS
BEGIN
    DELETE FROM MOM_MeetingType
    WHERE  MeetingTypeID = @MeetingTypeID
      AND  UserID        = @UserID
END
GO

-- Returns all meeting types of the logged-in user
CREATE PROCEDURE PR_MOM_MeetingType_SelectAll
    @UserID INT
AS
BEGIN
    SELECT MeetingTypeID, MeetingTypeName, Remarks, Created, Modified
    FROM   MOM_MeetingType
    WHERE  UserID = @UserID
    ORDER BY MeetingTypeName
END
GO

-- Returns a single meeting type by primary key for the logged-in user
CREATE PROCEDURE PR_MOM_MeetingType_SelectByPK
    @MeetingTypeID INT,
    @UserID        INT
AS
BEGIN
    SELECT MeetingTypeID, MeetingTypeName, Remarks
    FROM   MOM_MeetingType
    WHERE  MeetingTypeID = @MeetingTypeID
      AND  UserID        = @UserID
END
GO


-- ============================================================
-- SP : MOM_MeetingVenue
-- ============================================================

-- Inserts a new meeting venue for the logged-in user
CREATE PROCEDURE PR_MOM_MeetingVenue_Insert
    @MeetingVenueName NVARCHAR(100),
    @UserID           INT
AS
BEGIN
    INSERT INTO MOM_MeetingVenue (MeetingVenueName, UserID, Created, Modified)
    VALUES (@MeetingVenueName, @UserID, GETDATE(), GETDATE())
END
GO

-- Updates meeting venue for the logged-in user's record
CREATE PROCEDURE PR_MOM_MeetingVenue_Update
    @MeetingVenueID   INT,
    @MeetingVenueName NVARCHAR(100),
    @UserID           INT
AS
BEGIN
    UPDATE MOM_MeetingVenue
    SET    MeetingVenueName = @MeetingVenueName,
           Modified         = GETDATE()
    WHERE  MeetingVenueID   = @MeetingVenueID
      AND  UserID           = @UserID
END
GO

-- Deletes a meeting venue record of the logged-in user
CREATE PROCEDURE PR_MOM_MeetingVenue_Delete
    @MeetingVenueID INT,
    @UserID         INT
AS
BEGIN
    DELETE FROM MOM_MeetingVenue
    WHERE  MeetingVenueID = @MeetingVenueID
      AND  UserID         = @UserID
END
GO

-- Returns all meeting venues of the logged-in user
CREATE PROCEDURE PR_MOM_MeetingVenue_SelectAll
    @UserID INT
AS
BEGIN
    SELECT MeetingVenueID, MeetingVenueName, Created, Modified
    FROM   MOM_MeetingVenue
    WHERE  UserID = @UserID
    ORDER BY MeetingVenueName
END
GO

-- Returns a single meeting venue by primary key for the logged-in user
CREATE PROCEDURE PR_MOM_MeetingVenue_SelectByPK
    @MeetingVenueID INT,
    @UserID         INT
AS
BEGIN
    SELECT MeetingVenueID, MeetingVenueName
    FROM   MOM_MeetingVenue
    WHERE  MeetingVenueID = @MeetingVenueID
      AND  UserID         = @UserID
END
GO


-- ============================================================
-- SP : MOM_Staff
-- ============================================================

-- Inserts a new staff member for the logged-in user
CREATE PROCEDURE PR_MOM_Staff_Insert
    @DepartmentID INT,
    @StaffName    NVARCHAR(50),
    @MobileNo     NVARCHAR(20),
    @EmailAddress NVARCHAR(50),
    @Remarks      NVARCHAR(250),
    @UserID       INT
AS
BEGIN
    INSERT INTO MOM_Staff
        (DepartmentID, StaffName, MobileNo, EmailAddress, Remarks, UserID, Created, Modified)
    VALUES
        (@DepartmentID, @StaffName, @MobileNo, @EmailAddress, @Remarks, @UserID, GETDATE(), GETDATE())
END
GO

-- Updates staff details for the logged-in user's record
CREATE PROCEDURE PR_MOM_Staff_Update
    @StaffID      INT,
    @DepartmentID INT,
    @StaffName    NVARCHAR(50),
    @MobileNo     NVARCHAR(20),
    @EmailAddress NVARCHAR(50),
    @Remarks      NVARCHAR(250),
    @UserID       INT
AS
BEGIN
    UPDATE MOM_Staff
    SET    DepartmentID = @DepartmentID,
           StaffName    = @StaffName,
           MobileNo     = @MobileNo,
           EmailAddress = @EmailAddress,
           Remarks      = @Remarks,
           Modified     = GETDATE()
    WHERE  StaffID      = @StaffID
      AND  UserID       = @UserID
END
GO

-- Deletes a staff record of the logged-in user
CREATE PROCEDURE PR_MOM_Staff_Delete
    @StaffID INT,
    @UserID  INT
AS
BEGIN
    DELETE FROM MOM_Staff
    WHERE  StaffID = @StaffID
      AND  UserID  = @UserID
END
GO

-- Returns all staff of the logged-in user with department name
CREATE PROCEDURE PR_MOM_Staff_SelectAll
    @UserID INT
AS
BEGIN
    SELECT S.StaffID, S.StaffName, S.MobileNo,
           S.EmailAddress, D.DepartmentName, S.Created
    FROM   MOM_Staff S
    INNER JOIN MOM_Department D ON S.DepartmentID = D.DepartmentID
    WHERE  S.UserID = @UserID
    ORDER BY D.DepartmentName, S.StaffName
END
GO

-- Returns a single staff record by primary key for the logged-in user
CREATE PROCEDURE PR_MOM_Staff_SelectByPK
    @StaffID INT,
    @UserID  INT
AS
BEGIN
    SELECT StaffID, DepartmentID, StaffName,
           MobileNo, EmailAddress, Remarks
    FROM   MOM_Staff
    WHERE  StaffID = @StaffID
      AND  UserID  = @UserID
END
GO


-- ============================================================
-- SP : MOM_Meetings
-- ============================================================

-- Inserts a new meeting for the logged-in user
CREATE PROCEDURE PR_MOM_Meetings_Insert
    @MeetingDate        DATETIME,
    @MeetingVenueID     INT,
    @MeetingTypeID      INT,
    @DepartmentID       INT,
    @MeetingDescription NVARCHAR(250),
    @DocumentPath       NVARCHAR(250),
    @UserID             INT
AS
BEGIN
    INSERT INTO MOM_Meetings
        (MeetingDate, MeetingVenueID, MeetingTypeID, DepartmentID,
         MeetingDescription, DocumentPath, UserID, Created, Modified)
    VALUES
        (@MeetingDate, @MeetingVenueID, @MeetingTypeID, @DepartmentID,
         @MeetingDescription, @DocumentPath, @UserID, GETDATE(), GETDATE())
END
GO

-- Updates meeting details for the logged-in user's record
CREATE PROCEDURE PR_MOM_Meetings_Update
    @MeetingID          INT,
    @MeetingDate        DATETIME,
    @MeetingVenueID     INT,
    @MeetingTypeID      INT,
    @DepartmentID       INT,
    @MeetingDescription NVARCHAR(250),
    @DocumentPath       NVARCHAR(250),
    @UserID             INT
AS
BEGIN
    UPDATE MOM_Meetings
    SET    MeetingDate        = @MeetingDate,
           MeetingVenueID     = @MeetingVenueID,
           MeetingTypeID      = @MeetingTypeID,
           DepartmentID       = @DepartmentID,
           MeetingDescription = @MeetingDescription,
           DocumentPath       = @DocumentPath,
           Modified           = GETDATE()
    WHERE  MeetingID          = @MeetingID
      AND  UserID             = @UserID
END
GO

-- Deletes a meeting record of the logged-in user
CREATE PROCEDURE PR_MOM_Meetings_Delete
    @MeetingID INT,
    @UserID    INT
AS
BEGIN
    DELETE FROM MOM_Meetings
    WHERE  MeetingID = @MeetingID
      AND  UserID    = @UserID
END
GO

-- Returns all meetings of the logged-in user with joined names
CREATE PROCEDURE PR_MOM_Meetings_SelectAll
    @UserID INT
AS
BEGIN
    SELECT M.MeetingID,  M.MeetingDate,
           MT.MeetingTypeName,
           MV.MeetingVenueName,
           D.DepartmentName,
           M.Created
    FROM   MOM_Meetings M
    INNER JOIN MOM_MeetingType  MT ON M.MeetingTypeID  = MT.MeetingTypeID
    INNER JOIN MOM_MeetingVenue MV ON M.MeetingVenueID = MV.MeetingVenueID
    INNER JOIN MOM_Department   D  ON M.DepartmentID   = D.DepartmentID
    WHERE  M.UserID = @UserID
    ORDER BY M.MeetingDate DESC
END
GO

-- Returns a single meeting by primary key for the logged-in user
CREATE PROCEDURE PR_MOM_Meetings_SelectByPK
    @MeetingID INT,
    @UserID    INT
AS
BEGIN
    SELECT MeetingID, MeetingDate, MeetingVenueID,
           MeetingTypeID, DepartmentID,
           MeetingDescription, DocumentPath
    FROM   MOM_Meetings
    WHERE  MeetingID = @MeetingID
      AND  UserID    = @UserID
END
GO


-- ============================================================
-- SP : MOM_MeetingMember
-- ============================================================

-- Inserts a new meeting member attendance for the logged-in user
CREATE PROCEDURE PR_MOM_MeetingMember_Insert
    @MeetingID INT,
    @StaffID   INT,
    @IsPresent BIT,
    @Remarks   NVARCHAR(250),
    @UserID    INT
AS
BEGIN
    INSERT INTO MOM_MeetingMember
        (MeetingID, StaffID, IsPresent, Remarks, UserID, Created, Modified)
    VALUES
        (@MeetingID, @StaffID, @IsPresent, @Remarks, @UserID, GETDATE(), GETDATE())
END
GO

-- Updates meeting member attendance for the logged-in user's record
CREATE PROCEDURE PR_MOM_MeetingMember_Update
    @MeetingMemberID INT,
    @MeetingID       INT,
    @StaffID         INT,
    @IsPresent       BIT,
    @Remarks         NVARCHAR(250),
    @UserID          INT
AS
BEGIN
    UPDATE MOM_MeetingMember
    SET    MeetingID = @MeetingID,
           StaffID   = @StaffID,
           IsPresent = @IsPresent,
           Remarks   = @Remarks,
           Modified  = GETDATE()
    WHERE  MeetingMemberID = @MeetingMemberID
      AND  UserID          = @UserID
END
GO

-- Deletes a meeting member record of the logged-in user
CREATE PROCEDURE PR_MOM_MeetingMember_Delete
    @MeetingMemberID INT,
    @UserID          INT
AS
BEGIN
    DELETE FROM MOM_MeetingMember
    WHERE  MeetingMemberID = @MeetingMemberID
      AND  UserID          = @UserID
END
GO

-- Returns all meeting members of the logged-in user with meeting date and staff name
CREATE PROCEDURE PR_MOM_MeetingMember_SelectAll
    @UserID INT
AS
BEGIN
    SELECT MM.MeetingMemberID,
           M.MeetingDate,
           S.StaffName,
           MM.IsPresent,
           MM.Remarks
    FROM   MOM_MeetingMember MM
    INNER JOIN MOM_Meetings M ON MM.MeetingID = M.MeetingID
    INNER JOIN MOM_Staff    S ON MM.StaffID   = S.StaffID
    WHERE  MM.UserID = @UserID
    ORDER BY M.MeetingDate DESC, S.StaffName
END
GO

-- Returns a single meeting member record by primary key for the logged-in user
CREATE PROCEDURE PR_MOM_MeetingMember_SelectByPK
    @MeetingMemberID INT,
    @UserID          INT
AS
BEGIN
    SELECT MeetingMemberID, MeetingID,
           StaffID, IsPresent, Remarks
    FROM   MOM_MeetingMember
    WHERE  MeetingMemberID = @MeetingMemberID
      AND  UserID          = @UserID
END
GO
