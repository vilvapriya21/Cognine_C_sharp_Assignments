namespace LargestAdjacentProduct
{
    public class LargestProductTests
    {
        private readonly LargestProduct _largestProduct = new LargestProduct();
        [Theory]
        [InlineData("1234568987458744574664554", 8 * 9 * 8 * 7, "8 * 9 * 8 * 7 ")]
        [InlineData("1111", 1, "1 * 1 * 1 * 1 ")]
        [InlineData("9876543210", 9 * 8 * 7 * 6, "9 * 8 * 7 * 6 ")]
        [InlineData("4321", 4 * 3 * 2 * 1, "4 * 3 * 2 * 1 ")]
        public void FindMaxProduct_ValidNumberString_ReturnsMaxProductAndDigits(string numberString, int expectedMax, string expectedDigits)
        {
            // Arrange
            string resultDigits;
            // Act
            int maxProduct = _largestProduct.FindMaxProduct(numberString, out resultDigits);
            // Assert
            Assert.Equal(expectedMax, maxProduct);
            Assert.Equal(expectedDigits, resultDigits);
        }
        [Fact]
        public void FindMaxProduct_NumberStringWithMultipleMaxProducts_ReturnsLastOccurrence()
        {
            string numberString = "22223333";
            string expectedDigits = "3 * 3 * 3 * 3 "; // last occurrence of max product
            int expectedMax = 81;
            string resultDigits;
            int maxProduct = _largestProduct.FindMaxProduct(numberString, out resultDigits);
            Assert.Equal(expectedMax, maxProduct);
            Assert.Equal(expectedDigits, resultDigits);
        }
    }
}