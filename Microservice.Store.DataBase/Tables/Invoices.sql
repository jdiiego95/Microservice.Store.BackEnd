CREATE TABLE [dbo].[Invoices]
(
    [Id] BIGINT NOT NULL IDENTITY(1,1),
    [AccountId] INT NOT NULL,
    [CustomerName] NVARCHAR(100) NOT NULL,
    [TotalAmount] DECIMAL(18,2) NOT NULL,
    [InvoiceDate] DATETIME NOT NULL DEFAULT(GETDATE()),
    CONSTRAINT [PK_Invoice] PRIMARY KEY ([Id]),
);