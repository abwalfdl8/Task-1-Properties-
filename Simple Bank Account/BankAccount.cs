using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Bank_Account
{
    internal class BankAccount
    {
        public BankAccount(int accountNumber)
        {
           AccountNumber = accountNumber;
        }

        public int AccountNumber { get; private set; }
        public string HolderName { get; set; } = "";
        public double Balance { get; private set; }


        public bool Deposite(double Amount)
        {
            if(Amount > 0)
            {
                this.Balance += Amount;
                return true;
            }

            return false;
        }

        public bool Withdraw(double Amount)
        {
            if(Balance >0 && Amount > 0 &&  Balance>= Amount )
            {
                this.Balance -= Amount;
                return true;
            }

            return false;
        }






    }
}
