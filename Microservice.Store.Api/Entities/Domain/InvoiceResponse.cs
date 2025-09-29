namespace Microservice.Store.Api.Entities.Model
{
    /// <summary>
    /// Represents the response model containing complete invoice information.
    /// </summary>
    public class InvoiceResponse
    {
        /// <summary>
        /// Gets or sets the unique identifier of the invoice.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the account identifier for the invoice.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the customer name.
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the total amount of the invoice.
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the invoice creation date.
        /// </summary>
        public DateTime InvoiceDate { get; set; }

        /// <summary>
        /// Gets or sets the list of products in the invoice with their details.
        /// </summary>
        public List<InvoiceProductResponse> Products { get; set; } = new List<InvoiceProductResponse>();
    }

    /// <summary>
    /// Represents a product item in the invoice response with complete details.
    /// </summary>
    public class InvoiceProductResponse
    {
        /// <summary>
        /// Gets or sets the product identifier.
        /// </summary>
        public short ProductId { get; set; }

        /// <summary>
        /// Gets or sets the product name.
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity of the product in the invoice.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the total price for this product (unit price * quantity).
        /// </summary>
        public decimal TotalPrice { get; set; }
    }
}