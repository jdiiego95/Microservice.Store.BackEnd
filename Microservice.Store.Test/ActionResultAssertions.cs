using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Microservice.Store.Test
{
    /// <summary>
    /// Utility class for asserting ActionResult responses in tests.
    /// </summary>
    public static class ActionResultAssertions
    {
        /// <summary>
        /// Validates that the ActionResult represents a successful response (200 OK).
        /// </summary>
        /// <typeparam name="T">The type of the result value.</typeparam>
        /// <param name="result">The ActionResult to validate.</param>
        /// <returns>The OkObjectResult for further assertions if needed.</returns>
        public static OkObjectResult ValidateSuccess<T>(ActionResult<T> result)
        {
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
            OkObjectResult okResult = result.Result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(StatusCodes.Status200OK, okResult.StatusCode);
            T returnValue = (T)okResult.Value;
            Assert.IsNotNull(returnValue);
            return okResult;
        }

        /// <summary>
        /// Validates that the ActionResult represents a bad request (400).
        /// </summary>
        /// <typeparam name="T">The type of the result value.</typeparam>
        /// <param name="result">The ActionResult to validate.</param>
        /// <param name="expectedStartWithMessage">The expected start of the error message.</param>
        public static void ValidateBadRequest<T>(ActionResult<T> result, string expectedStartWithMessage)
        {
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(BadRequestObjectResult));
            BadRequestObjectResult badRequestResult = result.Result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
            string errorMessage = badRequestResult.Value as string;
            Assert.IsNotNull(errorMessage);
            Assert.IsTrue(errorMessage.StartsWith(expectedStartWithMessage));
        }

        /// <summary>
        /// Validates that the ActionResult represents a bad request with a specific status code.
        /// </summary>
        /// <typeparam name="T">The type of the result value.</typeparam>
        /// <param name="result">The ActionResult to validate.</param>
        /// <param name="expectedStartWithMessage">The expected start of the error message.</param>
        /// <param name="expectedStatusCode">The expected HTTP status code.</param>
        public static void ValidateBadRequest<T>(ActionResult<T> result, string expectedStartWithMessage, int expectedStatusCode)
        {
            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Result, typeof(ObjectResult));
            ObjectResult errorResult = result.Result as ObjectResult;
            Assert.IsNotNull(errorResult);
            Assert.AreEqual(expectedStatusCode, errorResult.StatusCode);
            string errorMessage = errorResult.Value as string;
            Assert.IsNotNull(errorMessage);
            Assert.IsTrue(errorMessage.StartsWith(expectedStartWithMessage));
        }
    }
}