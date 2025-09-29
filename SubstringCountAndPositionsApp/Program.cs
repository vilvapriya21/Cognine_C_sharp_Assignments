namespace SubstringCountAndPositionsApp
{
    /// <summary>
    /// To implement the App.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Main method takes input of two strings and calls Substring count method and prints results.
        /// </summary>
        /// <param name="args">command line arguments</param>
        static void Main(string[] args)
        {
            InputValidation inputValidation = new InputValidation();
            string mainString = inputValidation.ReadInput("Enter Main String : ");
            string target = inputValidation.ReadInput("Enter Substring : ");
            SubstringCount substringCounter = new SubstringCount();
            var result = substringCounter.FindPositionsAndCount(mainString, target);
            substringCounter.DisplayResult(result); 
        }
    }
}
