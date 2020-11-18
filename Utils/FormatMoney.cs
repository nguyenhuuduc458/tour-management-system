using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utils
{
    public class FormatMoney
    {
        private static CultureInfo culture = new CultureInfo("en-US");

        public static string format(double money)
        {
            return String.Format(culture, "{0:#,##0.00}", money);
        }

        public static double moneyStringToNumber(string money)
        {
            return Convert.ToDouble(money, culture);
        }
    }
}
