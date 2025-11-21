namespace Core.Net9Constant
{
    public static class DigitalSignature
    {

        public static dynamic ConvertYear(string value)
        {
            if (value == null)
                return null;
            try
            {

                return int.Parse(value); 
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public static dynamic ConvertDienTich(string value)
        {
            if (value == null)
                return null;
            try
            {
                return  double.Parse(value);
            }
            catch (Exception e)
            {
                return 0; 
            }
        }
        
        
        public static bool CompareDay(string start, string end)
        {
            if (start != null || start.Equals(""))
                return false;
            int result = DateTime.Compare(DateTime.Parse(start), DateTime.Parse(end));
            return result > 0;
        }
        
        public static string ConvertCode(string value)
        {
            if (value.Equals("") || value == null || value.Equals("06"))
                return "05";

            return value;
        }
    }
}