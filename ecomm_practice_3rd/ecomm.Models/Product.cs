using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ecomm.Models
{
    public class Product
    {
        public int Id{ get; set; }
        [Required]
        public string Title{ get; set; }
        [Required]
        public string  Description{ get; set; }
        [Required]
        public string ISBN{ get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        [Range(1,1000)]
        public double ListPrice{ get; set; }   //Price tag outside the box.
        [Required]
        [Range(1, 1000)]
        public double Price { get; set; } //Rs.600/-  |  Selling Price
        [Required]
        [Range(1, 1000)]
        public double Price50 { get; set; }// Rs.550/-   | Discount price applied when the order is between 50 & 99.
        [Required]
        [Range(1, 1000)]
        public double Price100{ get; set; }  // Rs.500/-  | Discount price applied when the order is above 100

        public string ImageUrl{ get; set; }
        [Required]
        [Display(Name ="Category")]
        public int CategoryId{ get; set; }    //Foreign key applied..  | Category =ModelName.._..Id = Primary key
        public Category Category { get; set; }    //1st Category= ModelName  | 2nd Category= Reference of Category in Product class
        [Required]
        [Display(Name ="CoverType")]
        public int CoverTypeId{ get; set; }       //same_____ as _____above.
        public CoverType CoverType { get; set; }

    }
}
