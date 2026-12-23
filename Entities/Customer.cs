using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Customer
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "The Name field is required.")]
        public string Name { get; set; }
        public int? IdBusinessSector { get; set; }
        public string? RegisteredName { get; set; }
        public string? Address { get; set; }

        [Required(ErrorMessage = "The Email field is required.")]
        public string Email { get; set; }
        public string? VAT { get; set; }

        [Required(ErrorMessage = "The Country field is required.")]
        public int? IdCountry { get; set; }

        [Required(ErrorMessage = "The Phone Number field is required.")]
        public string PhoneNumber { get; set; }
        public string? BIO { get; set; }
        public string? EORI { get; set; }
        public bool Active { get; set; } = true;
    }
}
