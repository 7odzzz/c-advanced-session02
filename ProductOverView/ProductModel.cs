using System;
using System.Collections.Generic;
using System.Text;

namespace Lec2_AdvC__Solution.ProductOverView
{
    internal class ProductModel
    {
        #region Prop

        public string Name { get; set; } = default!;
        public int Id { get; set; }
        public string Category { get; set; } = default!;
        public int Stock { get; set; }
        public double Price { get; set; }


        #endregion


        public override string ToString()
        {
            return $"Product Name: {Name} --- Product Id: {Id} --- Product Category: {Category} --- Product Stock: {Stock} --- Product Price: {Price} $"; 
        }








    }
}
