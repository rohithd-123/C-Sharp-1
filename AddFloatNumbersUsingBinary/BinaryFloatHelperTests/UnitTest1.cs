public class BinaryFloatHelperTests
{
    private readonly BinaryFloatHelper _helper;

    public BinaryFloatHelperTests()
    {
        _helper = new BinaryFloatHelper();
    }

    [Theory]
    [InlineData("5.25", "0.625", "101.01", "0.101", "101.111", 5.875)]
    [InlineData("10", "3.5", "1010", "11.1", "1101.1", 13.5)]
    [InlineData("0.5", "0.25", "0.1", "0.01", "0.11", 0.75)]
    public void ComputeSum_ValidInputs_ReturnsCorrectBinaryAndFloat(
        string input1,
        string input2,
        string expectedBinary1,
        string expectedBinary2,
        string expectedSumBinary,
        double expectedSumFloat)
    {
        var result = _helper.ComputeSum(input1, input2);

        Assert.True(result.isValid);
        Assert.Equal(expectedBinary1, result.binary1);
        Assert.Equal(expectedBinary2, result.binary2);
        Assert.Equal(expectedSumBinary, result.sumBinary);
        Assert.Equal(expectedSumFloat, result.sumFloat, 5); // 5 decimal precision
    }

    [Theory]
    [InlineData("abc", "1.5")]
    [InlineData("2.5", "xyz")]
    [InlineData("foo", "bar")]
    public void ComputeSum_InvalidInputs_ReturnsError(string input1, string input2)
    {
        var result = _helper.ComputeSum(input1, input2);

        Assert.False(result.isValid);
        Assert.Equal("Invalid input. Please enter valid float numbers.", result.errorMessage);
        Assert.Equal("", result.binary1);
        Assert.Equal("", result.binary2);
        Assert.Equal("", result.sumBinary);
        Assert.Equal(0, result.sumFloat);
    }

    [Theory]
    [InlineData(5.25, "101.01")]
    [InlineData(0.625, "0.101")]
    [InlineData(10, "1010")]
    public void ConvertFloatToBinary_ReturnsCorrectBinary(double number, string expectedBinary)
    {
        string binary = _helper.ConvertFloatToBinary(number, 10);
        Assert.Equal(expectedBinary, binary);
    }

    [Theory]
    [InlineData("101.01", 5.25)]
    [InlineData("0.101", 0.625)]
    [InlineData("1010", 10)]
    public void ConvertBinaryToFloat_ReturnsCorrectFloat(string binary, double expectedFloat)
    {
        double result = _helper.ConvertBinaryToFloat(binary);
        Assert.Equal(expectedFloat, result, 5); // 5 decimal precision
    }
}
