-- Create the database if it doesn't exist yet inside the container
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'FinanceDB')
BEGIN
    CREATE DATABASE FinanceDB;
END
GO

USE FinanceDB;
GO

IF OBJECT_ID(N'dbo.Custodians', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Custodians (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Strategies', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Strategies (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Programs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Programs (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.MonitorStatuses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MonitorStatuses (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Accounts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Accounts (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Number NVARCHAR(20) NOT NULL,
        Name NVARCHAR(100) NULL,
        CustodianId INT NOT NULL,
        CONSTRAINT UQ_Accounts_Custodian_Number UNIQUE (CustodianId, Number),
        CONSTRAINT FK_Accounts_Custodians 
            FOREIGN KEY (CustodianId) REFERENCES dbo.Custodians(Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Portfolios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Portfolios (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.PortfolioAccounts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PortfolioAccounts (
        PortfolioId INT NOT NULL,
        AccountId INT NOT NULL,
        PRIMARY KEY (PortfolioId, AccountId),
        CONSTRAINT FK_PortfolioAccounts_Portfolios
            FOREIGN KEY (PortfolioId) REFERENCES dbo.Portfolios(Id),
        CONSTRAINT FK_PortfolioAccounts_Accounts 
            FOREIGN KEY (AccountId) REFERENCES dbo.Accounts(Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Assignments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Assignments (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        PortfolioId INT NULL,
        AccountId INT NULL,
        ProgramId INT NULL,
        StrategyId INT NULL,
        MonitorStatusId INT NOT NULL DEFAULT 1,
        CONSTRAINT CK_Assignments_Target CHECK ((PortfolioId IS NOT NULL AND AccountId IS NULL) OR (PortfolioId IS NULL AND AccountId IS NOT NULL)),
        CONSTRAINT FK_Assignments_Portfolios
            FOREIGN KEY (PortfolioId) REFERENCES dbo.Portfolios(Id),
        CONSTRAINT FK_Assignments_Accounts 
            FOREIGN KEY (AccountId) REFERENCES dbo.Accounts(Id),
        CONSTRAINT FK_Assignments_Programs
            FOREIGN KEY (ProgramId) REFERENCES dbo.Programs(Id),
        CONSTRAINT FK_Assignments_Strategies 
            FOREIGN KEY (StrategyId) REFERENCES dbo.Strategies(Id),
        CONSTRAINT FK_Assignments_MonitorStatuses
            FOREIGN KEY (MonitorStatusId) REFERENCES dbo.MonitorStatuses(Id)
    );
END
GO

IF OBJECT_ID(N'dbo.EmbeddingItemType', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmbeddingItemType (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.ItemsWithEmbeddingVectors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ItemsWithEmbeddingVectors (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TypeId INT NOT NULL,
        IsSample BIT NOT NULL,
        Text NVARCHAR(200) NOT NULL,
        Description NVARCHAR(500) NULL,
        TargetUrl NVARCHAR(200) NULL,
        VectorBinary VARBINARY(8000) NULL,
        CONSTRAINT FK_ItemsWithEmbeddingVectors_EmbeddingItemType 
            FOREIGN KEY (TypeId) REFERENCES dbo.EmbeddingItemType(Id)
    );
END
GO

/***** INDEXES *****/
IF NOT EXISTS (
    SELECT 1 
    FROM sys.indexes 
    WHERE name = N'IX_PortfolioAccounts_AccountId' 
      AND object_id = OBJECT_ID(N'dbo.PortfolioAccounts')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_PortfolioAccounts_AccountId 
    ON dbo.PortfolioAccounts (AccountId);
END
GO

IF NOT EXISTS (
    SELECT 1 
    FROM sys.indexes 
    WHERE name = N'IX_Accounts_CustodianId' 
      AND object_id = OBJECT_ID(N'dbo.Accounts')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Accounts_CustodianId 
    ON dbo.Accounts (CustodianId) INCLUDE (Name);
END
GO

IF NOT EXISTS (
    SELECT 1 
    FROM sys.indexes 
    WHERE name = N'IX_Assignments_PortfolioId' 
      AND object_id = OBJECT_ID(N'dbo.Assignments')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Assignments_PortfolioId 
    ON dbo.Assignments (PortfolioId) 
    WHERE PortfolioId IS NOT NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 
    FROM sys.indexes 
    WHERE name = N'IX_Assignments_AccountId' 
      AND object_id = OBJECT_ID(N'dbo.Assignments')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Assignments_AccountId 
    ON dbo.Assignments (AccountId) 
    WHERE AccountId IS NOT NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 
    FROM sys.indexes 
    WHERE name = N'IX_Assignments_StrategyId' 
      AND object_id = OBJECT_ID(N'dbo.Assignments')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Assignments_StrategyId 
    ON dbo.Assignments (StrategyId) 
    WHERE StrategyId IS NOT NULL;
END
GO
