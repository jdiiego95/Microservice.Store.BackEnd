using Microservice.Store.Api.Entities.Domain;
using Microservice.Store.Api.Entities.Model;
using Microservice.Store.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Microservice.Store.Api.Controllers
{
    /// <summary>
    /// Controller for managing product operations.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ProductController"/> class.
    /// </remarks>
    /// <param name="productService">The product service instance.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="productService"/> is null.</exception>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController(IProductService productService) : BaseApiController
    {
        /// <summary>
        /// The service instance for managing products.
        /// </summary>
        private readonly IProductService _productService = productService ?? throw new ArgumentNullException(nameof(productService));

        /// <summary>
        /// Retrieves a collection of product responses based on a product ID.
        /// </summary>
        /// <param name="productId">The ID of the product to filter by.</param>
        /// <returns>An action result containing a collection of product responses.</returns>
        /// <response code="200">Returns the collection of product responses.</response>
        /// <response code="400">If a business rule validation fails.</response>
        /// <response code="404">If a requested resource is not found.</response>
        /// <response code="409">If there's a conflict with the current state of the resource.</response>
        /// <response code="500">If an unexpected error occurs.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<IEnumerable<ProductResponse>> GetProducts(short? productId)
        {
            return this.ExecuteWithErrorHandling(() => this._productService.GetProducts(productId));
        }

        /// <summary>
        /// Creates a new product asynchronously.
        /// </summary>
        /// <param name="productRequest">The product request containing the product information.</param>
        /// <returns>A task representing the asynchronous operation, with an action result containing a string indicating success.</returns>
        /// <response code="201">If the product was created successfully.</response>
        /// <response code="400">If a business rule validation fails or request data is invalid.</response>
        /// <response code="409">If a product with the same name already exists.</response>
        /// <response code="500">If an unexpected error occurs.</response>
        [HttpPost]
        [ProducesResponseType(typeof(string), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<string>> CreateProductAsync([FromBody] ProductRequest productRequest)
        {
            if (string.IsNullOrWhiteSpace(productRequest.Name))
            {
                return BadRequest("Product name is required.");
            }
            if (productRequest.Price <= 0)
            {
                return BadRequest("Product price must be greater than zero.");
            }
            if (productRequest.Stock < 0)
            {
                return BadRequest("Product stock cannot be negative.");
            }

            var result = await this.ExecuteWithErrorHandlingAsync(() => this._productService.CreateProductAsync(productRequest));

            if (result.Result is OkObjectResult okResult)
            {
                return StatusCode(StatusCodes.Status201Created, okResult.Value);
            }

            return result;
        }

        /// <summary>
        /// Updates an existing product asynchronously.
        /// </summary>
        /// <param name="productRequest">The product request containing updated product information.</param>
        /// <returns>A task representing the asynchronous operation, with an action result containing a string indicating success.</returns>
        /// <response code="200">If the product was updated successfully.</response>
        /// <response code="400">If a business rule validation fails or request data is invalid.</response>
        /// <response code="404">If the product to update is not found.</response>
        /// <response code="409">If updating would result in a conflict with existing data.</response>
        /// <response code="500">If an unexpected error occurs.</response>
        [HttpPut]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<string>> UpdateProductAsync([FromBody] ProductRequest productRequest)
        {
            if (productRequest.Id <= 0)
            {
                return Task.FromResult<ActionResult<string>>(BadRequest("Product ID is required for update operations."));
            }
            if (string.IsNullOrWhiteSpace(productRequest.Name))
            {
                return Task.FromResult<ActionResult<string>>(BadRequest("Product name is required."));
            }
            if (productRequest.Price <= 0)
            {
                return Task.FromResult<ActionResult<string>>(BadRequest("Product price must be greater than zero."));
            }
            if (productRequest.Stock < 0)
            {
                return Task.FromResult<ActionResult<string>>(BadRequest("Product stock cannot be negative."));
            }

            return this.ExecuteWithErrorHandlingAsync(() => this._productService.UpdateProductAsync(productRequest));
        }

        /// <summary>
        /// Deletes an existing product asynchronously.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>A task representing the asynchronous operation, with an action result containing a string indicating success.</returns>
        /// <response code="200">If the product was deleted successfully.</response>
        /// <response code="400">If a business rule validation fails.</response>
        /// <response code="404">If the product to delete is not found.</response>
        /// <response code="500">If an unexpected error occurs.</response>
        [HttpDelete("{productId}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public Task<ActionResult<string>> DeleteProductAsync(short productId)
        {
            if (productId <= 0)
            {
                return Task.FromResult<ActionResult<string>>(BadRequest("Product ID must be greater than zero."));
            }

            return this.ExecuteWithErrorHandlingAsync(() => this._productService.DeleteProductAsync(productId));
        }
    }
}