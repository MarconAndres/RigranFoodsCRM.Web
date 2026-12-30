using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class CustomerContactFollowUpHistory
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Customer Contact Follow Up field is required.")]
        public int IdCustomerContactFollowUp { get; set; }
        [Required(ErrorMessage = "Customer field is required.")]
        public int Idcustomer { get; set; }
        public int? IdCustomerContact { get; set; }
        [Required(ErrorMessage = "Contact Type field is required.")]
        public int IdContactType { get; set; }
        [Required(ErrorMessage = "Contact Date field is required.")]
        public DateTime ContactDate { get; set; }
        public string? Notes { get; set; }

        [Required(ErrorMessage = "Audit Action field is required.")]
        public string AuditAction { get; set; }
        [Required(ErrorMessage = "Audit Date field is required.")]
        public DateTime AuditDateUtc { get; set; }
        public string? AuditUser { get; set; }
    }
}
