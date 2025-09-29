namespace SubstringCountAndPositionsApp
{
    public class SubstringCountTests
    {
        private readonly SubstringCount _substringCount;
        public SubstringCountTests()
        {
            // Arrange common dependency
            _substringCount = new SubstringCount();
        }
        [Fact]
        public void FindPositionsAndCount_SubstringPresent_ReturnsCorrectCountAndPositions()
        {
            // Arrange
            string mainString = "abracadabra";
            string target = "abra";
            int expectedCount = 2;
            string expectedPositions = "0, 7";
            // Act
            var result = _substringCount.FindPositionsAndCount(mainString, target);
            // Assert
            Assert.Equal(expectedCount, result.Count);
            Assert.Equal(expectedPositions, result.Positions);
        }
        [Fact]
        public void FindPositionsAndCount_SubstringNotPresent_ReturnsZeroAndEmptyPositions()
        {
            // Arrange
            string mainString = "abracadabra";
            string target = "xyz";
            int expectedCount = 0;
            string expectedPositions = "";
            // Act
            var result = _substringCount.FindPositionsAndCount(mainString, target);
            // Assert
            Assert.Equal(expectedCount, result.Count);
            Assert.Equal(expectedPositions, result.Positions);
        }
        [Fact]
        public void FindPositionsAndCount_SubstringAtStartAndEnd_ReturnsAllPositions()
        {
            // Arrange
            string mainString = "testtest";
            string target = "test";
            int expectedCount = 2;
            string expectedPositions = "0, 4";
            // Act
            var result = _substringCount.FindPositionsAndCount(mainString, target);
            // Assert
            Assert.Equal(expectedCount, result.Count);
            Assert.Equal(expectedPositions, result.Positions);
        }
        [Fact]
        public void FindPositionsAndCount_OverlappingSubstring_ReturnsNonOverlappingOccurrences()
        {
            // Arrange
            string mainString = "aaaaa";
            string target = "aa";
            int expectedCount = 2; // non-overlapping: "aa" at 0 and "aa" at 2
            string expectedPositions = "0, 2";
            // Act
            var result = _substringCount.FindPositionsAndCount(mainString, target);
            // Assert
            Assert.Equal(expectedCount, result.Count);
            Assert.Equal(expectedPositions, result.Positions);
        }
    }
}