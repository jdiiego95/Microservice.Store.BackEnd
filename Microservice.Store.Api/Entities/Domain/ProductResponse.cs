namespace Microservice.Store.Api.Entities.Model
{
    /// <summary>
    /// Represents the response model containing complete product information.
    /// </summary>
    public class ProductResponse
    {
        /// <summary>
        /// Gets or sets the unique identifier of the product.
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

        /// <summary>
        /// Gets or sets the creation date of the product.
        /// </summary>
        public DateTime CreationDate { get; set; }
    }
}