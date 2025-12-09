using System;
using System.Collections.Generic;
using System.Linq;
using BillingService.Data;
using BillingService.Models;

namespace BillingService.Services
{
    public class BillingServiceImpl : IBillingService
    {
        private readonly BillingDbContext _context;

        public BillingServiceImpl(BillingDbContext context)
        {
            _context = context;
        }

        public InvoiceDto CreateInvoice(string studentId, decimal amount, 
                                       string description, string dueDate, string semester)
        {
            var invoice = new Invoice
            {
                StudentId = studentId,
                InvoiceNumber = $"INV-{DateTime.UtcNow.Ticks}",
                Amount = amount,
                Description = description,
                DueDate = DateTime.Parse(dueDate),
                Status = InvoiceStatus.Pending,
                Semester = semester
            };

            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            return MapToDto(invoice);
        }

        public InvoiceDto GetInvoice(int id)
        {
            var invoice = _context.Invoices.Find(id);
            return invoice != null ? MapToDto(invoice) : null;
        }

        public List<InvoiceDto> GetInvoicesByStudent(string studentId)
        {
            return _context.Invoices
                .Where(i => i.StudentId == studentId)
                .Select(i => MapToDto(i))
                .ToList();
        }

        public List<InvoiceDto> GetAllInvoices()
        {
            return _context.Invoices
                .Select(i => MapToDto(i))
                .ToList();
        }

        public InvoiceDto UpdateInvoiceStatus(int id, int status)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice == null) return null;

            invoice.Status = (InvoiceStatus)status;
            _context.SaveChanges();

            return MapToDto(invoice);
        }

        public string ProcessPayment(int invoiceId, decimal amount)
        {
            var invoice = _context.Invoices.Find(invoiceId);
            if (invoice == null)
                return "Invoice not found";

            if (invoice.Status == InvoiceStatus.Paid)
                return "Invoice already paid";

            if (amount < invoice.Amount)
                return "Insufficient payment amount";

            invoice.Status = InvoiceStatus.Paid;
            invoice.PaidAt = DateTime.UtcNow;
            _context.SaveChanges();

            return $"Payment processed successfully. Invoice {invoice.InvoiceNumber} marked as paid.";
        }

        public string DeleteInvoice(int id)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice == null)
                return "Invoice not found";

            _context.Invoices.Remove(invoice);
            _context.SaveChanges();

            return "Invoice deleted successfully";
        }

        public decimal GetStudentBalance(string studentId)
        {
            return _context.Invoices
                .Where(i => i.StudentId == studentId && i.Status == InvoiceStatus.Pending)
                .Sum(i => i.Amount);
        }

        private InvoiceDto MapToDto(Invoice invoice)
        {
            return new InvoiceDto
            {
                Id = invoice.Id,
                StudentId = invoice.StudentId,
                InvoiceNumber = invoice.InvoiceNumber,
                Amount = invoice.Amount,
                Description = invoice.Description,
                DueDate = invoice.DueDate.ToString("yyyy-MM-dd"),
                Status = invoice.Status.ToString(),
                CreatedAt = invoice.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                PaidAt = invoice.PaidAt?.ToString("yyyy-MM-dd HH:mm:ss"),
                Semester = invoice.Semester
            };
        }
    }
}