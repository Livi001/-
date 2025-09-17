using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.MagicNumbers
{
    // TODO: Eliminieren Sie die Magic Numbers
    internal class Example

            public enum DocumentStatus
        {
            Entwurf,
            Freigegeben
        }
        {
            public void approveDocument(int status)
            {
                if (status == 1)
                {
                    // ...
                }
                else if (status == 2)
                {
                    // ...
                }
            }

            public void rejectDoument(int status)
            {
                switch (status)
                {
                    case 1:
                        // ...
                        break;
                    case 2:
                        // ...
                        break;
                }
            }
    }

