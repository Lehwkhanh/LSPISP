using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class PaymentService
    {
        private readonly INotifier _notifier;
       private readonly ILogger _logger;
        private readonly IPaymentMethod _paymentMethod;

        public PaymentService(INotifier notifier, ILogger logger, IPaymentMethod paymentMethod)
        {
            _notifier = notifier;
            _logger = logger;
            _paymentMethod = paymentMethod;
        }

        public void ProcessPayment(decimal amount)
        {
            _paymentMethod.Pay(amount);
            _notifier.Notify($"Payment of {amount} processed.");
            _logger.Log($"Payment of {amount} processed.");
        }
    }
}
