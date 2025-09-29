using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microservice.Store.Api.Clients.Interfaces;
using Microservice.Store.Api.Entities;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Clients
{
    /// <summary>
    /// Client class for managing Invoice entity operations including retrieval and creation
    /// </summary>
    /// <remarks>
    /// This internal client provides basic Invoice entity operations using Entity Framework directly,
    /// utilizing execution strategies for reliable database operations
    /// </remarks>
    /// <param name="context">The Entity Framework context for database operations</param>
    /// <exception cref="ArgumentNullException">Thrown when context parameter is null</exception>
    internal class InvoiceClient : BaseClient, IInvoiceClient
    {
        /// <summary>
        /// Initializes a new instance of the InvoiceClient class
        /// </summary>
        /// <param name="context">The Entity Framework context for database operations</param>
        public InvoiceClient(MainContext context) : base(context)
        {
        }

        /// <summary>
        /// Retrieves a collection of invoices based on the specified filter criteria
        /// </summary>
        /// <param name="filter">Optional lambda expression to filter invoices. If null, returns all invoices</param>
        /// <returns>An enumerable collection of Invoice entities matching the filter criteria</returns>
        public IEnumerable<Invoice> GetInvoices(Expression<Func<Invoice, bool>>? filter)
        {
            var query = _context.Invoices.AsQueryable();
            return filter != null ? query.Where(filter) : query;
        }

        /// <summary>
        /// Retrieves a single invoice based on the specified filter criteria
        /// </summary>
        /// <param name="filter">Lambda expression to identify the specific invoice to retrieve</param>
        /// <returns>The Invoice entity matching the filter criteria, or null if no match is found</returns>
        public Invoice? GetInvoice(Expression<Func<Invoice, bool>> filter)
        {
            return _context.Invoices.FirstOrDefault(filter);
        }

        /// <summary>
        /// Creates a new invoice entity asynchronously with resilient execution strategy
        /// </summary>
        /// <param name="invoice">The Invoice entity to be created in the database</param>
        /// <returns>A task containing the created Invoice entity</returns>
        /// <remarks>
        /// Uses Entity Framework's execution strategy to handle transient failures during database operations
        /// </remarks>
        public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync().ConfigureAwait(false);
                return invoice;
            });
        }
    }
}