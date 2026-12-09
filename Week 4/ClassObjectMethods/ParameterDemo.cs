
namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // REF parameter
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        // OUT parameter
        public void GetFullName(out string fullname)
        {
            fullname = "Alex Morgan";
        }

        // PARAMS parameter
        public int SumAll(params int[] numbers)
        {
            int sum = 0;

            foreach (int number in numbers)
            {
                sum = sum + number;
            }

            return sum;
        }
    }
}
