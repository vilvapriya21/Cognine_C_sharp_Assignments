namespace LargestAdjacentProduct
{
    /// <summary>
    /// Finds the four adjacent digits with the greatest product in a number string.
    /// </summary>
    public class LargestProduct
    {
        /// <summary>
        /// Finds the maximum product of four adjacent digits in a string.
        /// </summary>
        /// <param name="numberString">The input number as a string.</param>
        /// <param name="result">The string showing digits and the product.</param>
        /// <returns>The maximum product of four adjacent digits.</returns>
        public int FindMaxProduct(string numberString,out string result)
        {
            result = string.Empty;
            int maxProduct = 0;
            for (int i = 0; i <= numberString.Length - 4; i++)
            {
                int digit1 = numberString[i] - '0';
                int digit2 = numberString[i + 1] - '0';
                int digit3 = numberString[i + 2] - '0';
                int digit4 = numberString[i + 3] - '0';
                int product = digit1 * digit2 * digit3 * digit4;
                if (product > maxProduct)
                {
                    maxProduct = product;
                    result = $"{digit1} * {digit2} * {digit3} * {digit4} ";
                }
            }
            return maxProduct;
        }
    }
}