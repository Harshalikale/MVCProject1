using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Productcrud.Models
{
    public class ProductModel
    {
        [Required(ErrorMessage = "Product Id is Required")]
        public int ProdId { get; set; }

        [Required(ErrorMessage = "Product Name is Required")]
        public string Prodname { get; set; }

        [Required]
        [Range(10, 3000)]
       public decimal Price { get; set; }

        public int Rating { get; set; }

        [Required(ErrorMessage = "Manifacturing Place is Required")]
        public string Mfplace { get; set; }

        [Required(ErrorMessage = "Manifacturing Date is Required")]
        [DataType(DataType.Date)]
        public DateTime MFDate { get; set; }




    }
}