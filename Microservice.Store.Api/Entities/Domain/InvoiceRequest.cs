namespace Microservice.Store.Api.Entities.Domain
{
    /// <summary>
    /// Represents the request model used to create an invoice.
    /// </summary>
    public class InvoiceRequest
    {
        /// <summary>
        /// Gets or sets the account identifier for the invoice.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the list of products with their quantities for the invoice.
        /// </summary>
        public List<InvoiceProductRequest> Products { get; set; } = new List<InvoiceProductRequest>();
    }

    /// <summary>
    /// Represents a product item in the invoice request.
    /// </summary>
    public class InvoiceProductRequest
    {
        /// <summary>
        /// Gets or sets the product identifier.
        /// </summary>
        public short ProductId { get; set; }

        /// <summary>
        /// Gets or sets the quantity of the product.
        /// </summary>
        public int Quantity { get; set; }
    }
}