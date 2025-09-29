namespace Microservice.Store.Api.Entities.Domain
{
    /// <summary>
    /// Request model for creating a transaction in Bancolombia API
    /// </summary>
    public class TransactionHistoryRequest
    {
        /// <summary>
        /// Transaction history identifier (always 0 for new transactions)
        /// </summary>
        public int TransactionHistoryId { get; set; } = 0;

        /// <summary>
        /// Source account identifier
        /// </summary>
        public int FromAccountId { get; set; }

        /// <summary>
        /// Destination account identifier (always 11)
        /// </summary>
        public int ToAccountId { get; set; } = 11;

        /// <summary>
        /// Transaction type (always "TRF")
        /// </summary>
        public string TransactionType { get; set; } = "TRF";

        /// <summary>
        /// Transaction amount
        /// </summary>
        public decimal Amount { get; set; }
    }
}
