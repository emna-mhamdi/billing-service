using System;
using System.ComponentModel.DataAnnotations;

namespace BillingService.Models
{
    public class Invoice
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string StudentId { get; set; }
        
        [Required]
        public string InvoiceNumber { get; set; }
        
        public decimal Amount { get; set; }
        
        public string Description { get; set; }
        
        public DateTime DueDate { get; set; }
        
        public InvoiceStatus Status { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? PaidAt { get; set; }
        
        public string Semester { get; set; }
    }

    public enum InvoiceStatus
    {
        Pending,
        Paid,
        Overdue,
        Cancelled
    }
}