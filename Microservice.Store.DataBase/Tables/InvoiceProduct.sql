CREATE TABLE [dbo].[InvoiceProduct]
(
    [InvoiceId] BIGINT NOT NULL,
    [ProductId] SMALLINT NOT NULL,
    [Quantity] INT NOT NULL,
    CONSTRAINT [PK_InvoiceProduct] PRIMARY KEY ([InvoiceId], [ProductId]),
    CONSTRAINT [FK_InvoiceProduct_Invoice] FOREIGN KEY ([InvoiceId]) REFERENCES [dbo].[Invoices]([Id]),
    CONSTRAINT [FK_InvoiceProduct_Product] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([Id])
);