
-- Drop database if exists
USE master
IF EXISTS ( SELECT * FROM sys.databases WHERE name = 'TourManagement' )
DROP DATABASE TourManagement

-- Create database
CREATE DATABASE TourManagement
USE TourManagement

--Tables with no foreign keys

CREATE TABLE TourType
(
	Id INT IDENTITY(1, 1),					-- Ordinal number
	TourTypeId VARCHAR(50) NOT NULL UNIQUE,
	TourTypeName NVARCHAR(50) NOT NULL UNIQUE,
	PRIMARY KEY(Id)
)

CREATE TABLE TourPrice
(
	TourPriceId INT IDENTITY(1, 1),
	Price FLOAT NOT NULL,
	StartDate DATETIME NOT NULL,
	EndDate DATETIME NOT NULL,
	PRIMARY KEY(TourPriceId),
)

CREATE TABLE GITType
(
	Id INT IDENTITY(1, 1),
	GITTypeId VARCHAR(50) NOT NULL UNIQUE,
	GITTypeName NVARCHAR(50) NOT NULL UNIQUE,
	PRIMARY KEY(Id)
)

CREATE TABLE ExpenseType
(
	Id INT IDENTITY(1, 1),
	ExpenseTypeId VARCHAR(50) NOT NULL UNIQUE,
	ExpenseTypeName NVARCHAR(50) NOT NULL UNIQUE,
	PRIMARY KEY(Id)
)

CREATE TABLE Location
(
	Id INT IDENTITY(1, 1),
	LocationId VARCHAR(50) NOT NULL UNIQUE,
	LocationName NVARCHAR(50) NOT NULL UNIQUE,
	PRIMARY KEY(Id)
)

CREATE TABLE Customer 
(
	Id INT IDENTITY(1, 1),						-- Ordinal number
	CustomerId VARCHAR(50) NOT NULL UNIQUE,
	FirstName NVARCHAR(50) NOT NULL,
	LastName NVARCHAR(50) NOT NULL,
	Gender NVARCHAR(6) NOT NULL, 
	Birthday DATE NOT NULL,
	PhoneNumber CHAR(10),
	ICNumber VARCHAR(12) NOT NULL UNIQUE,		-- Identification card number
	PRIMARY KEY(Id),
)

CREATE TABLE TourGuide
(
	Id INT IDENTITY(1, 1),						-- Ordinal number
	TourGuideId VARCHAR(50) NOT NULL UNIQUE,
	FirstName NVARCHAR(50) NOT NULL,
	LastName NVARCHAR(50) NOT NULL,
	Gender VARCHAR(6) NOT NULL,
	Birthday DATE NOT NULL,
	ICNumber VARCHAR(12) NOT NULL UNIQUE,
	PhoneNumber CHAR(10) NOT NULL
	PRIMARY KEY(Id)  
)

--Tables with foreign keys
CREATE TABLE Tour
(
	Id INT IDENTITY(1, 1),					-- Ordinal number
	TourId VARCHAR(50) NOT NULL UNIQUE,
	TourName NVARCHAR(50) NOT NULL,  
	TourFeature NVARCHAR(50),
	TourDep NVARCHAR(50) NOT NULL,			-- Tour departure
	TourDes NVARCHAR(50) NOT NULL,			-- Tour destination
	TourTypeId INT NOT NULL,
	TourPriceId INT NOT NULL,
	PRIMARY KEY(Id),
	CONSTRAINT FK_Tour_TourType FOREIGN KEY(TourTypeId) REFERENCES dbo.TourType(Id),
	CONSTRAINT FK_Tour_TourPrice FOREIGN KEY(TourPriceId) REFERENCES dbo.TourPrice(TourPriceId)
)

CREATE TABLE TourDetail
(
	Id INT IDENTITY(1, 1),						-- Ordinal number
	TourId INT NOT NULL,
	LocationId INT NOT NULL,
	OrderNumber TINYINT NOT NULL,				-- The order of locations where GIT will visit is arranged in a tour
												-- GIT: Group Inclusive Tour
	PRIMARY KEY(Id),
	CONSTRAINT FK_TourDetail_Tour FOREIGN KEY(TourId) REFERENCES dbo.Tour(Id),
	CONSTRAINT FK_TourDetail_Location FOREIGN KEY(LocationId) REFERENCES dbo.Location(Id)
)

