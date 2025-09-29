class Program
{
    static void Main()
    {
        var helper = new BinaryFloatHelper();

        Console.Write("Enter first float number: ");
        string input1 = Console.ReadLine().Trim();

        Console.Write("Enter second float number: ");
        string input2 = Console.ReadLine().Trim();

        var result = helper.ComputeSum(input1, input2);

        if (!result.isValid)
        {
            Console.WriteLine(result.errorMessage);
        }
        else
        {
            Console.WriteLine($"\nBinary of {input1} = {result.binary1}");
            Console.WriteLine($"Binary of {input2} = {result.binary2}");
            Console.WriteLine($"Sum in binary = {result.sumBinary}");
            Console.WriteLine($"Sum in float = {result.sumFloat}\n");
        }
    }
}
