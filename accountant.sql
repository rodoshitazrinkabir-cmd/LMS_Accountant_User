IF DB_ID('LibraryDB') IS NULL CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO
IF OBJECT_ID('Users') IS NULL CREATE TABLE Users(ID INT IDENTITY PRIMARY KEY, Name NVARCHAR(100), Email NVARCHAR(100) UNIQUE, Password NVARCHAR(50), DOB DATE, Gender NVARCHAR(10), Degree NVARCHAR(50), Shift NVARCHAR(20), Address NVARCHAR(200), Role NVARCHAR(20));
IF OBJECT_ID('Books') IS NULL CREATE TABLE Books(ID INT IDENTITY PRIMARY KEY, Title NVARCHAR(150), Author NVARCHAR(100), Category NVARCHAR(50), Quantity INT, Price DECIMAL(10,2));
IF OBJECT_ID('Members') IS NULL CREATE TABLE Members(ID INT IDENTITY PRIMARY KEY, Name NVARCHAR(100), Phone NVARCHAR(20), Email NVARCHAR(100), Address NVARCHAR(200));
IF OBJECT_ID('Issues') IS NULL CREATE TABLE Issues(ID INT IDENTITY PRIMARY KEY, BookID INT REFERENCES Books(ID), MemberID INT REFERENCES Members(ID), IssueDate DATE, DueDate DATE, ReturnDate DATE NULL, Fine INT DEFAULT 0);
IF OBJECT_ID('Payments') IS NULL CREATE TABLE Payments(ID INT IDENTITY PRIMARY KEY, MemberID INT, Type NVARCHAR(30), Amount DECIMAL(10,2), PayDate DATE, IssueID INT NULL);
IF OBJECT_ID('Notices') IS NULL CREATE TABLE Notices(ID INT IDENTITY PRIMARY KEY, Title NVARCHAR(100), Details NVARCHAR(300), NoticeDate DATE);
GO
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email='admin@gmail.com')
INSERT INTO Users(Name,Email,Password,Shift,Address,Role) VALUES('Admin','admin@gmail.com','1234','Morning','Dhaka','Accountant');
IF NOT EXISTS (SELECT 1 FROM Issues WHERE Fine>0)
BEGIN
  DECLARE @b INT, @m INT;
  INSERT INTO Books(Title,Author,Category,Quantity,Price) VALUES('C# Programming','John','CSE',5,500);
  SET @b = SCOPE_IDENTITY();
  INSERT INTO Members(Name,Phone,Email,Address) VALUES('Rahim','01711111111','rahim@gmail.com','Dhaka');
  SET @m = SCOPE_IDENTITY();
  INSERT INTO Issues(BookID,MemberID,IssueDate,DueDate,ReturnDate,Fine) VALUES(@b,@m,'2026-12-01','2026-12-08','2026-12-18',100),(@b,@m,'2026-12-05','2026-12-12','2026-12-20',80);
END
IF NOT EXISTS (SELECT 1 FROM Notices)
INSERT INTO Notices(Title,Details,NoticeDate) VALUES('Fine Payment','Please pay all fines on time.','2026-12-28');
