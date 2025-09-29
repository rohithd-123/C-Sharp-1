using Xunit;

namespace DigitProductHelperTests
{
    public class DigitProductHelperUnitTests
    {
        private readonly DigitProductHelper helper;

        public DigitProductHelperUnitTests()
        {
            helper = new DigitProductHelper();
        }

        // Test IsDigits method
        [Fact]
        public void IsDigits_ValidDigits_ReturnsTrue()
        {
            Assert.True(helper.IsDigits("1234567890"));
        }

        [Fact]
        public void IsDigits_InvalidDigits_ReturnsFalse()
        {
            Assert.False(helper.IsDigits("123a456"));
            Assert.False(helper.IsDigits("12 34"));
            Assert.False(helper.IsDigits("12.34"));
        }

        [Fact]
        public void IsDigits_EmptyString_ReturnsTrue()
        {
            Assert.True(helper.IsDigits(""));
        }

        // Test ValidateInput method
        [Fact]
        public void ValidateInput_EmptyString_ReturnsErrorMessage()
        {
            string result = helper.ValidateInput("");
            Assert.Equal("Invalid Input: Input cannot be empty or whitespace.", result);
        }

        [Fact]
        public void ValidateInput_WhitespaceString_ReturnsErrorMessage()
        {
            string result = helper.ValidateInput("   ");
            Assert.Equal("Invalid Input: Input cannot be empty or whitespace.", result);
        }

        [Fact]
        public void ValidateInput_NonDigitString_ReturnsErrorMessage()
        {
            string result = helper.ValidateInput("123a45");
            Assert.Equal("Invalid Input: Input must contain only digits.", result);
        }

        [Fact]
        public void ValidateInput_LessThan4Digits_ReturnsErrorMessage()
        {
            string result = helper.ValidateInput("123");
            Assert.Equal("Invalid Input: Input must have atleast 4 digits.", result);
        }

        [Fact]
        public void ValidateInput_ValidDigits_ReturnsValid()
        {
            string result = helper.ValidateInput("1234");
            Assert.Equal("Valid", result);
        }

        // Test FindMaxProduct method
        [Fact]
        public void FindMaxProduct_Exactly4Digits_CalculatesProductCorrectly()
        {
            var (digits, product) = helper.FindMaxProduct("1234");
            Assert.Equal("1*2*3*4", digits);
            Assert.Equal(24, product);
        }

        [Fact]
        public void FindMaxProduct_MoreThan4Digits_CalculatesMaxProductCorrectly()
        {
            var (digits, product) = helper.FindMaxProduct("123451234");
            Assert.Equal("2*3*4*5", digits); // 5*1*2*3 = 30
            Assert.Equal(120, product);
        }

        [Fact]
        public void FindMaxProduct_WithZeros_CalculatesMaxProductCorrectly()
        {
            var (digits, product) = helper.FindMaxProduct("10230405");
            Assert.Equal("1*0*2*3", digits); // max product = 0 due to zeros
            Assert.Equal(0, product);
        }
    }
}
