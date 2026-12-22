using System;
using System.Collections.Generic;
using System.Text;

namespace Lec2_AdvC__Solution.ProductOverView
{
    internal class ProductCatalog
    {
       public static List<ProductModel> productModelsList = new()
         {   
            new ProductModel { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
            new ProductModel { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
            new ProductModel { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
            new ProductModel { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
            new ProductModel { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
            new ProductModel { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
            new ProductModel { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
            new ProductModel { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
            new ProductModel { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
            new ProductModel { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
        };
    }
}
