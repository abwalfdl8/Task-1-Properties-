using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product_Inventory
{
    internal class Proudct
    {
        private double _price ;
        private double _quantity ;
        private bool _isAvailable;
      

        public string Name { get; set; } = "";
        public bool IsAvailable
        {
            get
            {
                if (_quantity > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
      

        }
        public double Price
        {
            get
            {
                return _price ;
            }
            set
            {
               if(value > 0)
                {
                   _price = value;
                }
                else
                {
                    Console.WriteLine("Price Can not Be Zero Or Negitive ");
                }
            }

        }
        public double  StockQuantity 
        { 
           get
            {
                return _quantity;
            }

           set
            {
                if(value >= 0)
                {
                    _quantity = value;
                }
                else
                {
                    Console.WriteLine("Quntaty Can not Be Negitive value ");
                }
            }
        }

        public void UpdateStock (int amount)
        {

            double newQuantity = amount + StockQuantity;

            if(newQuantity < 0)
            {
                Console.WriteLine("Stock Can not Be Negitive");
                
            }

            _quantity = newQuantity;

        }







    }
}
