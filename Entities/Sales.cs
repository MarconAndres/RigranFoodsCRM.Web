using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Sales
    {
        public int ID {  get; set; }

        [Required(ErrorMessage = "Customer is required.")]
        public int? IdCustomer { get; set; }
        [Required(ErrorMessage = "Product is required.")]
        public int? IdProduct { get; set; }

        public int? IdProductSpecifications { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public int? IdStatus { get; set; }

        [Required(ErrorMessage = "Contract Date is required.")]
        public DateTime? ContractDate { get; set; }
        public string? Shipper {  get; set; }
        public string? Seller { get; set; }

        [Required(ErrorMessage = "Crop Year is required.")]
        public string CropYear { get; set; }
        [Required(ErrorMessage = "Quantity is required.")]
        public decimal? Quantity { get; set; }
        [Required(ErrorMessage = "Price per Ton is required.")]
        public decimal? PricePerTon { get; set; }
        [Required(ErrorMessage = "Currency is required.")]
        public int? IdCurrency { get; set; }
        [Required(ErrorMessage = "Inco Term is required.")]
        public int? IdIncoTerm { get; set; }
        [Required(ErrorMessage = "Method of Payment is required.")]
        public int? IdMethodOfPayment { get; set; }
        public int? IdPortOfLoading { get; set; }
        public int? IdPortOfDestination { get; set; }
        public decimal? BrokerComissionPc { get; set; }

    }
}
