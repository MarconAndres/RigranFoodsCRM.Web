using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public class ProductSpecifications
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Please Select a Product Type.")]
        public int? IdProductMaster { get; set; }
        [Required(ErrorMessage = "Size is required.")]
        public string? Size { get; set; }
        public string? Moisture { get; set; }
        public string? SplitAndBroken { get; set; }
        public string? Foreignmatter { get; set; }
        [Required(ErrorMessage = "Total Damage is required.")]
        public string TotalDamage { get; set; }
        public string? Purity { get; set; }
        public string? AddSpecs { get; set; }
    }
}
