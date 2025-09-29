public class SubstringHelper
{
    // Read input from user
    public string ReadString(string prompt)
    {
        Console.WriteLine(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    // Write output to console
    public void WriteResult(int count, List<int> positions)
    {
        if (count > 0)
        {
            Console.WriteLine($"No. of times occured = {count}");
            Console.WriteLine("Index positions = " + string.Join(" ", positions));
        }
        else
        {
            Console.WriteLine("Substring not found");
        }
    }

    // Check if string contains only alphabets
    public bool IsAlphabetic(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        foreach (char c in input)
            if (!char.IsLetter(c))
                return false;

        return true;
    }

    // Find occurrences of substring in string
    public (int, List<int>) FindOccurrences(string s1, string s2)
    {
        List<int> positions = new List<int>();
        int i = s1.IndexOf(s2);

        while (i != -1)
        {
            positions.Add(i);
            i = s1.IndexOf(s2, i + 1);
        }

        return (positions.Count, positions);
    }
}
