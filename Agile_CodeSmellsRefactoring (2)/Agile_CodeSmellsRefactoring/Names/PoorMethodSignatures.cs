using Agile_CodeSmellsRefactoring.LongParameterList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.Names
{
    internal class PoorMethodSignatures
    {
        public void Run()
        {
            UserService userService = new UserService();
            User max = userService.getUser("max", "abc", true);
            User fritz = userService.getUser("fritz", "123", false);

        }
    }
}
