using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace DefaultRepository.Extensions
{
    public class StringExtensions
    {
        public static  string GetMd5Hash(MD5 md5Hash, string input)
        {
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }
        public  static string Base64Encode(string plainText)
        {
            var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public static  string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }





      

        public static string ReplaceFormatNumber(dynamic number)
        {
            if (number == null || number == 0)
            {
                return "0";
            }
            string temp = String.Format("{0:0.00}", number);
            //  string temp = number.ToString();
            temp = temp.Replace(".", ",");
            return temp;
        }
        public static string ReplaceFormatNumberToPhanTram(dynamic number)
        {
            if (number == null || number == 0)
            {
                return "0";
            }

            // Check if the input is already in percentage format
            string temp = number.ToString();
            if (temp.Contains("%"))
            {
                return temp;
            }


            temp = String.Format("{0:0.}%", number );
            temp = temp.Replace(".", ","); // Thay dấu "." thành ","
            return temp;

        }
    }
}
