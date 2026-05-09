-- ============================================================
-- FILE    : 02_MOM_DB_SampleData.sql
-- PROJECT : MOM (Minutes of Meeting) Database
-- DESC    : Inserts sample data for UserID=1 and UserID=2.
--           Run this file AFTER 01_MOM_DB_Tables.sql.
-- ============================================================

--USE MOM_DB
--GO

-- =====================
-- [User]
-- =====================
INSERT INTO [User] (UserName, UserPassword) VALUES
('admin', 'admin123'),   -- UserID = 1
('smit',  'smit123');    -- UserID = 2
GO

-- =====================
-- MOM_Department
-- 10 rows for UserID=1, 2 rows for UserID=2
-- =====================
INSERT INTO MOM_Department (DepartmentName, UserID, Modified) VALUES
('Computer Engineering',    1, GETDATE()),
('Information Technology',  1, GETDATE()),
('Mechanical Engineering',  1, GETDATE()),
('Civil Engineering',       1, GETDATE()),
('Electrical Engineering',  1, GETDATE()),
('Electronics Engineering', 1, GETDATE()),
('MBA',                     1, GETDATE()),
('BCA',                     1, GETDATE()),
('MCA',                     1, GETDATE()),
('Science Department',      1, GETDATE()),
('Physics Department',      2, GETDATE()),   -- DepartmentID = 11
('Chemistry Department',    2, GETDATE());   -- DepartmentID = 12
GO

-- =====================
-- MOM_MeetingType
-- 10 rows for UserID=1, 2 rows for UserID=2
-- =====================
INSERT INTO MOM_MeetingType (MeetingTypeName, Remarks, UserID, Modified) VALUES
('Staff Meeting',      'Monthly staff discussion', 1, GETDATE()),
('Project Review',     'Project status review',    1, GETDATE()),
('Training Session',   'Skill development',        1, GETDATE()),
('Placement Meeting',  'Placement planning',       1, GETDATE()),
('Academic Review',    'Academic performance',     1, GETDATE()),
('Management Meeting', 'Management discussion',    1, GETDATE()),
('Event Planning',     'Event coordination',       1, GETDATE()),
('Budget Meeting',     'Finance discussion',       1, GETDATE()),
('Parent Meeting',     'Parent interaction',       1, GETDATE()),
('Research Meeting',   'Research progress',        1, GETDATE()),
('Lab Review',         'Lab work review',          2, GETDATE()),   -- MeetingTypeID = 11
('Exam Planning',      'Exam schedule planning',   2, GETDATE());   -- MeetingTypeID = 12
GO

-- =====================
-- MOM_MeetingVenue
-- 10 rows for UserID=1, 2 rows for UserID=2
-- =====================
INSERT INTO MOM_MeetingVenue (MeetingVenueName, UserID, Modified) VALUES
('Conference Hall A', 1, GETDATE()),
('Conference Hall B', 1, GETDATE()),
('Seminar Hall 1',    1, GETDATE()),
('Seminar Hall 2',    1, GETDATE()),
('Meeting Room 101',  1, GETDATE()),
('Meeting Room 102',  1, GETDATE()),
('Auditorium',        1, GETDATE()),
('Lab 1',             1, GETDATE()),
('Lab 2',             1, GETDATE()),
('Board Room',        1, GETDATE()),
('Physics Lab',       2, GETDATE()),   -- MeetingVenueID = 11
('Chemistry Lab',     2, GETDATE());   -- MeetingVenueID = 12
GO

