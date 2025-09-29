namespace FloatBinnaryAdditionMSTests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void FloatBinaryAddition_FloatToBinary_ShouldReturn32BitString()
        {
            // Arrange
            var adder = new FloatBinaryAddition.FloatBinaryAddition();
            float number = 1.23f;
            // Act
            string binary = adder.FloatToBinary(number);
            // Assert
            Assert.AreEqual(32, binary.Length); // 32 bits
            Assert.IsTrue(binary.Contains("1")); // there should be some 1s
        }
    }
}

