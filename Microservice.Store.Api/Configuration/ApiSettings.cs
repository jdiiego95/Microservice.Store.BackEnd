namespace Microservice.Store.Api.Configuration
{
    /// <summary>
    /// Configuration settings for external APIs
    /// </summary>
    public class ApiSettings
    {
        /// <summary>
        /// Configuration section name in appsettings.json
        /// </summary>
        public const string SectionName = "ApiSettings";

        /// <summary>
        /// Bancolombia API configuration
        /// </summary>
        public BancolombiaApiSettings BancolombiaApi { get; set; } = new();
    }

    /// <summary>
    /// Bancolombia API specific configuration
    /// </summary>
    public class BancolombiaApiSettings
    {
        /// <summary>
        /// Base URL for Bancolombia API
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// API endpoints configuration
        /// </summary>
        public BancolombiaEndpoints Endpoints { get; set; } = new();
    }

    /// <summary>
    /// Bancolombia API endpoints
    /// </summary>
    public class BancolombiaEndpoints
    {
        /// <summary>
        /// Account endpoint
        /// </summary>
        public string Account { get; set; } = string.Empty;

        /// <summary>
        /// Transaction History endpoint
        /// </summary>
        public string TransactionHistory { get; set; } = string.Empty;
    }
}