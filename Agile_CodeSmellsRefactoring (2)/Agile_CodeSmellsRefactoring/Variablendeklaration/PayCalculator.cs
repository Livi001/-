using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.Variablendeklaration
{
    // TODO: Modifizieren Sie die Klasse PayCalculator bzgl. "Variablendeclaration at top"
    internal class PayCalculator
    {
        private PayFrequency _payFrequency = PayFrequency.Weekly;

        public PayCalculator(PayFrequency payFrequency)
        {
            _payFrequency = payFrequency;
        }

        public decimal calcGross(decimal rate, decimal hours)
        {
            decimal overtimeHours = new decimal(0);
            decimal regularHours = new decimal(0);
            // decimal regularPay = new decimal(0);
            // decimal overtimePay = new decimal(0);
            // decimal grossPay = new decimal(0);

            if (_payFrequency == PayFrequency.Fortnightly)
            {
                if (hours.CompareTo(new decimal(80)) > 0)
                {
                    overtimeHours = hours - new decimal(80);
                    regularHours = new decimal(80);
                }
                else
                {
                    regularHours = hours;
                }
            }

            
            else if (_payFrequency == PayFrequency.Weekly)
            {
                if (hours.CompareTo(new decimal(40)) > 0)
                {
                    overtimeHours = hours - new decimal(40);
                    regularHours = new decimal(40);
                }
                else
                {
                    regularHours = hours;
                }
            }

            decimal overtimePay = new decimal(0);
            if (overtimeHours.CompareTo(decimal.Zero) > 0)
            {
                overtimePay = overtimePay + rate * new decimal(1.5) * overtimeHours;
            }

            decimal regularPay = regularHours * rate;
            decimal grossPay = regularPay + overtimePay;

            return grossPay;
        }

        public enum PayFrequency
        {
            Weekly,
            Fortnightly
        }

    }
}
