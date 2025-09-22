using Microservice.Store.Api.Entities.Domain;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Services.Interfaces
{
    /// <summary>
    /// Interface for services related to products.
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Retrieves products based on the specified product ID.
        /// </summary>
        /// <param name="productId">Optional product ID to filter the products.</param>
        /// <returns>A list of product responses.</returns>
        IEnumerable<ProductResponse> GetProducts(short? productId);

        /// <summary>
        /// Creates a new product asynchronously.
        /// </summary>
        /// <param name="productRequest">The request containing details of the product to create.</param>
        /// <returns>A task that represents the asynchronous operation, with a result indicating success.</returns>
        Task<string> CreateProductAsync(ProductRequest productRequest);

        /// <summary>
        /// Updates an existing product asynchronously.
        /// </summary>
        /// <param name="productRequest">The request containing updated information.</param>
        /// <returns>A task that represents the asynchronous operation, with a result indicating success.</returns>
        Task<string> UpdateProductAsync(ProductRequest productRequest);

        /// <summary>
        /// Delete an existing product asynchronously.
        /// </summary>
        /// <param name="productId">Product identifier.</param>
        /// <returns>A task representing the asynchronous operation, with a result indicating the success of the operation.</returns>
        Task<string> DeleteProductAsync(short productId);
    }
}