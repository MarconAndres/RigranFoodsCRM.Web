using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class QuoteFollowUpHistory
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "The Quote Follow Up field is required.")]
        public int IdQuoteFollowUp { get; set; }
        [Required(ErrorMessage = "The Quote Date field is required.")]
        public DateTime QuoteDate { get; set; }
        [Required(ErrorMessage = "The Customer field is required.")]
        public int IdCustomer { get; set; }
        public int? IdCustomerContact { get; set; }
        [Required(ErrorMessage = "The Product field is required.")]
        public int IdProduct { get; set; }
        public decimal? Tons { get; set; }
        public decimal? Price { get; set; }
        public int? IdIncoTerm { get; set; }
        public int? IdPort { get; set; }
        public decimal? FreightPrice { get; set; }
        [Required(ErrorMessage = "The Quote Status field is required.")]
        public int IdquoteStatus { get; set; }
        public string? Notes { get; set; }
    }
}
