using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_Session4_OOP
{
    public interface IAuthenticationService
    {
        bool AutheticateUser(string username, string password);
        bool AuthorizeUser(string username, string role);
    }
}
