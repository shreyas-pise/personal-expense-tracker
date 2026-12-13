IF DB_ID(N'userreg') IS NULL
BEGIN
    CREATE DATABASE [userreg];
END
GO

USE [userreg];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        ID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
        Email NVARCHAR(254) NOT NULL,
        Gender NVARCHAR(20) NOT NULL,
        DOB DATE NOT NULL,
        Role NVARCHAR(10) NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'User', N'Admin')),
        Mobile NVARCHAR(20) NOT NULL,
        PasswordHash NVARCHAR(256) NULL,
        Password NVARCHAR(MAX) NULL,
        IsApproved BIT NOT NULL CONSTRAINT DF_Users_IsApproved DEFAULT (0)
    );
END
GO

IF OBJECT_ID(N'dbo.UserIncome', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserIncome
    (
        IncomeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserIncome PRIMARY KEY,
        IncomeName NVARCHAR(100) NOT NULL,
        IncomeDate DATE NOT NULL,
        Amount DECIMAL(18,2) NOT NULL CONSTRAINT CK_UserIncome_Amount CHECK (Amount > 0),
        UserID INT NOT NULL,
        CONSTRAINT FK_UserIncome_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(ID)
    );
END
GO

IF OBJECT_ID(N'dbo.UserExpense', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserExpense
    (
        ExpenseID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserExpense PRIMARY KEY,
        ExpenseName NVARCHAR(100) NOT NULL,
        ExpenseDate DATE NOT NULL,
        Amount DECIMAL(18,2) NOT NULL CONSTRAINT CK_UserExpense_Amount CHECK (Amount > 0),
        UserID INT NOT NULL,
        CONSTRAINT FK_UserExpense_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(ID)
    );
END
GO

IF OBJECT_ID(N'dbo.SavingsGoals', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SavingsGoals
    (
        GoalID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SavingsGoals PRIMARY KEY,
        UserID INT NOT NULL,
        GoalName NVARCHAR(100) NOT NULL,
        TargetAmount DECIMAL(18,2) NOT NULL CONSTRAINT CK_SavingsGoals_TargetAmount CHECK (TargetAmount > 0),
        TargetDate DATE NOT NULL,
        SavedAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_SavingsGoals_SavedAmount DEFAULT (0),
        CONSTRAINT CK_SavingsGoals_SavedAmount CHECK (SavedAmount >= 0),
        CONSTRAINT UQ_SavingsGoals_User_GoalName UNIQUE (UserID, GoalName),
        CONSTRAINT FK_SavingsGoals_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(ID)
    );
END
GO

IF OBJECT_ID(N'dbo.ToBuylist', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ToBuylist
    (
        ItemID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ToBuylist PRIMARY KEY,
        ItemName NVARCHAR(200) NOT NULL,
        AddedDate DATETIME2 NOT NULL,
        IsBought BIT NOT NULL CONSTRAINT DF_ToBuylist_IsBought DEFAULT (0),
        UserID INT NOT NULL,
        CONSTRAINT FK_ToBuylist_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(ID)
    );
END
GO
