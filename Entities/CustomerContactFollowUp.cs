using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class CustomerContactFollowUp
    {
        public int ID { get; set; }

        [Required (ErrorMessage = "Customer is required")]
        public int IdCustomer { get; set; }
        public int? IdCustomerContact { get; set; }

        [Required(ErrorMessage = "Contact Type is required")]
        public int IdContactType { get; set; }

        [Required(ErrorMessage = "Contact Date is required")]
        public DateTime ContactDate { get; set; }
        public string? Notes { get; set; }

    }
}
