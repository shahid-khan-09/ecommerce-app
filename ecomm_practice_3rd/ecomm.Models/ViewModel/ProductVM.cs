using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace ecomm.Models.ViewModel
{
    public class ProductVM
    {
        public IEnumerable<SelectListItem> CategoryList { get; set; }  // to show categories in dropdownList
        public IEnumerable<SelectListItem> CoverTypeList { get; set; }  // to show covertypes in dropdownList
        public Product Product { get; set; }  //1stProduct=model | 2ndProduct= property__ is container that holds value like product.title
    }
}