-- =====================
-- MOM_Staff
-- 10 rows for UserID=1, 2 rows for UserID=2
-- =====================
INSERT INTO MOM_Staff (DepartmentID, StaffName, MobileNo, EmailAddress, Remarks, UserID, Modified) VALUES
(1,  'Smit Tank',    '8320233102', 'smit@college.edu',   'HOD',                1, GETDATE()),
(2,  'Rahul Patel',  '9876543210', 'rahul@college.edu',  'Assistant Professor',1, GETDATE()),
(3,  'Neha Shah',    '9123456789', 'neha@college.edu',   'Lecturer',           1, GETDATE()),
(4,  'Amit Mehta',   '9988776655', 'amit@college.edu',   'Senior Faculty',     1, GETDATE()),
(5,  'Pooja Joshi',  '8899776655', 'pooja@college.edu',  'Faculty',            1, GETDATE()),
(6,  'Kunal Desai',  '9012345678', 'kunal@college.edu',  'Lab Assistant',      1, GETDATE()),
(7,  'Rina Kapadia', '9112233445', 'rina@college.edu',   'Coordinator',        1, GETDATE()),
(8,  'Vikas Sharma', '9345678123', 'vikas@college.edu',  'Instructor',         1, GETDATE()),
(9,  'Anita Verma',  '9567890123', 'anita@college.edu',  'Professor',          1, GETDATE()),
(10, 'Jayesh Rana',  '9786543210', 'jayesh@college.edu', 'Research Guide',     1, GETDATE()),
(11, 'Priya Nair',    '9871234560', 'priya@college.edu', 'Lecturer',           2, GETDATE()),   -- StaffID = 11
(12, 'Rohan Trivedi', '9876540123', 'rohan@college.edu', 'Professor',          2, GETDATE());   -- StaffID = 12
GO

-- =====================
-- MOM_Meetings
-- 10 rows for UserID=1, 2 rows for UserID=2
-- =====================
INSERT INTO MOM_Meetings
(MeetingDate, MeetingVenueID, MeetingTypeID, DepartmentID, MeetingDescription, DocumentPath, UserID, Modified, IsCancelled)
VALUES
(GETDATE(), 1,  1,  1,  'Monthly staff discussion',    NULL, 1, GETDATE(), 0),
(GETDATE(), 2,  2,  2,  'Project review meeting',      NULL, 1, GETDATE(), 0),
(GETDATE(), 3,  3,  3,  'Training on new tools',       NULL, 1, GETDATE(), 0),
(GETDATE(), 4,  4,  4,  'Placement planning',          NULL, 1, GETDATE(), 0),
(GETDATE(), 5,  5,  5,  'Academic performance review', NULL, 1, GETDATE(), 0),
(GETDATE(), 6,  6,  6,  'Management discussion',       NULL, 1, GETDATE(), 0),
(GETDATE(), 7,  7,  7,  'Event planning meeting',      NULL, 1, GETDATE(), 0),
(GETDATE(), 8,  8,  8,  'Budget allocation',           NULL, 1, GETDATE(), 0),
(GETDATE(), 9,  9,  9,  'Parent interaction',          NULL, 1, GETDATE(), 0),
(GETDATE(), 10, 10, 10, 'Research review',             NULL, 1, GETDATE(), 0),
(GETDATE(), 11, 11, 11, 'Physics lab review session',   NULL, 2, GETDATE(), 0),   -- MeetingID = 11
(GETDATE(), 12, 12, 12, 'Chemistry exam planning meet', NULL, 2, GETDATE(), 0);   -- MeetingID = 12
GO

-- =====================
-- MOM_MeetingMember
-- 10 rows for UserID=1, 2 rows for UserID=2
-- =====================
INSERT INTO MOM_MeetingMember (MeetingID, StaffID, IsPresent, Remarks, UserID, Modified) VALUES
(1,  1,  1, 'Attended', 1, GETDATE()),
(2,  2,  1, 'Attended', 1, GETDATE()),
(3,  3,  0, 'On leave', 1, GETDATE()),
(4,  4,  1, 'Attended', 1, GETDATE()),
(5,  5,  1, 'Attended', 1, GETDATE()),
(6,  6,  1, 'Attended', 1, GETDATE()),
(7,  7,  0, 'Busy',     1, GETDATE()),
(8,  8,  1, 'Attended', 1, GETDATE()),
(9,  9,  1, 'Attended', 1, GETDATE()),
(10, 10, 1, 'Attended', 1, GETDATE()),
(11, 11, 1, 'Attended', 2, GETDATE()),   -- MeetingMemberID = 11
(12, 12, 1, 'Attended', 2, GETDATE());   -- MeetingMemberID = 12
GO
