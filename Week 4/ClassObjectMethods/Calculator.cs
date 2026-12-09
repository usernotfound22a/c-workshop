
namespace ClassObjectMethods
{
    public class Calculator
    {
        // Void method
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method returning integer
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Optional parameter
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
