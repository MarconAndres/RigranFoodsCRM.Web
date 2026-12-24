using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class CustomerProductProfile
    {
        //public int ID { get; set; }
        [Required(ErrorMessage = "Customer is required")]
        public int? IdCustomer { get; set; }

        [Required(ErrorMessage = "Product is required")]
        public int? IdProductMaster { get; set; }
        public decimal? AnnualVolume { get; set; }
        public int? IdPreferredPackaging { get; set; }
        public int? IdPurchaseFrequency { get; set; }
        public int? IdPriceSensitivity { get; set; }
        public string? AlternativeOrigin { get; set; }
        public int? IdQualityStandart { get; set; }
        public string? Notes {  get; set; }

    }
}
