using System;

namespace BusinessObjects.DTOs
{
    public class AdminPaymentDto
    {
        public int Id { get; set; }
        public string TransactionCode { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
    }
}
