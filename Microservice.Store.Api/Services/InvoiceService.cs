using System.Globalization;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Microservice.Store.Api.Services.Interfaces;
using Microservice.Store.Api.Clients.Interfaces;
using Microservice.Store.Api.Configuration;
using Microservice.Store.Api.Entities.Domain;
using Microservice.Store.Api.Entities.Model;
using Microservice.Store.Api.Exceptions;
using Microservice.Store.Api.Properties;

namespace Microservice.Store.Api.Services
{
    /// <summary>
    /// Provides services for managing invoices.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="InvoiceService"/> class.
    /// </remarks>
    /// <param name="logger">The logger instance.</param>
    /// <param name="invoiceClient">The invoice client instance.</param>
    /// <param name="invoiceProductClient">The invoice product client instance.</param>
    /// <param name="productClient">The product client instance.</param>
    /// <param name="httpClientFactory">HTTP client factory for external API calls.</param>
    /// <param name="apiSettings">API configuration settings.</param>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    public class InvoiceService(
        ILogger<BaseService> logger,
        IInvoiceClient invoiceClient,
        IInvoiceProductClient invoiceProductClient,
        IProductClient productClient,
        IHttpClientFactory httpClientFactory,
        IOptions<ApiSettings> apiSettings) : BaseService(logger), IInvoiceService
    {
        /// <summary>
        /// The client used to interact with invoices.
        /// </summary>
        private readonly IInvoiceClient _invoiceClient = invoiceClient ?? throw new ArgumentNullException(nameof(invoiceClient));

        /// <summary>
        /// The client used to interact with invoice products.
        /// </summary>
        private readonly IInvoiceProductClient _invoiceProductClient = invoiceProductClient ?? throw new ArgumentNullException(nameof(invoiceProductClient));

        /// <summary>
        /// The client used to interact with products.
        /// </summary>
        private readonly IProductClient _productClient = productClient ?? throw new ArgumentNullException(nameof(productClient));

        /// <summary>
        /// HTTP client factory for external API calls.
        /// </summary>
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));

        /// <summary>
        /// API configuration settings.
        /// </summary>
        private readonly ApiSettings _apiSettings = apiSettings?.Value ?? throw new ArgumentNullException(nameof(apiSettings));

        /// <summary>
        /// Creates a new invoice with products and processes the transaction through Bancolombia API.
        /// </summary>
        /// <param name="request">Invoice request containing account ID and products.</param>
        /// <returns>Complete invoice response with transaction details.</returns>
        /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
        /// <exception cref="EntityNotFoundException">Thrown when a product is not found.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is insufficient stock.</exception>
        /// <exception cref="Exception">Thrown when an error occurs during the operation.</exception>
        public async Task<InvoiceResponse> CreateInvoiceAsync(InvoiceRequest request)
        {
            try
            {
                ValidateInvoiceRequest(request);

                decimal totalAmount = await CalculateTotalAmountAsync(request.Products);

                TransactionHistoryResponse transactionResponse = await ProcessTransactionAsync(request.AccountId, totalAmount);

                Invoice invoice = new Invoice
                {
                    AccountId = transactionResponse.FromAccountId,
                    CustomerName = transactionResponse.FromAccountCustomerName,
                    TotalAmount = transactionResponse.Amount,
                    InvoiceDate = transactionResponse.TransactionDate
                };

                Invoice createdInvoice = await this._invoiceClient.CreateInvoiceAsync(invoice);

                await CreateInvoiceProductsAsync(createdInvoice.Id, request.Products);

                await UpdateProductStockAsync(request.Products);

                return await BuildInvoiceResponseAsync(createdInvoice);
            }
            catch (Exception ex)
            {
                this.LogException(ex);
                throw;
            }
        }

        /// <summary>
        /// Retrieves all invoices.
        /// </summary>
        /// <returns>Collection of invoice responses.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during the operation.</exception>
        public IEnumerable<InvoiceResponse> GetInvoices()
        {
            try
            {
                IEnumerable<Invoice> invoices = this._invoiceClient.GetInvoices(null).ToList();
                return GetInvoicesResponse(invoices);
            }
            catch (Exception ex)
            {
                this.LogException(ex);
                throw;
            }
        }

        /// <summary>
        /// Retrieves a specific invoice by ID.
        /// </summary>
        /// <param name="invoiceId">Invoice identifier.</param>
        /// <returns>Invoice response or null if not found.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during the operation.</exception>
        public InvoiceResponse? GetInvoiceById(long invoiceId)
        {
            try
            {
                Invoice? invoice = this._invoiceClient.GetInvoice(i => i.Id == invoiceId);
                return invoice != null ? BuildInvoiceResponseSync(invoice) : null;
            }
            catch (Exception ex)
            {
                this.LogException(ex);
                throw;
            }
        }

        /// <summary>
        /// Validates the invoice request.
        /// </summary>
        /// <param name="request">Invoice request to validate.</param>
        /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
        private static void ValidateInvoiceRequest(InvoiceRequest request)
        {
            if (request == null)
                throw new ArgumentException("Invoice request cannot be null");

            if (request.AccountId <= 0)
                throw new ArgumentException("AccountId must be greater than 0");

            if (request.Products == null || !request.Products.Any())
                throw new ArgumentException("At least one product is required");

            foreach (InvoiceProductRequest product in request.Products)
            {
                if (product.ProductId <= 0)
                    throw new ArgumentException($"Invalid ProductId: {product.ProductId}");

                if (product.Quantity <= 0)
                    throw new ArgumentException($"Quantity must be greater than 0 for ProductId: {product.ProductId}");
            }
        }

        /// <summary>
        /// Calculates the total amount based on product quantities and prices, and validates stock availability.
        /// </summary>
        /// <param name="products">List of products with quantities.</param>
        /// <returns>Total calculated amount.</returns>
        /// <exception cref="EntityNotFoundException">Thrown when a product is not found.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is insufficient stock.</exception>
        private Task<decimal> CalculateTotalAmountAsync(List<InvoiceProductRequest> products)
        {
            decimal total = 0;

            foreach (InvoiceProductRequest productRequest in products)
            {
                Product? product = this._productClient.GetProduct(p => p.Id == productRequest.ProductId);

                if (product == null)
                {
                    throw new EntityNotFoundException(productRequest.ProductId);
                }

                if (product.Stock < productRequest.Quantity)
                {
                    throw new GenericFieldException(
                        $"Stock insuficiente para el producto '{product.Name}'. " +
                        $"Disponible: {product.Stock}, Solicitado: {productRequest.Quantity}");
                }

                total += product.Price * productRequest.Quantity;
            }

            return Task.FromResult(total);
        }

        /// <summary>
        /// Processes transaction through Bancolombia API.
        /// </summary>
        /// <param name="accountId">Source account ID.</param>
        /// <param name="amount">Transaction amount.</param>
        /// <returns>Transaction response from Bancolombia API.</returns>
        /// <exception cref="GenericFieldException">Thrown when transaction processing fails with API error message.</exception>
        /// <exception cref="InvalidOperationException">Thrown when transaction processing fails.</exception>
        private async Task<TransactionHistoryResponse> ProcessTransactionAsync(int accountId, decimal amount)
        {
            HttpClient httpClient = this._httpClientFactory.CreateClient("BancolombiaApi");

            TransactionHistoryRequest transactionRequest = new TransactionHistoryRequest
            {
                FromAccountId = accountId,
                Amount = amount
            };

            string jsonContent = JsonSerializer.Serialize(transactionRequest);
            StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(
                this._apiSettings.BancolombiaApi.Endpoints.TransactionHistory,
                content);

            string responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new GenericFieldException(responseContent);
            }

            try
            {
                TransactionHistoryResponse? transactionResponse = JsonSerializer.Deserialize<TransactionHistoryResponse>(
                    responseContent,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return transactionResponse ?? throw new InvalidOperationException("Failed to process transaction");
            }
            catch (JsonException)
            {
                throw new GenericFieldException(responseContent);
            }
        }

        /// <summary>
        /// Creates invoice product relationships in the database.
        /// </summary>
        /// <param name="invoiceId">Invoice identifier.</param>
        /// <param name="products">List of products to associate.</param>
        private async Task CreateInvoiceProductsAsync(long invoiceId, List<InvoiceProductRequest> products)
        {
            foreach (InvoiceProductRequest productRequest in products)
            {
                InvoiceProduct invoiceProduct = new InvoiceProduct
                {
                    InvoiceId = invoiceId,
                    ProductId = productRequest.ProductId,
                    Quantity = productRequest.Quantity
                };

                await this._invoiceProductClient.CreateInvoiceProductAsync(invoiceProduct);
            }
        }

        /// <summary>
        /// Updates product stock after invoice creation.
        /// </summary>
        /// <param name="products">List of products with quantities to deduct.</param>
        private async Task UpdateProductStockAsync(List<InvoiceProductRequest> products)
        {
            foreach (InvoiceProductRequest productRequest in products)
            {
                Product? product = this._productClient.GetProduct(p => p.Id == productRequest.ProductId);

                if (product != null)
                {
                    product.Stock -= productRequest.Quantity;
                    await this._productClient.UpdateProductAsync(product);
                }
            }
        }

        /// <summary>
        /// Creates invoice response objects from a list of invoices.
        /// </summary>
        /// <param name="invoices">The list of invoices.</param>
        /// <returns>A list of invoice response objects.</returns>
        private IEnumerable<InvoiceResponse> GetInvoicesResponse(IEnumerable<Invoice> invoices)
        {
            return from invoice in invoices
                   select BuildInvoiceResponseSync(invoice);
        }

        /// <summary>
        /// Builds a complete invoice response with product details (async version).
        /// </summary>
        /// <param name="invoice">Invoice entity.</param>
        /// <returns>Complete invoice response.</returns>
        private async Task<InvoiceResponse> BuildInvoiceResponseAsync(Invoice invoice)
        {
            InvoiceResponse response = new InvoiceResponse
            {
                Id = invoice.Id,
                AccountId = invoice.AccountId,
                CustomerName = invoice.CustomerName,
                TotalAmount = invoice.TotalAmount,
                InvoiceDate = invoice.InvoiceDate
            };

            IEnumerable<InvoiceProduct> invoiceProducts = this._invoiceProductClient
                .GetInvoiceProducts(ip => ip.InvoiceId == invoice.Id)
                .ToList();

            foreach (InvoiceProduct invoiceProduct in invoiceProducts)
            {
                Product? product = this._productClient.GetProduct(p => p.Id == invoiceProduct.ProductId);
                if (product != null)
                {
                    response.Products.Add(new InvoiceProductResponse
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = invoiceProduct.Quantity,
                        TotalPrice = product.Price * invoiceProduct.Quantity
                    });
                }
            }

            return response;
        }

        /// <summary>
        /// Builds a complete invoice response with product details (sync version).
        /// </summary>
        /// <param name="invoice">Invoice entity.</param>
        /// <returns>Complete invoice response.</returns>
        private InvoiceResponse BuildInvoiceResponseSync(Invoice invoice)
        {
            return BuildInvoiceResponseAsync(invoice).GetAwaiter().GetResult();
        }
    }
}