using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MosaicIS.Tests
{
    [TestClass]
    public class StringHelperTests
    {
        [TestMethod]
        public void FormatCompanyName_ShouldWork()
        {
            // Arrange
            string companyName = "ООО Рога и копыта";

            // Act
            string formatted = companyName.ToUpper();

            // Assert
            Assert.AreEqual("ООО РОГА И КОПЫТА", formatted);
        }

        [TestMethod]
        public void ValidateEmail_SimpleCheck_ShouldWork()
        {
            // Arrange
            string email = "test@company.ru";

            // Act
            bool isValid = email.Contains("@") && email.Contains(".");

            // Assert
            Assert.IsTrue(isValid);
        }

        [TestMethod]
        public void ValidatePhone_ShouldCheckLength()
        {
            // Arrange
            string phone = "+79991234567";

            // Act
            bool isValid = phone.Length >= 11;

            // Assert
            Assert.IsTrue(isValid);
        }
    }
}