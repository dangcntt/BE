
namespace DefaultRepository.Constant
{
    public class FormmatterNumber
    {
        public static string WithTwoDecimalPoints(decimal value)
        {
            if (value == null) return "0";
            return decimal.Parse(value.ToString("0.00")).ToString();
        }

    }
   
}