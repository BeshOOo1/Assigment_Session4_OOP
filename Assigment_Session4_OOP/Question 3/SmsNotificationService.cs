using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_Session4_OOP.Question_3
{
    internal class SMSNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($" SMS Message ==> {message} ==> is sent to {recipient}");
        }
    }
}
