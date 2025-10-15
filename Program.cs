namespace LSPISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            INotifier emailNotifier = new EmailNotifier();
            ILogger consoleLogger = new ConsoleLogger();
            IPaymentMethod creditCardPayment = new CreditCardPayment();
            IPaymentMethod paypalPayment = new PaypalPayment();
            PaymentService paymentService1 = new PaymentService(emailNotifier, consoleLogger, creditCardPayment);
            paymentService1.ProcessPayment(100.00m);
            PaymentService paymentService2 = new PaymentService(emailNotifier, consoleLogger, paypalPayment);
            paymentService2.ProcessPayment(200.00m);
        }
    }
}
