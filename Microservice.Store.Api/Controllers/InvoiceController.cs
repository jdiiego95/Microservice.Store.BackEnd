using Microsoft.AspNetCore.Mvc;
using Microservice.Store.Api.Services.Interfaces;
using Microservice.Store.Api.Entities.Domain;
using Microservice.Store.Api.Entities.Model;

namespace Microservice.Store.Api.Controllers
{
    /// <summary>
    /// Controller for managing invoice operations.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="InvoiceController"/> class.
    /// </remarks>
    /// <param name="invoiceService">The invoice service instance.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="invoiceService"/> is null.</exception>
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController(IInvoiceService invoiceService) : BaseApiController
    {
        /// <summary>
        /// The service instance for managing invoices.
        /// </summary>
        private readonly IInvoiceService _invoiceService = invoiceService ?? throw new ArgumentNullException(nameof(invoiceService));

        /// <summary>
        /// Creates a new invoice with products and processes the payment transaction.
        /// </summary>
        /// <param name="invoiceRequest">The invoice request containing account ID and products with quantities.</param>
        /// <returns>A task representing the asynchronous operation, with an action result containing the created invoice.</returns>
        /// <response code="201">If the invoice was created successfully.</response>
        /// <response code="400">If a business rule validation fails or request data is invalid.</response>
        /// <response code="404">If a requested product is not found.</response>
        /// <response code="409">If there's a conflict with the current state of the resource.</response>
        /// <response code="500">If an unexpected error occurs during invoice creation or transaction processing.</response>
        [HttpPost]
        [ProducesResponseType(typeof(InvoiceResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<InvoiceResponse>> CreateInvoiceAsync([FromBody] InvoiceRequest invoiceRequest)
        {
            var result = await this.ExecuteWithErrorHandlingAsync(() => this._invoiceService.CreateInvoiceAsync(invoiceRequest));

            if (result.Result is OkObjectResult okResult)
            {
                return StatusCode(StatusCodes.Status201Created, okResult.Value);
            }

            return result;
        }

        /// <summary>
        /// Retrieves all invoices in the system.
        /// </summary>
        /// <returns>An action result containing a collection of invoice responses.</returns>
        /// <response code="200">Returns the collection of invoice responses.</response>
        /// <response code="400">If a business rule validation fails.</response>
        /// <response code="404">If a requested resource is not found.</response>
        /// <response code="500">If an unexpected error occurs.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<InvoiceResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<IEnumerable<InvoiceResponse>> GetInvoices()
        {
            return this.ExecuteWithErrorHandling(() => this._invoiceService.GetInvoices());
        }

        /// <summary>
        /// Retrieves a specific invoice by its identifier.
        /// </summary>
        /// <param name="id">The invoice identifier.</param>
        /// <returns>An action result containing the invoice response.</returns>
        /// <response code="200">Returns the invoice response.</response>
        /// <response code="400">If the invoice ID is invalid.</response>
        /// <response code="404">If the invoice is not found.</response>
        /// <response code="500">If an unexpected error occurs.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(InvoiceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<InvoiceResponse> GetInvoiceById(long id)
        {
            return this.ExecuteWithErrorHandling(() => this._invoiceService.GetInvoiceById(id));
        }
    }
}