using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace FarmBridge.Models
{
    public class Crop
    {
        [Key]
        public int CropId { get; set; }

        [Required]
        [Display(Name = "Farmer Name")]
        public string FarmerName { get; set; }

        [Required]
        [Display(Name = "Crop Name")]
        public string CropName { get; set; }

        [Required]
        public string Category { get; set; } 

        [Required]
        [Display(Name = "Village / District")]
        public string Location { get; set; }

        [Required]
        [Range(0, 100000)]
        [Display(Name = "Available Quantity (kg)")]
        public int AvailableQuantityKg { get; set; }

        [Required]
        [Range(1, 10000)]
        [Display(Name = "Price per kg (₹)")]
        public decimal PricePerKg { get; set; }

        [Required]
        [Display(Name = "Farmer Phone")]
        public string FarmerPhone { get; set; }
    }
}