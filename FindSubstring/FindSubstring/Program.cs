class SubstringFinderProgram
{
    static void Main()
    {
        SubstringHelper helper = new SubstringHelper();

        string mainString = helper.ReadString("Enter the Main string: ");
        string subString = helper.ReadString("Enter the Substring: ");

        if (helper.IsAlphabetic(mainString) && helper.IsAlphabetic(subString))
        {
            var (count, positions) = helper.FindOccurrences(mainString, subString);
            helper.WriteResult(count, positions);
        }
        else
        {
            Console.WriteLine("Enter only alphabets string.");
        }
    }
}