CREATE TABLE GroupInclusiveTour
(
	Id INT IDENTITY(1, 1),						-- Ordinal number
	GITId VARCHAR(50) NOT NULL UNIQUE,
	GITName NVARCHAR(50) NOT NULL,
	StartDate DATETIME NOT NULL,
	EndDate DATETIME NOT NULL,
	TourId INT NOT NULL,
	GITTypeId INT NOT NULL,
	PRIMARY KEY(Id),
	CONSTRAINT FK_GIT_Tour FOREIGN KEY(TourId) REFERENCES dbo.Tour(Id),
	CONSTRAINT FK_GIT_GITType FOREIGN KEY(GITTypeId) REFERENCES dbo.GITType(Id)
)

CREATE TABLE GITDetail
(
	Id INT IDENTITY(1, 1),
	CustomerId INT NOT NULL,
	GITId INT NOT NULL,
	Note NVARCHAR(50),
	PRIMARY KEY(Id),
	CONSTRAINT FK_GITDetail_Customer FOREIGN KEY(CustomerId) REFERENCES dbo.Customer(Id),
	CONSTRAINT FK_GITDetail_GITId FOREIGN KEY(GITId) REFERENCES dbo.GroupInclusiveTour(Id)
)

CREATE TABLE Expense
(
	ExpenseId INT IDENTITY(1, 1),				-- Ordinal number
	Value FLOAT NOT NULL,
	ExpenseTypeId INT NOT NULL,
	GITId INT NOT NULL,
	PRIMARY KEY(ExpenseId),
	CONSTRAINT FK_Expense_ExpenseType FOREIGN KEY(ExpenseTypeId) REFERENCES dbo.ExpenseType(Id),
	CONSTRAINT FK_Expense_GIT FOREIGN KEY(GITId) REFERENCES dbo.GroupInclusiveTour(Id)
)

CREATE TABLE TourGuideWithGIT
(
	Id INT IDENTITY(1, 1),						-- Ordinal number
	TourGuideId INT NOT NULL,
	GITId INT NOT NULL,
	Duty NVARCHAR(50) NOT NULL, 
	PRIMARY KEY(Id),
	CONSTRAINT FK_TourGuideWithGIT_TourGuide FOREIGN KEY(TourGuideId) REFERENCES dbo.TourGuide(Id),
	CONSTRAINT FK_TourGuideWithGIT_GIT FOREIGN KEY(GITId) REFERENCES dbo.GroupInclusiveTour(Id)
)

alter table TourGuideWithGIT
alter column TourGuideId INT NOT NULL;
drop table TourGuideWithGIT
/*=====INSERT=====*/

--TourType
INSERT INTO dbo.TourType( TourTypeId, TourTypeName )
VALUES  ( 'TOTY01', N'Du lịch di động' ),
		( 'TOTY02', N'Du lịch kết hợp nghề nghiệp'),
		( 'TOTY03', N'Du lịch xã hội và gia đình')
SELECT * FROM dbo.TourType

--GITType
INSERT INTO dbo.GITType( GITTypeId, GITTypeName )
VALUES  ( 'GITY01', N'Đơn vị'),
		( 'GITY02', N'Ghép nối')
SELECT * FROM dbo.GITType

--TourPrice
INSERT INTO dbo.TourPrice( Price, StartDate, EndDate )
VALUES  ( 1500000.0, CONVERT(DATETIME, '02/10/2020 7:30:00'), CONVERT(DATETIME, '05/10/2020 9:00:00') )
SELECT * FROM dbo.TourPrice

--Location
INSERT INTO dbo.Location( LocationId, LocationName )
VALUES  ( 'LOCA01', N'Địa điểm 01' ),
		( 'LOCA02', N'Địa điểm 02' ),
		( 'LOCA03', N'Địa điểm 03' ),
		( 'LOCA04', N'Địa điểm 04' ),
		( 'LOCA05', N'Địa điểm 05' ),
		( 'LOCA06', N'Địa điểm 06' ),
		( 'LOCA07', N'Địa điểm 07' ),
		( 'LOCA08', N'Địa điểm 08' ),
		( 'LOCA09', N'Địa điểm 09' ),
		( 'LOCA10', N'Địa điểm 10' )
SELECT * FROM dbo.Location
