using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using Shop4u.Models;

namespace Shop4u.Models
{
    public class shopInitializer : DropCreateDatabaseIfModelChanges<shopContext>
    {
        protected override void Seed(shopContext context)
        {
            var products = new List<product>
            {
                new product {
                    Name = "Sample Product 1",
                    Description = "This is a great product description.",
                    Price = 150.00m,
                    Quantity = 10,
                    ImagePath = "~/Content/Images/sample1.jpg"
                },
                new product {
                    Name = "Sample Product 2",
                    Description = "High quality item for your shop.",
                    Price = 299.99m,
                    Quantity = 5,
                    ImagePath = "~/Content/Images/sample2.jpg"
                },
                new product {
                    Name = "Sample Product 3",
                    Description = "Latest model with advanced features.",
                    Price = 45.00m,
                    Quantity = 25,
                    ImagePath = "~/Content/Images/sample3.jpg"
                }
            };

            products.ForEach(p => context.products.Add(p));
            context.SaveChanges();

            base.Seed(context);
        }
    }
}