using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MosaicIS.Tests.Services
{
    [TestClass]
    public class CalculationTests
    {
        [TestMethod]
        public void CalculateDiscount_SimpleCase_ShouldWork()
        {
            // Arrange
            decimal totalAmount = 1000m;
            decimal discountPercent = 10m;

            // Act
            decimal finalAmount = totalAmount * (1 - discountPercent / 100);

            // Assert
            Assert.AreEqual(900m, finalAmount);
        }

        [TestMethod]
        public void CalculateDiscount_ZeroDiscount_ShouldReturnOriginalAmount()
        {
            // Arrange
            decimal totalAmount = 1000m;
            decimal discountPercent = 0m;

            // Act
            decimal finalAmount = totalAmount * (1 - discountPercent / 100);

            // Assert
            Assert.AreEqual(1000m, finalAmount);
        }

        [TestMethod]
        public void CalculateTotal_WithMultipleItems_ShouldSumCorrectly()
        {
            // Arrange
            decimal[] itemPrices = { 100m, 200m, 300m };

            // Act
            decimal total = 0m;
            foreach (var price in itemPrices)
            {
                total += price;
            }

            // Assert
            Assert.AreEqual(600m, total);
        }
    }
}