using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.NestedConditionals
{
    internal class Reservation
    {
        public DateTime from;
        public Customer customer;
        public bool isCanceled;

        // TODO: ueberarbeiten Sie die Methode, um Verschachtelungen zu eliminieren
        public  void cancel()
        {
            int points = customer.loyaltyPoints;
            // Gold customers can cancel up to 24 hours before
            if (points > 100)
            {
                // If reservation already started throw exception
                if (DateTime.Now.CompareTo(from) > 0)
                {
                    throw new Exception("It's too late to cancel.");
                }
                if ((from - DateTime.Now).TotalHours < 24)
                {
                    throw new Exception("It's too late to cancel.");
                }
                isCanceled = true;
            }
            else
            {
                // Regular customers can cancel up to 48 hours before

                // If reservation already started throw exception
                if (DateTime.Now.CompareTo(from) > 0)
                {
                    throw new Exception("It's too late to cancel.");
                }
                if ((from - DateTime.Now).TotalHours < 48)
                {
                    throw new Exception("It's too late to cancel.");
                }
                isCanceled = true;
            }
        }
    }
}
