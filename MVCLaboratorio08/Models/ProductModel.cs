using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCLaboratorio08.Models
{
    public class ProductModel
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public string Description { get; set; }
        public DateTime DateExpiration { get; set; }
        public bool Enabled { get; set; }
    }
}