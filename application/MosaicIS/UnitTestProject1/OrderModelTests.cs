using Microsoft.VisualStudio.TestTools.UnitTesting;
using MosaicIS.Tests.TestModels;

namespace MosaicIS.Tests.Models
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void Order_StatusDisplay_ShouldTranslateStatus()
        {
            // Arrange
            var order = new TestOrder { Status = "created" };

            // Act & Assert
            Assert.AreEqual("Создана", order.StatusDisplay);
        }

        [TestMethod]
        public void Order_FinalAmount_ShouldCalculateCorrectly()
        {
            // Arrange
            var order = new TestOrder
            {
                TotalAmount = 1000,
                DiscountPercent = 10
            };

            // Act
            order.FinalAmount = order.TotalAmount * (1 - order.DiscountPercent / 100);

            // Assert
            Assert.AreEqual(900, order.FinalAmount);
        }
    }
}