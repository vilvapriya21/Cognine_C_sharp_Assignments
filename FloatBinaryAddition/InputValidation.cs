namespace FloatBinaryAddition
{
    public class InputValidation
    {
        public float ReadFloat(string message)
        {
            Console.WriteLine(message);
            while (true)
            {
                string input = Console.ReadLine()?.Trim() ?? string.Empty;
                if (float.TryParse(input, out float number))
                {
                    return number;
                }
                Console.WriteLine("Invalid input! Please enter a valid float number:");
            }
        }
    }
}