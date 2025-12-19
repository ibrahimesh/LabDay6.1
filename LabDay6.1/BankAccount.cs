using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabDay6._1
{
    internal class BankAccount
    {
        public BankAccount(string accountNumber, double? balance)
        {
            AccountNumber = accountNumber;
            Balance = balance;
        }
        public string AccountNumber { get; set; }
        public double? Balance { get; set; }
    }
}
