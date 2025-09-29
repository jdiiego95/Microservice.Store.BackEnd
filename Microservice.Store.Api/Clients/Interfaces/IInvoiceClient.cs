using System.Linq.Expressions;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Clients.Interfaces
{
    /// <summary>
    /// Interface for client operations related to invoices.
    /// </summary>
    public interface IInvoiceClient
    {
        /// <summary>
        /// Retrieves invoices based on a filter.
        /// </summary>
        /// <param name="filter">An expression to filter the invoices.</param>
        /// <returns>A collection of invoices that match the filter.</returns>
        IEnumerable<Invoice> GetInvoices(Expression<Func<Invoice, bool>>? filter);

        /// <summary>
        /// Retrieves a single invoice based on a filter.
        /// </summary>
        /// <param name="filter">An expression to filter the invoice.</param>
        /// <returns>The invoice that matches the filter, or null if no match is found.</returns>
        Invoice? GetInvoice(Expression<Func<Invoice, bool>> filter);

        /// <summary>
        /// Creates a new invoice asynchronously.
        /// </summary>
        /// <param name="invoice">The invoice to create.</param>
        /// <returns>A task representing the asynchronous operation, with the created invoice.</returns>
        Task<Invoice> CreateInvoiceAsync(Invoice invoice);
    }
}