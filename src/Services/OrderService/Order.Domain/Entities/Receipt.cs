using Contracts.Domains;

namespace Order.Domain.Entities
{
    public class Receipt : EntityAuditBase<int>
    {
        public int TransactionId { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public Transaction Transaction { get; set; } = null!;
    }
}
