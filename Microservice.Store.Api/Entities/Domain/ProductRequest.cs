namespace Microservice.Store.Api.Entities.Domain
{
    /// <summary>
    /// Represents the request model used to create or update a product.
    /// </summary>
    public class ProductRequest
    {
        /// <summary>
        /// Gets or sets the identifier of the product. Used for update operations.
        /// </summary>
        public short Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the product.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the price of the product.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the stock quantity of the product.
        /// </summary>
        public int Stock { get; set; }
    }
}