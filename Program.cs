using Lec2_AdvC__Solution.ProductOverView;
using Lec3_AdvC__Solution;
using System.Collections;
using System.Drawing;
using System.Runtime;
using System.Xml.Linq;

namespace Lec2_AdvC__Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 01

            //Func <ProductModel, bool> factory = null!;
            //SearchProduct.FilterProduct(null, factory); // Logic tmm


            #region 1.

            Func<ProductModel, bool> factory01 =
                (modelObj01) =>
                {
                    if (modelObj01.Category == "Electronics") return true;
                    return false;
                };

            List<ProductModel> result01 = Helper.FilterProduct(ProductCatalog.productModelsList, factory01);

            Helper.PrintList(" Electronics ", result01);

            #endregion



            Helper.Seperator();

            #region 2.

            Func<ProductModel, bool> factory02 =
                  (modelobj02) =>
                  {
                      if (modelobj02.Price < 50) return true;
                      return false;
                  };
            List<ProductModel> result02 = Helper.FilterProduct(ProductCatalog.productModelsList, factory02);

            Helper.PrintList(" under 50 $ ", result02);

            #endregion



            Helper.Seperator();

            
            #region 3.

            Func<ProductModel, bool> factory03 =
                (modelObj03) =>
                {
                    if (modelObj03.Stock > 0) return true;
                    return false;
                };
            List<ProductModel> result03 = Helper.FilterProduct(ProductCatalog.productModelsList, factory03);

            Helper.PrintList<ProductModel>(" In Stock ", result03);

            #endregion

            Helper.Seperator();



            #region 4.

            Func<ProductModel, bool> factory04 =
                (modelObj04) =>
                {
                    if (modelObj04.Category == "Clothing")
                    {
                        if (modelObj04.Price < 100)
                            return true;
                    }
                    return false;
                };

            List<ProductModel> result04 = Helper.FilterProduct(ProductCatalog.productModelsList, factory04);
            Helper.PrintList(" Clothes Under 100 $ ", result04);

            #endregion



            Helper.Seperator();





            #endregion



            #region Task 03


            #region 3.1

            ////Short Report: Print each product as Name - Price

            Console.WriteLine(" --- Short Report ---  \n");
            Action<ProductModel> shortReport = (shortReportObj) => Console.WriteLine($" Product Name: {shortReportObj.Name} - Price:  ( ${shortReportObj.Price} ) \n");

            Helper.PrintReport(ProductCatalog.productModelsList, shortReport);

            Helper.Seperator();

            //First Approach

            Helper.PrintList(" --- Detailed Report ---", ProductCatalog.productModelsList);

            //Second Approach(needed)
            Console.WriteLine(" --- Detailed Report ---  \n");
            Action<ProductModel> detailedReport = (detailedReportObj) => Console.WriteLine($"Product Name: {detailedReportObj.Name} --- Product Id: {detailedReportObj.Id} --- Product Category: {detailedReportObj.Category} --- Product Stock: {detailedReportObj.Stock} --- Product Price: {detailedReportObj.Price} $");
            Helper.PrintReport(ProductCatalog.productModelsList, detailedReport);

            #endregion


            Helper.Seperator();


            #region 3.2


            #region Scenario 3

            Func<ProductModel, string> transformProduct =
                (transformProductObj) =>
                {
                    if (transformProductObj is null) return null!;

                    // I dont know does this acehive the req or not

                    //transformProductObj.Id.ToString();
                    //transformProductObj.Price.ToString();
                    //transformProductObj.Stock.ToString();

                    return $" Product Name: {transformProductObj.Name.ToString()} - Price:  ( ${transformProductObj.Price.ToString()} ) \n";

                };

            List<string> product = Helper.TransformProduct(ProductCatalog.productModelsList, transformProduct);

            Helper.PrintList(" Summary List ", product);

            #endregion


            Helper.Seperator();


            #region Scenario 4

            Func<ProductModel, string> priceTransformation =

                (priceTransformationObj) =>
                {
                    string priceLabel;

                    if (priceTransformationObj is null) return "";

                    if (priceTransformationObj.Price > 100) priceLabel = "Expensive!";
                    else priceLabel = "Affordable";

                    return $" Name: {priceTransformationObj.Name} -- {priceLabel}";
                };

            List<string> resultString = Helper.TransformProduct(ProductCatalog.productModelsList, priceTransformation);
            Helper.PrintList(" Price Labels ", resultString);


            #endregion

            Helper.Seperator();






            #endregion


            #region 3.3

            Predicate<ProductModel> predicateAlert =
                
                (predicateAlertObj) =>
                {
                    if (predicateAlertObj is null) return false;
                    
                    if (predicateAlertObj.Stock < 20)
                    { 
                        Console.WriteLine($"[LOW STOCK] {predicateAlertObj.Name} -- Only {predicateAlertObj.Stock} Left!! ");
                        return true;
                    }
                    return false;
                };

            Console.WriteLine(" --- Low-Stock Alert --- ");
            Helper.FilterProductLowStock(ProductCatalog.productModelsList, predicateAlert);

            #endregion



            #endregion





        }
    }
}
