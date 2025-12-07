using System;
using System.Linq;

namespace ShopElectronic.Models.Common
{
    public class FomatPath
    {
        private static readonly string strCheck = "áàạảãâấầậẩẫăắằặẳẵÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴéèẹẻẽêếềệểễÉÈẸẺẼÊẾỀỆỂỄ" +
            "óòọỏõôốồộổỗơớờợởỡÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠúùụủũưứừựửữÚÙỤỦŨƯỨỪỰỬỮíìịỉĩÍÌỊỈĨđĐýỳỵỷỹÝỲỴỶỸ~!@#$%^&*()-[{]}|\\/'\"\\.,><;:";

        private static readonly string[] VietNamChar = new string[]
        {
            "aAeEoOuUiIdDyY",
            "áàạảãâấầậẩẫăắằặẳẵ",
            "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
            "éèẹẻẽêếềệểễ",
            "ÉÈẸẺẼÊẾỀỆỂỄ",
            "óòọỏõôốồộổỗơớờợởỡ",
            "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
            "úùụủũưứừựửữ",
            "ÚÙỤỦŨƯỨỪỰỬỮ",
            "íìịỉĩ",
            "ÍÌỊỈĨ",
            "đ",
            "Đ",
            "ýỳỵỷỹ",
            "ÝỲỴỶỸ"
        };

        // Phương thức dùng chung để chuyển chuỗi có dấu thành không dấu
        private static string RemoveDiacritics(string str)
        {
            str = str.Trim();
            for (int i = 1; i < VietNamChar.Length; i++)
            {
                for (int j = 0; j < VietNamChar[i].Length; j++)
                {
                    str = str.Replace(VietNamChar[i][j], VietNamChar[0][i - 1]);
                }
            }
            return str;
        }

        public static string FilterChar(string str)
        {
            str = RemoveDiacritics(str);
            str = str.Replace(" ", "-");
            string[] specialChars = { "--", "?", "&", ",", ":", "!", "'", "\"", "%", "#", "$", "*", "`", "~", "@", "^", ".", "/", ">", "<", "[", "]", ";", "+" };

            foreach (var ch in specialChars)
            {
                str = str.Replace(ch, "");
            }

            return str.ToLower();
        }

        private static bool IsNumeric(object value)
        {
            return value is sbyte
                   || value is byte
                   || value is short
                   || value is ushort
                   || value is int
                   || value is uint
                   || value is long
                   || value is ulong
                   || value is float
                   || value is double
                   || value is decimal;
        }

        public static string FormatNumber(object value, int SoSauDauPhay = 2)
        {
            if (!IsNumeric(value))
            {
                return string.Empty;
            }

            decimal GT = Convert.ToDecimal(value);
            return GT.ToString($"N{SoSauDauPhay}");
        }

        public static string ChuyenCoDauThanhKhongDau(string str)
        {
            str = RemoveDiacritics(str);
            return str.ToLower();
        }
    }
}
