using System;

namespace DefaultRepository.Extensions
{
    public static class DateTimeExtension
    {
        public static DateTime? fixProjectDateTime(dynamic value)
        {
            if (value != null)
            {
                try
                {
                    DateTime dateTime = (DateTime)value;
                        //value = dateTime.AddHours(0);
                    return dateTime;
                }
                catch (Exception)
                {
                    return null;
                }
            }
            return null;
        }
        
        
        
        public static dynamic ConvertDatetimeQG(string value)
        {
            try
            {
                var str = value.Split("/");
                if (int.Parse(str[2]) < 1900 || int.Parse(str[2]) > 2035)
                {
                    return null;
                }
                string datatime = str[2] + str[1] + str[0];
                return datatime;
            }
            catch (Exception)
            {
                return null;
            }
        }
        
        
        public static dynamic ConvertDatetimeMonhYearQG(dynamic value)
        {
            try
            {
                string datatime = value.Year.ToString() + ConvernDate(value.Month);
                return int.Parse(datatime.Trim());
            }
            catch (Exception)
            {
                return null;
            }
        }
        
        
        public static dynamic ConvertDatetimeString(string value)
        {
            try
            {
                var str = value.Split("/");
                
                return  str[2] + str[1] + str[0]; ;
            }
            catch (Exception)
            {
                return null;
            }
        }
        
      /*  public static dynamic ConvertMonthYear(dynamic value)
        {
            try
            {
                string datatime = ConvernDate(value.Month) +"/"+ value.Year.ToString();
                return datatime;
            }
            catch (Exception)
            {
                return null;
            }
        }*/
        public static string ConvertMonthYear(string value)
        {
            try
            {
                string datatime = value.Substring(3);
                return datatime;
            }
            catch (Exception)
            {
                return null;
            }
        }


        private static  string ConvernDate(int number)
        {
            if (number > 0 && number < 10)
            {
                return "0" + number;
            }
            return number.ToString();
        }

    }
}

