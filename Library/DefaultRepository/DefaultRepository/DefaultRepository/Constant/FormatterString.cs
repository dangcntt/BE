using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace DefaultRepository.Constant
{
    public static class FormatterString
    {
        
        static Regex ValidEmailRegex = CreateValidEmailRegex();
        public static string ConvertToEmail(string? input)
        {
                if (input == null) return null;
     
                 if (input == null || input.Equals("")) return null; 
                 
                 input = input.ToLower().Trim();
                 // Chuyển chuỗi thành dạng chuẩn (Normalization Form D)
                 string normalizedString = input.Normalize(NormalizationForm.FormD);
     
                 // Loại bỏ các ký tự kết hợp (diacritics)
                 string result = new string(normalizedString
                     .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                     .ToArray());
     
                 
                 
                 // Trả về chuỗi đã loại bỏ dấu và chuẩn hóa lại (Normalization Form C)
                 return result.Normalize(NormalizationForm.FormC).ToUpper().Replace("Đ","D");
        }
        
        
        public static bool HasDiacritics(string? value)
        {
            if (value == null) return false;

            var normalize = value.Normalize(NormalizationForm.FormD);

            var sb = new StringBuilder();

            foreach (var t in normalize.Where(t => CharUnicodeInfo.GetUnicodeCategory(t) != UnicodeCategory.NonSpacingMark))
                sb.Append(t);

            return (sb.ToString() != value);
        }
        
        public static string ConvertToTenKhongDau(string? input)
        {
            if (input == null) return null;

            if (input == null || input.Equals("")) return null; 
            
            input = input.ToLower().Trim();
            string normalizedString = input.Normalize(NormalizationForm.FormD);
            string result = new string(normalizedString
                .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                .ToArray());

            var text = result.Normalize(NormalizationForm.FormC);
            
            string[] arr1 = new string[]
            {
              "đ","\t", "\n",",","\t","\n","–","-"
            };
            string[] arr2 = new string[]
            {
                "d","","","","",""," "," "," "
            };
            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
            }
            return text.ToUpper();
        }
        
        
        
        public static string ConvertToUserName(string? text)
        {
            text = text.ToLower().Trim();
            string[] arr1 = new string[]
            {
                "á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ", "ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ",
                "đ",
                "é", "è", "ẻ", "ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ",
                "í", "ì", "ỉ", "ĩ", "ị",
                "ó", "ò", "ỏ", "õ", "ọ", "ô", "ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ", "ợ",
                "ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử", "ữ", "ự",
                "ý", "ỳ", "ỷ", "ỹ", "ỵ","\t", "\n","," , "\t" , "\n"
            };
            string[] arr2 = new string[]
            {
                "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
                "d",
                "e", "e", "e", "e", "e", "e", "e", "e", "e", "e", "e",
                "i", "i", "i", "i", "i",
                "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o",
                "u", "u", "u", "u", "u", "u", "u", "u", "u", "u", "u",
                "y", "y", "y", "y", "y","","","","",""
            };
            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
            }

            return text.Replace(" ", "");
        }
        
        
        
        
        public static string ConvertTo(string? text)
        {
            text = text.ToLower().Trim();
            string[] arr1 = new string[]
            {
                "\t", "\n", ".", ",","\t","\n"
            };
            string[] arr2 = new string[]
            {
                "", "", "","","",""
            };
            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
            }
            return text.Replace(" ", "");
        }
        
        
        private static Regex CreateValidEmailRegex()
        {
            string validEmailPattern = @"^(?!\.)(""([^""\r\\]|\\[""\r\\])*""|"
                                       + @"([-a-z0-9!#$%&'*+/=?^_`{|}~]|(?<!\.)\.)*)(?<!\.)"
                                       + @"@[a-z0-9][\w\.-]*[a-z0-9]\.[a-z][a-z\.]*[a-z]$";
            return new Regex(validEmailPattern, RegexOptions.IgnoreCase);
        }
        internal static bool EmailIsValid(string emailAddress)
        {
            bool isValid = ValidEmailRegex.IsMatch(emailAddress);
            
            return isValid;
        }
        
        
        internal static bool EmailIsValidDongThap(string? emailAddress)
        {
            bool isValid = ValidEmailRegex.IsMatch(emailAddress);
            var email = emailAddress.ToLower().Split("@");
            
            return true;
        }
        
        
        public static int ConvertYear(string? year)
        {
            try
            {
                return Int32.Parse(year);
            }
            catch (Exception e)
            {
                return 0;
            }
            
            return 0;
        }
        
        public static bool  IsNumber(string? pText)
        {
            if (pText == null)
                return false;
            Regex regex = new Regex(@"^[-+]?[0-9]*\.?[0-9]+$");
            return  regex.IsMatch(pText);
        }
        
        
        public static bool  IsDonVi(string donViQuanLy , string donViSuDung)
        {
            return donViSuDung.Contains(donViQuanLy);
        }
        
        
        
        public static  bool  IsCccd_Cmnd(string? pText , int? count)
        {
            if (pText == null)
                return false;
            Regex regex = new Regex(@"^[-+]?[0-9]*\.?[0-9]+$");
            if (!regex.IsMatch(pText) || pText.Length != count)
            {
                return false;
            }
            if(count == 12)
            {
                string getText = pText.Substring(0, 3);
                bool Check = DefaultSoCCCD.ListCCCD.Contains(getText);
                if (!Check)
                {
                    return false;
                }
            }            
            return true;
        }
        
        
        
        public static  bool  IsDateTime(string? dateTime)
        {
            if (dateTime == null || dateTime.Equals(""))
                return false;
            DateTime time;
            return DateTime.TryParse(dateTime, out time);
        }
        
        

        
        
    }
}