using Lec2_AdvC__Solution.ProductOverView;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec3_AdvC__Solution
{
    internal class Helper
    {
        public static void PrintList<T>(string listName , List<T> list )
        {
            if (list is null || listName is null) return;

            Console.WriteLine($"List Name: --- {listName }--- \n");

            Console.WriteLine( $"{string.Join("\n\n" , list) } ");
        }
        
        public static void PrintReport(List<ProductModel> products, Action<ProductModel> action)
        {
            foreach (ProductModel product in products)
            {
                action(product);
                Console.WriteLine();
            }


        }

        public static List<ProductModel> FilterProduct(List<ProductModel> products, Func<ProductModel, bool> selectorDelegate)
        {

            if (products is null || selectorDelegate is null) return null!;

            List<ProductModel> values = new();

            foreach (ProductModel product in products)
            {
                if (selectorDelegate.Invoke(product))
                    values.Add(product);
            }
            return values; // return list filteration searched
        }


        public static List<T> TransformProduct<T>(List<ProductModel> products, Func<ProductModel, T> selectorDelegate)
        {
            List<T> result = new();

            foreach (ProductModel product in products) 
               result.Add(selectorDelegate(product));

            return result; // return list transformed to string

        }

        public static  List<ProductModel> FilterProductLowStock(List<ProductModel> products , Predicate<ProductModel> predicate)
        {

            List<ProductModel> values = new(); // Amna3 el null ref exception

            foreach (ProductModel product in products)
                if (predicate(product))
                    values.Add(product);

            return values; // return list of low stock 
        
        
        }





        public static void Seperator() => 
            Console.WriteLine("\n\n===================================================================================\n\n");

    }
}
