using System;
using System.ComponentModel.DataAnnotations;

namespace BusinessObjects.DTOs
{
    // DTO hien thi trong bang danh sach vi
    public class WalletUserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
    }

    // DTO cho request nap/rut tien
    public class AdjustBalanceDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [Range(1000, 1000000000, ErrorMessage = "Amount must be at least 1,000 VND")]
        public decimal Amount { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }

    // DTO tra ve so du cho navbar
    public class WalletBalanceDto
    {
        public decimal Balance { get; set; }
    }

    // DTO hien thi giao dich ví
    public class TransactionDto
    {
        public int Id { get; set; }
        public int WalletId { get; set; }
        public int? JobId { get; set; }
        public string? JobTitle { get; set; }
        public int Type { get; set; }
        public string TypeName { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // DTO filter transaction
    public class FilterTransactionDto
    {
        public int? Type { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
