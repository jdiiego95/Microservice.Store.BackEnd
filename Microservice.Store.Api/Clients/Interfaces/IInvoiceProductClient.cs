using System.Linq.Expressions;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Clients.Interfaces
{
    /// <summary>
    /// Interface for client operations related to invoice products.
    /// </summary>
    public interface IInvoiceProductClient
    {
        /// <summary>
        /// Retrieves invoice products based on a filter.
        /// </summary>
        /// <param name="filter">An expression to filter the invoice products.</param>
        /// <returns>A collection of invoice products that match the filter.</returns>
        IEnumerable<InvoiceProduct> GetInvoiceProducts(Expression<Func<InvoiceProduct, bool>>? filter);

        /// <summary>
        /// Retrieves a single invoice product based on a filter.
        /// </summary>
        /// <param name="filter">An expression to filter the invoice product.</param>
        /// <returns>The invoice product that matches the filter, or null if no match is found.</returns>
        InvoiceProduct? GetInvoiceProduct(Expression<Func<InvoiceProduct, bool>> filter);

        /// <summary>
        /// Creates a new invoice product asynchronously.
        /// </summary>
        /// <param name="invoiceProduct">The invoice product to create.</param>
        /// <returns>A task representing the asynchronous operation, with the created invoice product.</returns>
        Task<InvoiceProduct> CreateInvoiceProductAsync(InvoiceProduct invoiceProduct);
    }
}