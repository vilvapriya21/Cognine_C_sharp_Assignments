namespace FloatBinaryAddition
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InputValidation validator = new InputValidation();
            float num1 = validator.ReadFloat("Enter first float number: ");
            float num2 = validator.ReadFloat("Enter second float number: ");
            FloatBinaryAddition adder = new FloatBinaryAddition();
            // Display the result and binary
            adder.DisplayBinaryAddition(num1, num2);
        }
    }
}
