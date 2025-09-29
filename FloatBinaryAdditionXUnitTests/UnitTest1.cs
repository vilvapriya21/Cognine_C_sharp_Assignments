namespace FloatBinaryAdditionXUnitTests_
{
    public class UnitTest1
    {
        [Fact]
        public void FloatBinaryAddition_FloatToBinary_ShouldReturn32BitString()
        {
            // Arrange
            var adder = new FloatBinaryAddition.FloatBinaryAddition();
            float number = 1.23f;
            // Act
            string binary = adder.FloatToBinary(number);
            // Assert
            Assert.Equal(32, binary.Length); // 32 bits
            Assert.Contains("1", binary); // there should be some 1s
        }
        private readonly FloatBinaryAddition.FloatBinaryAddition _adder = new FloatBinaryAddition.FloatBinaryAddition();
        [Fact]
        public void FloatToBinary_NumberGiven_Returns32BitString()
        {
            float number = 1.23f;
            string binary = _adder.FloatToBinary(number);
            Assert.Equal(32, binary.Length); // Ensure 32-bit representation
        }
        [Fact]
        public void BinaryToFloat_ValidBinary_ReturnsOriginalFloat()
        {
            float number = 1.23f;
            string binary = _adder.FloatToBinary(number);
            float result = _adder.BinaryToFloat(binary);
            Assert.True(Math.Abs(result - number) < 0.0001f); // Allow floating point precision error
        }
        [Theory]
        [InlineData(1.23f, 1.33f, 2.56f)]
        [InlineData(0f, 5.5f, 5.5f)]
        //[InlineData(-1f, 1f, 0f)]
        public void AddFloats_ValidNumbers_ReturnsCorrectSum(float a, float b, float expected)
        {
            float result = _adder.AddFloats(a, b);
            Assert.True(Math.Abs(result - expected) < 0.01f); // Allow small precision error
        }
        [Fact]
        public void AddFloats_ZeroAndNumber_ReturnsNumber()
        {
            float result = _adder.AddFloats(0f, 3.14f);
            Assert.True(Math.Abs(result - 3.14f) < 0.0001f);
        }
        //[Fact]
        //public void AddFloats_NegativeNumbers_ReturnsCorrectSum()
        //{
        //    float result = _adder.AddFloats(-2.5f, -3.5f);
        //    Assert.True(Math.Abs(result - (-6f)) < 0.0001f);
        //}
    }
}