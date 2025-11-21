using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MosaicIS.Tests
{
    [TestClass]
    public class SanityCheckTests
    {
        [TestMethod]
        public void OnePlusOne_ShouldEqualTwo()
        {
            // Arrange
            int a = 1;
            int b = 1;

            // Act
            int result = a + b;

            // Assert
            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void True_ShouldBeTrue()
        {
            // Arrange & Act & Assert
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void StringConcatenation_ShouldWork()
        {
            // Arrange
            string part1 = "Hello";
            string part2 = "World";

            // Act
            string result = part1 + " " + part2;

            // Assert
            Assert.AreEqual("Hello World", result);
        }
    }
}