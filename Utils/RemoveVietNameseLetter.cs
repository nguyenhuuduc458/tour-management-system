using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Utils
{
    public class RemoveVietNameseLetter
    {
        // patterns
        private static readonly string A_LETTER_PATTERN = "à|á|ạ|ả|ã|â|ầ|ấ|ậ|ẩ|ẫ|ă|ằ|ắ|ặ|ẳ|ẵ|/g";
        private static readonly string E_LETTER_PATTERN = "è|é|ẹ|ẻ|ẽ|ê|ề|ế|ệ|ể|ễ|/g";
        private static readonly string I_LETTER_PATTERN = "ì|í|ị|ỉ|ĩ|/g";
        private static readonly string O_LETTER_PATTERN = "ò|ó|ọ|ỏ|õ|ô|ồ|ố|ộ|ổ|ỗ|ơ|ờ|ớ|ợ|ở|ỡ|/g";
        private static readonly string U_LETTER_PATTERN = "ù|ú|ụ|ủ|ũ|ư|ừ|ứ|ự|ử|ữ|/g";
        private static readonly string Y_LETTER_PATTERN = "ỳ|ý|ỵ|ỷ|ỹ|/g";
        private static readonly string D_LETTER_PATTERN = "đ";

        // regex-es
        private static readonly Regex A_LETTER_REGEX = new Regex(A_LETTER_PATTERN, RegexOptions.Compiled);
        private static readonly Regex E_LETTER_REGEX = new Regex(E_LETTER_PATTERN, RegexOptions.Compiled);
        private static readonly Regex I_LETTER_REGEX = new Regex(I_LETTER_PATTERN, RegexOptions.Compiled);
        private static readonly Regex O_LETTER_REGEX = new Regex(O_LETTER_PATTERN, RegexOptions.Compiled);
        private static readonly Regex U_LETTER_REGEX = new Regex(U_LETTER_PATTERN, RegexOptions.Compiled);
        private static readonly Regex Y_LETTER_REGEX = new Regex(Y_LETTER_PATTERN, RegexOptions.Compiled);
        private static readonly Regex D_LETTER_REGEX = new Regex(D_LETTER_PATTERN, RegexOptions.Compiled);

        public static string remove(string text)
        {
            string result = text.ToLower();
            result = A_LETTER_REGEX.Replace(result, "a");
            result = E_LETTER_REGEX.Replace(result, "e");
            result = I_LETTER_REGEX.Replace(result, "i");
            result = O_LETTER_REGEX.Replace(result, "o");
            result = U_LETTER_REGEX.Replace(result, "u");
            result = Y_LETTER_REGEX.Replace(result, "y");
            result = D_LETTER_REGEX.Replace(result, "d");
            return result;
        }
    }
}
