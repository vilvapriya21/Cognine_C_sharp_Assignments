namespace LargestAdjacentProduct
{
    /// <summary>
    /// checks valid input or not
    /// </summary>
    public class InputValidation
    {
        /// <summary>
        /// Prompts the user to enter a number, validates it, and returns it.
        /// </summary>
        /// <returns>Valid number as string.</returns>
        public string GetValidNumberFromUser()
        {
            while (true)
            {
                Console.WriteLine("Enter a number with at least 4 digits (no spaces or letters):");
                string input = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Input cannot be empty.");
                    continue;
                }
                if (input.Length < 4)
                {
                    Console.WriteLine("Input must have at least 4 digits.");
                    continue;
                }
                bool allDigits = true;
                foreach (char c in input)
                {
                    if (!char.IsDigit(c))
                    {
                        allDigits = false;
                        break;
                    }
                }
                if (!allDigits)
                {
                    Console.WriteLine("Input must contain only digits (no letters or spaces).");
                    continue;
                }
                return input; 
            }
        }
    }
}
