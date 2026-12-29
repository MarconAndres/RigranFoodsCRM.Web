using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Entities              
{
    public class Shipments
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "The Sale ID is required.")]
        public int? IdSales { get; set; }
        [Required(ErrorMessage = "The Shipment Status is required.")]
        public int? IdShipmentStatus { get; set; }
        [Required(ErrorMessage = "The Booking Number is required.")]
        public string BookingNumber { get; set; }
        public string? ContainerNumber { get; set; }
        public int? IdContainerType { get; set; }

        [Required(ErrorMessage = "The Shipping Line is required.")]
        public string ShippingLine {  get; set; }
        [Required(ErrorMessage = "The Port of Loading is required.")]
        public int? IdPortOfLoading { get; set; }
        [Required(ErrorMessage = "The Port of Destination is required.")]
        public int? IdPortOfDestination { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ETD { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ATD { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ETA { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ATA { get; set; }

        public string? FreeDays { get; set; }
        public Boolean BLApproved { get; set; }
        public string? DHLNumber { get; set; }
        public Boolean HasClaim { get; set; }
        public string? ClaimNotes { get; set; }
        public string? Notes { get; set; }

    }
}
