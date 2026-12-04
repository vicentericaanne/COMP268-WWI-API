using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoWebAPI.Models
{
    [Table("Invoices", Schema = "Sales")]
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        public int CustomerId { get; set; }

        public int? OrderId { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string? ReturnedDeliveryData { get; set; }

        public DateTime? ConfirmedDeliveryTime { get; set; }

        public string? ConfirmedReceivedBy { get; set; }
    }
}