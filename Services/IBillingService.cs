using System.Collections.Generic;
using System.ServiceModel;
using BillingService.Models;

namespace BillingService.Services
{
    [ServiceContract]
    public interface IBillingService
    {
        [OperationContract]
        InvoiceDto CreateInvoice(string studentId, decimal amount, 
                                 string description, string dueDate, string semester);
        
        [OperationContract]
        InvoiceDto GetInvoice(int id);
        
        [OperationContract]
        List<InvoiceDto> GetInvoicesByStudent(string studentId);
        
        [OperationContract]
        List<InvoiceDto> GetAllInvoices();
        
        [OperationContract]
        InvoiceDto UpdateInvoiceStatus(int id, int status);
        
        [OperationContract]
        string ProcessPayment(int invoiceId, decimal amount);
        
        [OperationContract]
        string DeleteInvoice(int id);
        
        [OperationContract]
        decimal GetStudentBalance(string studentId);
    }

    public class InvoiceDto
    {
        public int Id { get; set; }
        public string StudentId { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string DueDate { get; set; }
        public string Status { get; set; }
        public string CreatedAt { get; set; }
        public string PaidAt { get; set; }
        public string Semester { get; set; }
    }
}