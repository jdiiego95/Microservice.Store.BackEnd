namespace Microservice.Store.Api.Entities.Domain
{

    /// <summary>
    /// Response model from Bancolombia API transaction
    /// </summary>
    public class TransactionHistoryResponse
    {
        /// <summary>
        /// Transaction identifier
        /// </summary>
        public int TransactionId { get; set; }

        /// <summary>
        /// Source account identifier
        /// </summary>
        public int FromAccountId { get; set; }

        /// <summary>
        /// Source account customer name
        /// </summary>
        public string FromAccountCustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Destination account identifier
        /// </summary>
        public int ToAccountId { get; set; }

        /// <summary>
        /// Destination account customer name
        /// </summary>
        public string ToAccountCustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Transaction type
        /// </summary>
        public string TransactionType { get; set; } = string.Empty;

        /// <summary>
        /// Transaction amount
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Transaction date
        /// </summary>
        public DateTime TransactionDate { get; set; }
    }
}
