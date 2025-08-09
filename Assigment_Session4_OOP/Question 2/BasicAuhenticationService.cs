using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_Session4_OOP
{
    public class BasicAuhenticationService : IAuthenticationService
    {

        ApplicationUser[] users;
        public BasicAuhenticationService()
        {
            users = new ApplicationUser[]
            {
                new ApplicationUser{UserName ="user1", Password = "pass1" , Role = "Admin"},
                new ApplicationUser{UserName ="user2", Password = "pass2" , Role = "User"},
                new ApplicationUser{UserName ="user2", Password = "pass2" , Role = "Guest"}
            };
        }
        public bool AutheticateUser(string username, string password)
        {
            foreach (var user in users)
            {
                if(user.UserName ==  username && user.Password == password)
                {
                    return true;
                }
            }
            return false;  
        }

        public bool AuthorizeUser(string username, string role)
        {
            foreach (var user in users)
            {
                if (user.UserName == username && user.Role == role)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
