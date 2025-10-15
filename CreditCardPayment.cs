using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class CreditCardPayment: IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            // Code to process credit card payment
            Console.WriteLine($"Processed credit card payment of {amount}");
        }
    }
}
