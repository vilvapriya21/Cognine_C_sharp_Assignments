namespace LargestAdjacentProduct
{
    /// <summary>
    /// Implements Largest Adjacent Product
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// The entry point of the application.
        /// </summary>
        /// <param name="args">An array of command-line arguments passed to the application.</param>
        static void Main(string[] args)
        {
            InputValidation inputValidation = new InputValidation();
            string input = inputValidation.GetValidNumberFromUser();
            LargestProduct largestProduct = new LargestProduct();
            string numbers;
            int maxProduct = largestProduct.FindMaxProduct(input, out numbers);
            Console.WriteLine(numbers + " " + maxProduct);
        }
    }
}