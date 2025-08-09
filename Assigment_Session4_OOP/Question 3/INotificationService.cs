using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_Session4_OOP.Question_3
{
    public interface INotificationService
    {
        void SendNotification(string recipient, string message);
    }
}
