using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace FarmBridge.Models
{
    public class BulkOrder
    {
        [Key]
        public int OrderId { get; set; }

        public int CropId { get; set; }
        public virtual Crop Crop { get; set; }

        [Required]
        [Display(Name = "Buyer / Apartment / Restaurant Name")]
        public string BuyerName { get; set; }

        [Required]
        [Display(Name = "Buyer Phone")]
        public string BuyerPhone { get; set; }

        [Required]
        [Range(1, 50000)]
        [Display(Name = "Order Quantity (kg)")]
        public int OrderQuantityKg { get; set; }

        [Display(Name = "Total Amount (₹)")]
        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Confirmed";
    }
}