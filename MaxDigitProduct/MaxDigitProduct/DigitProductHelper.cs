public class DigitProductHelper
{
    public string GetDigitString(string prompt)
    {
        Console.WriteLine(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public void WriteResult(string AnsDigits, int MaxProduct)
    {
        Console.WriteLine($"{AnsDigits} = {MaxProduct}");
    }

    public bool IsDigits(string DigitString)
    {
        foreach(char c in DigitString)
        {
            if (!char.IsDigit(c))
            {
                return false;
            }
        }
        return true;
    }

    public string ValidateInput(string DigitString)
    {
        if(string.IsNullOrWhiteSpace(DigitString))
        {
            return "Invalid Input: Input cannot be empty or whitespace.";
        }
        else if(!IsDigits(DigitString))
        {
            return "Invalid Input: Input must contain only digits.";
        }
        else if(DigitString.Length < 4)
        {
            return "Invalid Input: Input must have atleast 4 digits.";
        }
        return "Valid";
    }

    public (string, int) FindMaxProduct(string DigitString)
    {
        int MaxProduct = 0;
        string AnsDigits = "";
        
        for (int i = 0; i <= DigitString.Length - 4; i++)
        {
            int d1 = DigitString[i] - '0';
            int d2 = DigitString[i + 1] - '0';
            int d3 = DigitString[i + 2] - '0';
            int d4 = DigitString[i + 3] - '0';

            int product = d1 * d2 * d3 * d4;

            if (product > MaxProduct)
            {
                MaxProduct = product;
                    AnsDigits = $"{d1}*{d2}*{d3}*{d4}";
            }
            else if (MaxProduct == 0)
            {
               AnsDigits = $"{d1}*{d2}*{d3}*{d4}";
               return (AnsDigits, MaxProduct);
            }
        }
        return (AnsDigits, MaxProduct);
    }
}