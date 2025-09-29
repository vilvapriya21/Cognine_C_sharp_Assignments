using System.Text;
namespace SubstringCountAndPositionsApp
{
    /// <summary>
    /// To find the target string count in the main string and return its positions
    /// </summary>
    public class SubstringCount
    {
        /// <summary>
        /// Finds the positions of the target substring in the main string.
        /// </summary>
        /// <param name="mainString">The string where we search for the target string.</param>
        /// <param name="target">The substring that needs to be searched in main string.</param>
        /// <returns>Tuple with count and positions string.</returns>
        public (int count, string positions) FindPositionsAndCount(string mainString, string target)
        {
            int index = mainString.IndexOf(target);
            int count = 0;
            StringBuilder indexPositions = new StringBuilder();
            while (index != -1)
            {
                indexPositions.Append(index).Append(", ");
                count++;
                index = mainString.IndexOf(target, index + target.Length);
            }
            string positions = indexPositions.ToString().TrimEnd(',', ' ');
            return (count, positions);
        }
        /// <summary>
        /// Displays the results of substring search to the console.
        /// </summary>
        /// <param name="result">Tuple containing count and positions.</param>
        public void DisplayResult((int Count, string Positions) result)
        {
            if (result.Count == 0)
            {
                Console.WriteLine("Given string is not present.");
            }
            else
            {
                Console.WriteLine($"No. of times occurred = {result.Count}");
                Console.WriteLine($"Index positions = {result.Positions}");
            }
        }
    }
}