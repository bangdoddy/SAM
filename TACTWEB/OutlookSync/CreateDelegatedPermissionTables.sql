-- Create tables for delegated permissions support

-- Table to store authentication states for OAuth flow validation
CREATE TABLE OutlookAuthStates (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    State NVARCHAR(255) NOT NULL UNIQUE,
    UserEmail NVARCHAR(255) NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ExpiryDate DATETIME2 NOT NULL
);

-- Index for faster lookups
CREATE INDEX IX_OutlookAuthStates_State_ExpiryDate ON OutlookAuthStates (State, ExpiryDate);

-- Table to store user access tokens for delegated permissions
CREATE TABLE OutlookUserTokens (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccessToken NVARCHAR(MAX) NOT NULL,
    RefreshToken NVARCHAR(MAX) NULL,
    ExpiryDate DATETIME2 NOT NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UserEmail NVARCHAR(255) NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

-- Index for token management
CREATE INDEX IX_OutlookUserTokens_ExpiryDate_IsActive ON OutlookUserTokens (ExpiryDate, IsActive);
CREATE INDEX IX_OutlookUserTokens_UserEmail ON OutlookUserTokens (UserEmail);

-- Clean up expired auth states (run periodically)
-- DELETE FROM OutlookAuthStates WHERE ExpiryDate < GETUTCDATE();

-- Clean up expired tokens (run periodically)
-- UPDATE OutlookUserTokens SET IsActive = 0 WHERE ExpiryDate < GETUTCDATE();