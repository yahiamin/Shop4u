using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shop4u.Models
{
    public class product
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; }  
    }
}