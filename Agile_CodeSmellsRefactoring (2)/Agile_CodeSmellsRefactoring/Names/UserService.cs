using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.Names
{
    internal class UserService
    {
        public User getUser(String username, String password, Boolean login)
        {
            if (login)
            {
                User user = new User(username);
                user.login(password);
                return user;
            }
            else
            {
                User user = new User(username);
                return user;
            }
        }
    }
}
