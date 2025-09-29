using Microservice.Store.Api.Entities.Domain;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Services.Interfaces
{
    /// <summary>
    /// Interface for invoice service operations
    /// </summary>
    public interface IInvoiceService
    {
        /// <summary>
        /// Creates a new invoice with products and processes the transaction through Bancolombia API
        /// </summary>
        /// <param name="request">Invoice request containing account ID and products</param>
        /// <returns>Complete invoice response with transaction details</returns>
        Task<InvoiceResponse> CreateInvoiceAsync(InvoiceRequest request);

        /// <summary>
        /// Retrieves all invoices
        /// </summary>
        /// <returns>Collection of invoice responses</returns>
        IEnumerable<InvoiceResponse> GetInvoices();

        /// <summary>
        /// Retrieves a specific invoice by ID
        /// </summary>
        /// <param name="invoiceId">Invoice identifier</param>
        /// <returns>Invoice response or null if not found</returns>
        InvoiceResponse? GetInvoiceById(long invoiceId);
    }
}