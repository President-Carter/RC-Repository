IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [GLMS_Clients] (
    [ClientId] int NOT NULL IDENTITY,
    [Name] nvarchar(150) NOT NULL,
    [ContactDetails] nvarchar(250) NOT NULL,
    [Region] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_GLMS_Clients] PRIMARY KEY ([ClientId])
);

CREATE TABLE [GLMS_Contracts] (
    [ContractId] int NOT NULL IDENTITY,
    [ClientId] int NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [ServiceLevel] nvarchar(50) NOT NULL,
    [SignedAgreementFileName] nvarchar(500) NOT NULL,
    [SignedAgreementFilePath] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_GLMS_Contracts] PRIMARY KEY ([ContractId]),
    CONSTRAINT [FK_GLMS_Contracts_GLMS_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [GLMS_Clients] ([ClientId]) ON DELETE CASCADE
);

CREATE TABLE [GLMS_ServiceRequests] (
    [ServiceRequestId] int NOT NULL IDENTITY,
    [ContractId] int NOT NULL,
    [Description] nvarchar(1000) NOT NULL,
    [CostInZar] decimal(18,2) NOT NULL,
    [CostInUsd] decimal(18,2) NOT NULL,
    [Status] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_GLMS_ServiceRequests] PRIMARY KEY ([ServiceRequestId]),
    CONSTRAINT [FK_GLMS_ServiceRequests_GLMS_Contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [GLMS_Contracts] ([ContractId]) ON DELETE CASCADE
);

CREATE INDEX [IX_GLMS_Contracts_ClientId] ON [GLMS_Contracts] ([ClientId]);

CREATE INDEX [IX_GLMS_ServiceRequests_ContractId] ON [GLMS_ServiceRequests] ([ContractId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260518183458_InitialAzureSchemaCreate', N'9.0.16');

COMMIT;
GO

