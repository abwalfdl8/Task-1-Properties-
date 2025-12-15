namespace Simple_Bank_Account
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount Account1 = new BankAccount(1);

            Account1.HolderName = "Ahmed";
            Console.WriteLine($"Account_HolderName :{Account1.HolderName}");

            if(Account1.Deposite(5000))
            {
                Console.WriteLine("\nTransaction Done Successfully .\n");
                Console.WriteLine($"Your New Balance Is : {Account1.Balance}");
            }
            else
            {
                Console.WriteLine("\nTransaction Failed ,You Try To Deposite Negitive Or Zero Value !\n");
            }
            if (Account1.Withdraw(2000))
            {
                Console.WriteLine("\nTransaction Done Successfully .\n");
                Console.WriteLine($"Your New Balance Is : {Account1.Balance}");
            }
            else
            {
                Console.WriteLine("\nTransaction Failed ,You Try To Withdraw Negitive Or Zero Value Or Balance Not Enough!\n");

            }


        }
    }
}
