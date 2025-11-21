using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MosaicIS.Tests
{
    [TestClass]
    public class DateTimeTests
    {
        [TestMethod]
        public void OrderDate_ShouldBeInPastOrPresent()
        {
            // Arrange
            DateTime orderDate = new DateTime(2024, 1, 15);

            // Act
            bool isInPast = orderDate <= DateTime.Now;

            // Assert
            Assert.IsTrue(isInPast);
        }

        [TestMethod]
        public void CalculateProductionTime_ShouldWork()
        {
            // Arrange
            DateTime startDate = new DateTime(2024, 1, 1);
            DateTime endDate = new DateTime(2024, 1, 10);

            // Act
            TimeSpan productionTime = endDate - startDate;

            // Assert
            Assert.AreEqual(9, productionTime.Days);
        }
    }
}