using Contracts.Domains;
using Order.Domain.Enums;

namespace Order.Domain.Entities
{
    public class Transaction : EntityAuditBase<int>
    {
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
        public PaymentMethod PaymentMethod { get; set; } 
        public string ProviderTransactionId { get; set; } = string.Empty;
        public DateTime? PaidAt { get; set; }
        public Invoice Invoice { get; set; } = null!;
        public Receipt? Receipt { get; set; }
    }
}
