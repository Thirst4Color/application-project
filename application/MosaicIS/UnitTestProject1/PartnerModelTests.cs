using Microsoft.VisualStudio.TestTools.UnitTesting;
using MosaicIS.Tests.TestModels;

namespace MosaicIS.Tests.Models
{
    [TestClass]
    public class PartnerTests
    {
        [TestMethod]
        public void Partner_CreateInstance_ShouldWork()
        {
            // Arrange & Act
            var partner = new TestPartner();

            // Assert
            Assert.IsNotNull(partner);
        }

        [TestMethod]
        public void Partner_SetProperties_ShouldStoreValues()
        {
            // Arrange
            var partner = new TestPartner();

            // Act
            partner.PartnerID = 123;
            partner.CompanyName = "ООО Тест";
            partner.Rating = 8;

            // Assert
            Assert.AreEqual(123, partner.PartnerID);
            Assert.AreEqual("ООО Тест", partner.CompanyName);
            Assert.AreEqual(8, partner.Rating);
        }

        [TestMethod]
        public void Partner_DefaultValues_ShouldBeZeroOrNull()
        {
            // Arrange & Act
            var partner = new TestPartner();

            // Assert
            Assert.AreEqual(0, partner.PartnerID);
            Assert.AreEqual(0, partner.Rating);
            Assert.IsNull(partner.CompanyName);
        }
    }
}