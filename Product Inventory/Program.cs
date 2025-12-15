namespace Product_Inventory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Proudct P1 = new Proudct();
            P1.Price = 500;
            Console.WriteLine(P1.Price);

            P1.StockQuantity = 10;
            Console.WriteLine(P1.StockQuantity);
            //Console.WriteLine(P1.IsAvailable);
            P1.UpdateStock(5);
            Console.WriteLine(P1.StockQuantity);

        }



    }
}
