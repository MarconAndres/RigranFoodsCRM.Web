using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class QuoteFollowUp
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Quote Date is required")]
        public DateTime QuoteDate { get; set; }
        [Required(ErrorMessage = "Customer is required")]
        public int IdCustomer { get; set; }
        public int? IdCustomerContact { get; set; }
        [Required(ErrorMessage = "Product is required")]
        public int IdProduct { get; set; }
        public decimal? Tons { get; set; }
        public decimal? Price { get; set; }
        public int? IdIncoTerm { get; set; }
        public int? IdPort { get; set; }
        public decimal? FreightPrice { get; set; }
        [Required(ErrorMessage = "Quote Status is required")]
        public int IdQuoteStatus { get; set; }
        public string? Notes { get; set; } = string.Empty;
    }
}
