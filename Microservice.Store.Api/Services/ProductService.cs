using System.Globalization;
using System.Linq.Expressions;
using Microservice.Store.Api.Clients.Interfaces;
using Microservice.Store.Api.Entities.Domain;
using Microservice.Store.Api.Entities.Model;
using Microservice.Store.Api.Exceptions;
using Microservice.Store.Api.Properties;
using Microservice.Store.Api.Services.Interfaces;

namespace Microservice.Store.Api.Services
{
    /// <summary>
    /// Provides services for managing products.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ProductService"/> class.
    /// </remarks>
    /// <param name="logger">The logger instance.</param>
    /// <param name="productClient">The product client instance.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="productClient"/> is null.</exception>
    public class ProductService(ILogger<BaseService> logger, IProductClient productClient) : BaseService(logger), IProductService
    {
        /// <summary>
        /// The client used to interact with products.
        /// </summary>
        private readonly IProductClient _productClient = productClient ?? throw new ArgumentNullException(nameof(productClient));

        /// <summary>
        /// Retrieves products based on the specified product ID.
        /// </summary>
        /// <param name="productId">Optional product ID to filter the products.</param>
        /// <returns>A list of product responses.</returns>
        /// <exception cref="Exception">Thrown when an error occurs during the operation.</exception>
        public IEnumerable<ProductResponse> GetProducts(short? productId)
        {
            try
            {
                Expression<Func<Product, bool>>? filter = productId > 0 ? x => x.Id == productId : null;

                IEnumerable<Product> products = this._productClient.GetProducts(filter);

                return GetProductsResponse(products);
            }
            catch (Exception ex)
            {
                this.LogException(ex);
                throw;
            }
        }

        /// <summary>
        /// Creates a new product asynchronously.
        /// </summary>
        /// <param name="productRequest">The product request containing the details of the product to create.</param>
        /// <returns>A task representing the asynchronous operation, with a result indicating the success of the operation.</returns>
        /// <exception cref="EntityAlreadyExistsException">Thrown when a product with the same name already exists.</exception>
        /// <exception cref="Exception">Thrown when an error occurs during the operation.</exception>
        public async Task<string> CreateProductAsync(ProductRequest productRequest)
        {
            try
            {
                Product? currentProduct = this._productClient.GetProduct(x => x.Name.Equals(productRequest.Name));

                if (currentProduct == null)
                {
                    Product newProduct = CreateNewProductFromProductRequest(productRequest);

                    await this._productClient.CreateProductAsync(newProduct).ConfigureAwait(false);

                    return string.Format(CultureInfo.CurrentCulture, Resources.EntityCreatedSuccessfully, productRequest.Name);
                }
                else
                {
                    throw new EntityAlreadyExistsException(productRequest.Name);
                }
            }
            catch (Exception ex)
            {
                this.LogException(ex);
                throw;
            }
        }

        /// <summary>
        /// Delete an existing product asynchronously.
        /// </summary>
        /// <param name="productId">Product identifier.</param>
        /// <returns>A task representing the asynchronous operation, with a result indicating the success of the operation.</returns>
        /// <exception cref="EntityNotFoundException">Thrown when the product does not exist.</exception>
        /// <exception cref="Exception">Thrown when an error occurs during the operation.</exception>
        public async Task<string> DeleteProductAsync(short productId)
        {
            try
            {
                Product? currentProduct = this._productClient.GetProduct(x => x.Id.Equals(productId));

                if (currentProduct != null)
                {
                    await this._productClient.DeleteProductAsync(productId).ConfigureAwait(false);

                    return Resources.EntityDeleteSuccessfully;
                }
                else
                {
                    throw new EntityNotFoundException(productId);
                }
            }
            catch (Exception ex)
            {
                this.LogException(ex);
                throw;
            }
        }

        /// <summary>
        /// Updates an existing product asynchronously.
        /// </summary>
        /// <param name="productRequest">The product request containing updated information.</param>
        /// <returns>A task representing the asynchronous operation, with a result indicating the success of the operation.</returns>
        /// <exception cref="EntityNotFoundException">Thrown when the product does not exist.</exception>
        /// <exception cref="Exception">Thrown when an error occurs during the operation.</exception>
        public async Task<string> UpdateProductAsync(ProductRequest productRequest)
        {
            try
            {
                Product? currentProduct = this._productClient.GetProduct(x => x.Id == productRequest.Id);

                if (currentProduct == null)
                {
                    throw new EntityNotFoundException(productRequest.Id);
                }

                Product? existingProductWithSameName = this._productClient.GetProduct(x =>
                    x.Name == productRequest.Name &&
                    x.Id != productRequest.Id);

                if (existingProductWithSameName != null)
                {
                    throw new EntityAlreadyExistsException(productRequest.Name);
                }

                currentProduct.Name = productRequest.Name;
                currentProduct.Price = productRequest.Price;
                currentProduct.Stock = productRequest.Stock;

                await this._productClient.UpdateProductAsync(currentProduct).ConfigureAwait(false);

                return string.Format(CultureInfo.CurrentCulture,
                    Resources.EntityUpdateSuccessfully,
                    productRequest.Name);
            }
            catch (Exception ex)
            {
                this.LogException(ex);
                throw;
            }
        }

        /// <summary>
        /// Creates product response objects from a list of products.
        /// </summary>
        /// <param name="products">The list of products.</param>
        /// <returns>A list of product response objects.</returns>
        private static IEnumerable<ProductResponse> GetProductsResponse(IEnumerable<Product> products)
        {
            return from product in products
                   select new ProductResponse
                   {
                       Id = product.Id,
                       Name = product.Name,
                       Price = product.Price,
                       Stock = product.Stock,
                       CreationDate = product.CreationDate
                   };
        }

        /// <summary>
        /// Creates a product entity from a product request.
        /// </summary>
        /// <param name="productRequest">The product request containing the details of the product to create.</param>
        /// <returns>The created product entity.</returns>
        private static Product CreateNewProductFromProductRequest(ProductRequest productRequest)
        {
            return new Product
            {
                Name = productRequest.Name,
                Price = productRequest.Price,
                Stock = productRequest.Stock,
                CreationDate = DateTime.Now
            };
        }
    }
}