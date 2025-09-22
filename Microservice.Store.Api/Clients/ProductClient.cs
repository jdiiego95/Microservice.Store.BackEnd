using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microservice.Store.Api.Clients.Interfaces;
using Microservice.Store.Api.Entities;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Clients
{
    /// <summary>
    /// Client class for managing Product entity operations including retrieval, creation, update and deletion
    /// </summary>
    /// <remarks>
    /// This internal client provides Product entity operations using Entity Framework directly,
    /// utilizing execution strategies for reliable database operations
    /// </remarks>
    /// <param name="context">The Entity Framework context for database operations</param>
    /// <exception cref="ArgumentNullException">Thrown when context parameter is null</exception>
    internal class ProductClient : BaseClient, IProductClient
    {
        /// <summary>
        /// Initializes a new instance of the ProductClient class
        /// </summary>
        /// <param name="context">The Entity Framework context for database operations</param>
        public ProductClient(MainContext context) : base(context)
        {
        }

        /// <summary>
        /// Retrieves a collection of products based on the specified filter criteria
        /// </summary>
        /// <param name="filter">Optional lambda expression to filter products. If null, returns all products</param>
        /// <returns>An enumerable collection of Product entities matching the filter criteria</returns>
        public IEnumerable<Product> GetProducts(Expression<Func<Product, bool>>? filter)
        {
            var query = _context.Products.AsQueryable();
            return filter != null ? query.Where(filter) : query;
        }

        /// <summary>
        /// Retrieves a single product based on the specified filter criteria
        /// </summary>
        /// <param name="filter">Lambda expression to identify the specific product to retrieve</param>
        /// <returns>The Product entity matching the filter criteria, or null if no match is found</returns>
        public Product? GetProduct(Expression<Func<Product, bool>> filter)
        {
            return _context.Products.FirstOrDefault(filter);
        }

        /// <summary>
        /// Creates a new product entity asynchronously with resilient execution strategy
        /// </summary>
        /// <param name="product">The Product entity to be created in the database</param>
        /// <returns>A task containing the created Product entity</returns>
        /// <remarks>
        /// Uses Entity Framework's execution strategy to handle transient failures during database operations
        /// </remarks>
        public async Task<Product> CreateProductAsync(Product product)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync().ConfigureAwait(false);
                return product;
            });
        }

        /// <summary>
        /// Updates an existing product entity asynchronously
        /// </summary>
        /// <param name="product">The Product entity to be updated in the database</param>
        /// <returns>A task containing the updated Product entity</returns>
        public async Task<Product> UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync().ConfigureAwait(false);
            return product;
        }

        /// <summary>
        /// Deletes an existing product entity asynchronously
        /// </summary>
        /// <param name="productId">The identifier of the product to be deleted</param>
        /// <returns>A task representing the asynchronous delete operation</returns>
        public async Task DeleteProductAsync(short productId)
        {
            var product = await _context.Products.FindAsync(productId).ConfigureAwait(false);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync().ConfigureAwait(false);
            }
        }
    }
}