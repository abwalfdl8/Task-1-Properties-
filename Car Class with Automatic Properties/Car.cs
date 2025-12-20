using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Class_with_Automatic_Properties
{
    internal class Car
    {
        public string Make { get; set; } = "";
        public string Model { get; set; } = "";
        public int Year { get; set; }
        public double Mileage { get; private set; }
        public int Age 
        {
            get
            {
                return DateTime.Now.Year - this.Year;
            }
        }

        public bool Drive(double distance)
        {
            if (distance < 0)
            {
                return false;
            }
            else
            {
                this.Mileage += distance;
                return true;
            }

        }

      

    }
}
