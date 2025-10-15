using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class PaypalPayment: IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            // Code to process PayPal payment
            Console.WriteLine($"Processed PayPal payment of {amount}");
        }
    }
}
