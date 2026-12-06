USE FinanceDB;
GO

-- Single batch after USE FinanceDB so RETURN exits the entire seed script cleanly
IF EXISTS (SELECT 1 FROM dbo.Custodians)
BEGIN
    PRINT 'Database already seeded. Skipping.';
    RETURN;
END

INSERT INTO dbo.Custodians(Name)
VALUES 
('Charles Schwab'),
('Fidelity'),
('Vanguard');

INSERT INTO dbo.Strategies(Name)
VALUES 
('Aggressive Growth'),
('Balanced Income'),
('Capital Preservation');

INSERT INTO dbo.Programs(Name)
VALUES 
('Wealth Builder'),
('Retirement Plus'),
('Tax Advantage');

INSERT INTO dbo.MonitorStatuses(Name)
VALUES 
('Not Started'),
('In Progress'),
('Completed'),
('Errored');

INSERT INTO dbo.Accounts (Number, Name, CustodianId)
VALUES 
-- Charles Schwab Accounts (CustodianId = 1)
('189235689', 'Brown Joint Brokerage', 1),      -- 1 (portfolio 1)
('261328956', 'Brown Roth IRA', 1),             -- 2 (portfolio 1)
('378591230', 'Miller Family Trust', 1),        -- 3
('441328956', 'Davis College 529', 1),          -- 4
('578597902', 'Tucker Executive Deferred', 1),  -- 5 (portfolio 3)

-- Fidelity Accounts (CustodianId = 2)
('489235126', 'Brown Rollover IRA', 2),         -- 6 (portfolio 1)
('561328024', 'Smith Living Trust', 2),         -- 7 (portfolio 2)
('678595289', 'Smith Traditional IRA', 2),      -- 8 (portfolio 2)
('761324163', 'Wilson Health Savings', 2),      -- 9
('878595902', 'Anderson Corporate 401k', 2),    -- 10

-- Vanguard Accounts (CustodianId = 3)
('789237801', 'Smith Cash Management', 3),      -- 11 (portfolio 2)
('861327852', 'Tucker Revocable Trust', 3),     -- 12 (portfolio 3)
('978597014', 'Tucker Roth IRA', 3),            -- 13 (portfolio 3)
('189234905', 'Garcia Municipal Bond', 3),      -- 14
('261327361', 'Martinez Dividend Growth', 3);   -- 15

INSERT INTO dbo.Portfolios(Name)
VALUES 
('Brown Family Portfolio'),
('Smith Family Portfolio'),
('Tucker Family Portfolio');

INSERT INTO dbo.PortfolioAccounts (PortfolioId, AccountId)
VALUES 
(1, 1),
(1, 2),
(1, 6),

(2, 7),
(2, 8),
(2, 11),

(3, 12),
(3, 13),
(3, 5);

INSERT INTO dbo.Assignments (PortfolioId, AccountId, ProgramId, StrategyId, MonitorStatusId)
VALUES
(1,    NULL, 1, 2, 4),
(2,    NULL, 2, 3, 3),
(3,    NULL, 3, 1, 2),
(NULL, 3,    1, 2, 1),
(NULL, 4,    2, 3, 2),
(NULL, 9,    3, 1, 3),
(NULL, 10,   1, 2, 4),
(NULL, 14,   2, 3, 3),
(NULL, 15,   3, 1, 2);

INSERT INTO dbo.EmbeddingItemType (Name)
VALUES 
('Navigation Link'),--1
('Assignments Filter')--2

INSERT INTO dbo.ItemsWithEmbeddingVectors (TypeId, IsSample, Text, Description, TargetUrl)
VALUES 
(1, 0, 'Fix Assignments Monitor Errors', 'Step-by-step resolution screen for assignments stuck in Errored status for the monitor process.', '/assignments/errors'),
(1, 0, 'Create New 401K Allocation Plan', 'Workspace to initialize fresh employee retirement benefits portfolios.', '/plans/create'),
(1, 0, 'Account Custodian Settings', 'Configuration dashboard to manage Schwab, Fidelity, and Vanguard API access links.', '/settings/custodians'),
(1, 1, 'Fix errored assignments', NULL, NULL),
(1, 1, 'Where do I configure account custodian settings?', NULL, NULL),
(1, 1, 'Guide to editing 401K plans', NULL, NULL),
(2, 1, 'Filter by Schwab and status complete', NULL, NULL),
(2, 1, 'Custodian Fidelity and program Wealth Builder and strategy Balanced Income', NULL, NULL),
(2, 1, 'List all errored assignments', NULL, NULL),
(2, 1, 'Show assignments with Retirement Plus program and Smith family portfolio', NULL, NULL),
(2, 1, 'Find Vanguard assignments under Tax Advantage program', NULL, NULL),
(2, 1, 'Account name Anderson Corporate 401K', NULL, NULL);
GO