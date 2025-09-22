using System.Linq.Expressions;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Clients.Interfaces
{
    /// <summary>
    /// Interface for client operations related to products.
    /// </summary>
    public interface IProductClient
    {
        /// <summary>
        /// Retrieves products based on a filter.
        /// </summary>
        /// <param name="filter">An expression to filter the products.</param>
        /// <returns>A collection of products that match the filter.</returns>
        IEnumerable<Product> GetProducts(Expression<Func<Product, bool>>? filter);

        /// <summary>
        /// Retrieves a single product based on a filter.
        /// </summary>
        /// <param name="filter">An expression to filter the product.</param>
        /// <returns>The product that matches the filter, or null if no match is found.</returns>
        Product? GetProduct(Expression<Func<Product, bool>> filter);

        /// <summary>
        /// Creates a new product asynchronously.
        /// </summary>
        /// <param name="product">The product to create.</param>
        /// <returns>A task representing the asynchronous operation, with the created product.</returns>
        Task<Product> CreateProductAsync(Product product);

        /// <summary>
        /// Updates an existing product asynchronously.
        /// </summary>
        /// <param name="product">The product to update.</param>
        /// <returns>A task representing the asynchronous operation, with the updated product.</returns>
        Task<Product> UpdateProductAsync(Product product);

        /// <summary>
        /// Delete an existing product asynchronously.
        /// </summary>
        /// <param name="productId">Product identifier.</param>
        Task DeleteProductAsync(short productId);
    }
}