class Program
{
    static void Main()
    {
        DigitProductHelper helper = new DigitProductHelper();

        string DigitString = helper.GetDigitString("Enter a string with digits: ");
        string validationResult = helper.ValidateInput(DigitString);

        if (validationResult != "Valid")
        {
            Console.WriteLine(validationResult);
        }
        else
        {
            var (AnsDigits, MaxProduct) = helper.FindMaxProduct(DigitString);
            helper.WriteResult(AnsDigits, MaxProduct);
        }
    }
}