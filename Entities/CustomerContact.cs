using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class CustomerContact
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "The Customer field is required.")]
        public int? IdCustomer { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string? RolePosition {  get; set; }

        [Required(ErrorMessage = "Email is required.")]
        public string Email {  get; set; }
        public string? PhoneNumber { get; set; }

    }
}
