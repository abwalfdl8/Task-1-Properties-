using System.Collections.Specialized;

namespace Car_Class_with_Automatic_Properties
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Car C1 = new Car();

            C1.Mileage = 100;
            C1.Drive(-50);

            Console.WriteLine(C1.Mileage);

            C1.Year = 2002;
            Console.WriteLine(C1.CalculateCarAge(C1.Year));


        }
    }
}
