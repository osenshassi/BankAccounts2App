using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccounts2App
{
    public class SavingAccount : BankAccount
    {
        
        public decimal InterestRate { get; set; }

        public SavingAccount(string owner, decimal interestRate) : base(owner + " (" + interestRate + "%)")
        {
            this.InterestRate = interestRate;

        }

        public override string Deposit(decimal amount)
        {

            if (amount <= 0)
                return "You can not deposit $" + amount;

            if (amount > 2000)
                return "Deposit Limit Reached";

            decimal interestRate = (InterestRate / 100) * amount;

            Balance += amount + interestRate;

            return "Deposit completed successfully.";
        }



    }
}
