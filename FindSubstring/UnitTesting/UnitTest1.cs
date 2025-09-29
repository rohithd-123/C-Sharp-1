using Xunit;
using System.Collections.Generic;

namespace SubstringHelperTests
{
    public class SubstringHelperTests
    {
        private readonly SubstringHelper helper;

        public SubstringHelperTests()
        {
            helper = new SubstringHelper();
        }

        // Test IsAlphabetic method
        [Fact]
        public void IsAlphabetic_ValidAlphabets_ReturnsTrue()
        {
            bool result = helper.IsAlphabetic("HelloWorld");
            Assert.True(result);
        }

        [Fact]
        public void IsAlphabetic_WithNumbers_ReturnsFalse()
        {
            bool result = helper.IsAlphabetic("Hello123");
            Assert.False(result);
        }

        [Fact]
        public void IsAlphabetic_WithSymbols_ReturnsFalse()
        {
            bool result = helper.IsAlphabetic("Hello@World");
            Assert.False(result);
        }

        [Fact]
        public void IsAlphabetic_EmptyString_ReturnsFalse()
        {
            bool result = helper.IsAlphabetic("");
            Assert.False(result);
        }

        // Test FindOccurrences method
        [Fact]
        public void FindOccurrences_SubstringExists_ReturnsCorrectCountAndPositions()
        {
            string mainStr = "abcdabcabd";
            string subStr = "ab";
            var (count, positions) = helper.FindOccurrences(mainStr, subStr);

            Assert.Equal(3, count);
            Assert.Equal(new List<int> { 0, 4, 7 }, positions);
        }

        [Fact]
        public void FindOccurrences_SubstringNotExists_ReturnsZeroAndEmptyList()
        {
            string mainStr = "abcdabcabd";
            string subStr = "xyz";
            var (count, positions) = helper.FindOccurrences(mainStr, subStr);

            Assert.Equal(0, count);
            Assert.Empty(positions);
        }

        // Test WriteResult method
        [Fact]
        public void WriteResult_CountGreaterThanZero_PrintsCorrectly()
        {
            int count = 2;
            var positions = new List<int> { 1, 3 };

            using (var sw = new System.IO.StringWriter())
            {
                System.Console.SetOut(sw);
                helper.WriteResult(count, positions);

                string expected = $"No. of times occured = 2{System.Environment.NewLine}" +
                                  $"Index positions = 1 3{System.Environment.NewLine}";

                Assert.Equal(expected, sw.ToString());
            }
        }

        [Fact]
        public void WriteResult_CountZero_PrintsSubstringNotFound()
        {
            int count = 0;
            var positions = new List<int>();

            using (var sw = new System.IO.StringWriter())
            {
                System.Console.SetOut(sw);
                helper.WriteResult(count, positions);

                string expected = $"Substring not found{System.Environment.NewLine}";
                Assert.Equal(expected, sw.ToString());
            }
        }
    }
}
