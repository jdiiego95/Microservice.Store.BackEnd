using System.Linq.Expressions;
using Microservice.Store.Api.Clients.Interfaces;
using Microservice.Store.Api.Controllers;
using Microservice.Store.Api.Entities.Domain;
using Microservice.Store.Api.Entities.Model;
using Microservice.Store.Api.Services;
using Microservice.Store.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace Microservice.Store.Test
{
    [TestClass]
    public class ProductControllerIntegrationTests
    {
        private readonly Mock<ILogger<BaseService>> _mockLogger;
        private readonly Mock<IProductClient> _mockProductClient;
        private readonly IProductService _productService;
        private readonly ProductController _controller;

        public ProductControllerIntegrationTests()
        {
            this._mockLogger = new Mock<ILogger<BaseService>>();
            this._mockProductClient = new Mock<IProductClient>();

            this._productService = new ProductService(
                this._mockLogger.Object,
                this._mockProductClient.Object);

            this._controller = new ProductController(this._productService);
        }

        [TestMethod]
        public void Constructor_NullProductService_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new ProductController(null));
        }

        [TestMethod]
        public void GetProducts_ClientThrowsException_ReturnsInternalServerError()
        {
            short? productId = 1;
            string expectedErrorId = "test-error-id";
            string expectedMessage = $"Ha ocurrido un error no controlado en la aplicación. contacte al administrador del sistema. Id: {expectedErrorId}";

            this._mockProductClient.Setup(x => x.GetProducts(It.IsAny<Expression<Func<Product, bool>>>()))
                .Throws(new Exception("Database connection failed"));

            ActionResult<IEnumerable<ProductResponse>> result = this._controller.GetProducts(productId);

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult objectResult = (ObjectResult)result.Result;
            Assert.AreEqual(StatusCodes.Status500InternalServerError, objectResult.StatusCode);

            string actualMessage = objectResult.Value?.ToString();
            Assert.IsTrue(actualMessage?.Contains("Ha ocurrido un error no controlado en la aplicación"));
        }

        [TestMethod]
        public async Task CreateProductAsync_ValidNewProduct_ReturnsCreated()
        {
            ProductRequest request = new ProductRequest
            {
                Name = "New Product",
                Price = 100.50m,
                Stock = 25
            };

            string expectedSuccessMessage = "La creación del registro New Product, se realizó correctamente";

            this._mockProductClient.Setup(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns((Product)null);

            this._mockProductClient.Setup(x => x.CreateProductAsync(It.IsAny<Product>()))
                .ReturnsAsync(new Product());

            ActionResult<string> result = await this._controller.CreateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult objectResult = (ObjectResult)result.Result;
            Assert.AreEqual(StatusCodes.Status201Created, objectResult.StatusCode);
            Assert.AreEqual(expectedSuccessMessage, objectResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
            this._mockProductClient.Verify(x => x.CreateProductAsync(It.IsAny<Product>()), Times.Once);
        }

        [TestMethod]
        public async Task CreateProductAsync_EmptyName_ReturnsBadRequest()
        {
            ProductRequest request = new ProductRequest
            {
                Name = "",
                Price = 100.50m,
                Stock = 25
            };

            ActionResult<string> result = await this._controller.CreateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
            BadRequestObjectResult badRequestResult = (BadRequestObjectResult)result.Result;
            Assert.AreEqual("Product name is required.", badRequestResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Never);
            this._mockProductClient.Verify(x => x.CreateProductAsync(It.IsAny<Product>()), Times.Never);
        }

        [TestMethod]
        public async Task CreateProductAsync_ZeroPrice_ReturnsBadRequest()
        {
            ProductRequest request = new ProductRequest
            {
                Name = "Test Product",
                Price = 0,
                Stock = 25
            };

            ActionResult<string> result = await this._controller.CreateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
            BadRequestObjectResult badRequestResult = (BadRequestObjectResult)result.Result;
            Assert.AreEqual("Product price must be greater than zero.", badRequestResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Never);
            this._mockProductClient.Verify(x => x.CreateProductAsync(It.IsAny<Product>()), Times.Never);
        }

        [TestMethod]
        public async Task CreateProductAsync_NegativeStock_ReturnsBadRequest()
        {
            ProductRequest request = new ProductRequest
            {
                Name = "Test Product",
                Price = 100.50m,
                Stock = -1
            };

            ActionResult<string> result = await this._controller.CreateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
            BadRequestObjectResult badRequestResult = (BadRequestObjectResult)result.Result;
            Assert.AreEqual("Product stock cannot be negative.", badRequestResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Never);
            this._mockProductClient.Verify(x => x.CreateProductAsync(It.IsAny<Product>()), Times.Never);
        }

        [TestMethod]
        public async Task CreateProductAsync_DuplicateProduct_ReturnsConflict()
        {
            ProductRequest request = new ProductRequest
            {
                Name = "Existing Product",
                Price = 100.50m,
                Stock = 25
            };

            Product existingProduct = new Product
            {
                Id = 1,
                Name = request.Name
            };

            this._mockProductClient.Setup(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns(existingProduct);

            ActionResult<string> result = await this._controller.CreateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult objectResult = (ObjectResult)result.Result;
            Assert.AreEqual(StatusCodes.Status409Conflict, objectResult.StatusCode);

            string expectedMessage = $"Ya se encuentra un registro {request.Name} en la base de datos.";
            Assert.AreEqual(expectedMessage, objectResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
            this._mockProductClient.Verify(x => x.CreateProductAsync(It.IsAny<Product>()), Times.Never);
        }

        [TestMethod]
        public async Task CreateProductAsync_ClientThrowsException_ReturnsInternalServerError()
        {
            ProductRequest request = new ProductRequest
            {
                Name = "Test Product",
                Price = 100.50m,
                Stock = 25
            };

            this._mockProductClient.Setup(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns((Product)null);

            this._mockProductClient.Setup(x => x.CreateProductAsync(It.IsAny<Product>()))
                .ThrowsAsync(new Exception("Database error"));

            ActionResult<string> result = await this._controller.CreateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult objectResult = (ObjectResult)result.Result;
            Assert.AreEqual(StatusCodes.Status500InternalServerError, objectResult.StatusCode);

            string actualMessage = objectResult.Value?.ToString();
            Assert.IsTrue(actualMessage?.Contains("Ha ocurrido un error no controlado en la aplicación"));
        }

        [TestMethod]
        public async Task UpdateProductAsync_ValidUpdate_ReturnsSuccess()
        {
            ProductRequest request = new ProductRequest
            {
                Id = 1,
                Name = "Updated Product",
                Price = 150.75m,
                Stock = 30
            };

            Product existingProduct = new Product
            {
                Id = 1,
                Name = "Original Product",
                Price = 100.50m,
                Stock = 25,
                CreationDate = DateTime.Now
            };

            string expectedSuccessMessage = "La actualización del registro Updated Product, se realizó correctamente.";

            this._mockProductClient.SetupSequence(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns(existingProduct)
                .Returns((Product)null);

            this._mockProductClient.Setup(x => x.UpdateProductAsync(It.IsAny<Product>()))
                .ReturnsAsync(existingProduct);

            ActionResult<string> result = await this._controller.UpdateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
            OkObjectResult okResult = (OkObjectResult)result.Result;
            Assert.AreEqual(expectedSuccessMessage, okResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Exactly(2));
            this._mockProductClient.Verify(x => x.UpdateProductAsync(It.IsAny<Product>()), Times.Once);

            Assert.AreEqual(request.Name, existingProduct.Name);
            Assert.AreEqual(request.Price, existingProduct.Price);
            Assert.AreEqual(request.Stock, existingProduct.Stock);
        }

        [TestMethod]
        public async Task UpdateProductAsync_ZeroId_ReturnsBadRequest()
        {
            ProductRequest request = new ProductRequest
            {
                Id = 0,
                Name = "Test Product",
                Price = 100.50m,
                Stock = 25
            };

            ActionResult<string> result = await this._controller.UpdateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
            BadRequestObjectResult badRequestResult = (BadRequestObjectResult)result.Result;
            Assert.AreEqual("Product ID is required for update operations.", badRequestResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Never);
            this._mockProductClient.Verify(x => x.UpdateProductAsync(It.IsAny<Product>()), Times.Never);
        }

        [TestMethod]
        public async Task UpdateProductAsync_ProductNotFound_ReturnsNotFound()
        {
            ProductRequest request = new ProductRequest
            {
                Id = 999,
                Name = "Non-existent Product",
                Price = 150.75m,
                Stock = 30
            };

            this._mockProductClient.Setup(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns((Product)null);

            ActionResult<string> result = await this._controller.UpdateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult objectResult = (ObjectResult)result.Result;
            Assert.AreEqual(StatusCodes.Status404NotFound, objectResult.StatusCode);

            string expectedMessage = $"El registro con identificador {request.Id} no se econtró en la base de datos";
            Assert.AreEqual(expectedMessage, objectResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
            this._mockProductClient.Verify(x => x.UpdateProductAsync(It.IsAny<Product>()), Times.Never);
        }

        [TestMethod]
        public async Task UpdateProductAsync_DuplicateName_ReturnsConflict()
        {
            ProductRequest request = new ProductRequest
            {
                Id = 1,
                Name = "Existing Product Name",
                Price = 150.75m,
                Stock = 30
            };

            Product currentProduct = new Product
            {
                Id = 1,
                Name = "Original Product",
                Price = 100.50m,
                Stock = 25,
                CreationDate = DateTime.Now
            };

            Product duplicateProduct = new Product
            {
                Id = 2,
                Name = "Existing Product Name"
            };

            this._mockProductClient.SetupSequence(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns(currentProduct)
                .Returns(duplicateProduct);

            ActionResult<string> result = await this._controller.UpdateProductAsync(request);

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult objectResult = (ObjectResult)result.Result;
            Assert.AreEqual(StatusCodes.Status409Conflict, objectResult.StatusCode);

            string expectedMessage = $"Ya se encuentra un registro {request.Name} en la base de datos.";
            Assert.AreEqual(expectedMessage, objectResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Exactly(2));
            this._mockProductClient.Verify(x => x.UpdateProductAsync(It.IsAny<Product>()), Times.Never);
        }

        [TestMethod]
        public async Task DeleteProductAsync_ValidId_ReturnsSuccess()
        {
            short productId = 1;

            Product existingProduct = new Product
            {
                Id = productId,
                Name = "Test Product",
                Price = 100.50m,
                Stock = 25,
                CreationDate = DateTime.Now
            };

            string expectedSuccessMessage = "El registro se ha eliminado correctamente.";

            this._mockProductClient.Setup(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns(existingProduct);

            this._mockProductClient.Setup(x => x.DeleteProductAsync(productId))
                .Returns(Task.CompletedTask);

            ActionResult<string> result = await this._controller.DeleteProductAsync(productId);

            Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
            OkObjectResult okResult = (OkObjectResult)result.Result;
            Assert.AreEqual(expectedSuccessMessage, okResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
            this._mockProductClient.Verify(x => x.DeleteProductAsync(productId), Times.Once);
        }

        [TestMethod]
        public async Task DeleteProductAsync_ZeroId_ReturnsBadRequest()
        {
            short productId = 0;

            ActionResult<string> result = await this._controller.DeleteProductAsync(productId);

            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
            BadRequestObjectResult badRequestResult = (BadRequestObjectResult)result.Result;
            Assert.AreEqual("Product ID must be greater than zero.", badRequestResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Never);
            this._mockProductClient.Verify(x => x.DeleteProductAsync(It.IsAny<short>()), Times.Never);
        }

        [TestMethod]
        public async Task DeleteProductAsync_NonExistentId_ReturnsNotFound()
        {
            short productId = 999;

            this._mockProductClient.Setup(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns((Product)null);

            ActionResult<string> result = await this._controller.DeleteProductAsync(productId);

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult objectResult = (ObjectResult)result.Result;
            Assert.AreEqual(StatusCodes.Status404NotFound, objectResult.StatusCode);

            string expectedMessage = $"El registro con identificador {productId} no se econtró en la base de datos";
            Assert.AreEqual(expectedMessage, objectResult.Value);

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
            this._mockProductClient.Verify(x => x.DeleteProductAsync(It.IsAny<short>()), Times.Never);
        }

        [TestMethod]
        public async Task DeleteProductAsync_ClientThrowsException_ReturnsInternalServerError()
        {
            short productId = 1;

            Product existingProduct = new Product
            {
                Id = productId,
                Name = "Test Product",
                Price = 100.50m,
                Stock = 25,
                CreationDate = DateTime.Now
            };

            this._mockProductClient.Setup(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()))
                .Returns(existingProduct);

            this._mockProductClient.Setup(x => x.DeleteProductAsync(productId))
                .ThrowsAsync(new Exception("Database error"));

            ActionResult<string> result = await this._controller.DeleteProductAsync(productId);

            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult objectResult = (ObjectResult)result.Result;
            Assert.AreEqual(StatusCodes.Status500InternalServerError, objectResult.StatusCode);

            string actualMessage = objectResult.Value?.ToString();
            Assert.IsTrue(actualMessage?.Contains("Ha ocurrido un error no controlado en la aplicación"));

            this._mockProductClient.Verify(x => x.GetProduct(It.IsAny<Expression<Func<Product, bool>>>()), Times.Once);
            this._mockProductClient.Verify(x => x.DeleteProductAsync(productId), Times.Once);
        }
    }
}