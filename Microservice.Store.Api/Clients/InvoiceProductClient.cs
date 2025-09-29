using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microservice.Store.Api.Clients.Interfaces;
using Microservice.Store.Api.Entities;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Clients
{
    /// <summary>
    /// Client class for managing InvoiceProduct entity operations including retrieval and creation
    /// </summary>
    /// <remarks>
    /// This internal client provides basic InvoiceProduct entity operations using Entity Framework directly,
    /// utilizing execution strategies for reliable database operations
    /// </remarks>
    /// <param name="context">The Entity Framework context for database operations</param>
    /// <exception cref="ArgumentNullException">Thrown when context parameter is null</exception>
    internal class InvoiceProductClient : BaseClient, IInvoiceProductClient
    {
        /// <summary>
        /// Initializes a new instance of the InvoiceProductClient class
        /// </summary>
        /// <param name="context">The Entity Framework context for database operations</param>
        public InvoiceProductClient(MainContext context) : base(context)
        {
        }

        /// <summary>
        /// Retrieves a collection of invoice products based on the specified filter criteria
        /// </summary>
        /// <param name="filter">Optional lambda expression to filter invoice products. If null, returns all invoice products</param>
        /// <returns>An enumerable collection of InvoiceProduct entities matching the filter criteria</returns>
        public IEnumerable<InvoiceProduct> GetInvoiceProducts(Expression<Func<InvoiceProduct, bool>>? filter)
        {
            var query = _context.InvoiceProducts.AsQueryable();
            return filter != null ? query.Where(filter) : query;
        }

        /// <summary>
        /// Retrieves a single invoice product based on the specified filter criteria
        /// </summary>
        /// <param name="filter">Lambda expression to identify the specific invoice product to retrieve</param>
        /// <returns>The InvoiceProduct entity matching the filter criteria, or null if no match is found</returns>
        public InvoiceProduct? GetInvoiceProduct(Expression<Func<InvoiceProduct, bool>> filter)
        {
            return _context.InvoiceProducts.FirstOrDefault(filter);
        }

        /// <summary>
        /// Creates a new invoice product entity asynchronously with resilient execution strategy
        /// </summary>
        /// <param name="invoiceProduct">The InvoiceProduct entity to be created in the database</param>
        /// <returns>A task containing the created InvoiceProduct entity</returns>
        /// <remarks>
        /// Uses Entity Framework's execution strategy to handle transient failures during database operations
        /// </remarks>
        public async Task<InvoiceProduct> CreateInvoiceProductAsync(InvoiceProduct invoiceProduct)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                _context.InvoiceProducts.Add(invoiceProduct);
                await _context.SaveChangesAsync().ConfigureAwait(false);
                return invoiceProduct;
            });
        }
    }
}