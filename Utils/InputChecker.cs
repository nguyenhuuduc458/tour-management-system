using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Utils
{
    public class InputChecker
    {
        // patterns
        private static readonly string NUMBER_PATTERN = @"^[0-9]+$";
        private static readonly string WORD_PATTERN = @"^[\p{L}\s]+$";    // p{L} is for unicode
        private static readonly string PHONE_NUMBER_PATTERN = @"^[0-9]{10}$";
        private static readonly string IDENTITY_CARD_PATTERN = @"^([0-9]{9})$|^([0-9]{12})$";

        // regex-es
        private static readonly Regex WORD_REGEX = new Regex(WORD_PATTERN, RegexOptions.Compiled);
        private static readonly Regex NUMBER_REGEX = new Regex(NUMBER_PATTERN, RegexOptions.Compiled);
        private static readonly Regex PHONE_NUMER_REGEX = new Regex(PHONE_NUMBER_PATTERN, RegexOptions.Compiled);
        private static readonly Regex IDENTITY_CARD_REGEX = new Regex(IDENTITY_CARD_PATTERN, RegexOptions.Compiled);

        // check if a string given is an unicode word, including whitespace
        public static bool isWord(string text)
        {
            return WORD_REGEX.IsMatch(text);
        }

        // check if a string given is money
        public static bool isMoney(string text)
        {
            bool check;
            double value;
            try
            {
                value = Double.Parse(text, CultureInfo.GetCultureInfo("vi-VN"));    // in vietnamese culture
                
                // if it's less than zero
                if (value < 0)
                {
                    check = false;
                }
                else check = true;
            }
            catch (Exception exception)
            {
                check = false;
            }
            return check;
        }

        // check if a string given is a phone number which presented in 10 numbers
        public static bool isPhoneNumber(string text)
        {
            return PHONE_NUMER_REGEX.IsMatch(text);
        }

        // check if a string given is a vietnamese identity card number between 9-12 numbers
        public static bool isICNumber(string text)
        {
            return IDENTITY_CARD_REGEX.IsMatch(text);
        }
    }
}
