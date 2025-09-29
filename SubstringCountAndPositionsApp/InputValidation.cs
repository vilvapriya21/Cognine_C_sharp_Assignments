namespace SubstringCountAndPositionsApp
{
    /// <summary>
    /// Validates inputs for substring count and positions application.
    /// </summary>
    public class InputValidation
    {
        /// <summary>
        /// Takes input from user and validates it to be non-empty.
        /// </summary>
        /// <param name="message"></param>
        /// <returns>Valid input</returns>
        public string ReadInput(string message)
        {
            Console.WriteLine(message);
            string input;
            while (true)
            {
                input = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Input cannot be empty. Please enter again:");
                    continue;
                }
                return input;
            }
        }
    }
}