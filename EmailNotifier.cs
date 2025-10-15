using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class EmailNotifier : INotifier
    {
        public void Notify(string message)
        {
            // Code to send email
            Console.WriteLine($"Email sent with message: {message}");
        }
    }
}
