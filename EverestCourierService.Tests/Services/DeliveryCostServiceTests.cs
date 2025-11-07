using Moq;
using EverestCourierService.Models;
using EverestCourierService.Services;
using EverestCourierService.Interfaces;

namespace EverestCourierService.Tests.Services
{
    public class DeliveryCostServiceTests
    {
        private readonly Mock<IOfferService> _mockOfferService;
        private readonly DeliveryCostService _service;

        public DeliveryCostServiceTests()
        {
            _mockOfferService = new Mock<IOfferService>();
            _service = new DeliveryCostService(_mockOfferService.Object);
        }

        [Fact]
        public void CalculateDeliveryCost_WithValidInput_ReturnsCorrectCost()
        {
            // Arrange
            double baseCost = 100;
            var package = new Package
            {
                Id = "PKG1",
                Weight = 5,
                Distance = 5
            };

            // Act
            var result = _service.CalculateDeliveryCost(baseCost, package);

            // Assert
            // Expected: 100 + (5 * 10) + (5 * 5) = 175
            Assert.Equal(175, result);
        }

        [Fact]
        public void CalculateCostAndDiscount_WithValidOffer_AppliesDiscount()
        {
            // Arrange
            double baseCost = 100;
            var package = new Package
            {
                Id = "PKG3",
                Weight = 10,
                Distance = 100,
                OfferCode = "OFR003"
            };

            _mockOfferService
                .Setup(s => s.CalculateDiscount(package, 700))
                .Returns(35);

            // Act
            _service.CalculateCostAndDiscount(baseCost, package);

            // Assert
            Assert.Equal(700, package.DeliveryCost);
            Assert.Equal(35, package.Discount);
            Assert.Equal(665, package.TotalCost);
        }

        [Fact]
        public void CalculateCostAndDiscount_WithInvalidOffer_NoDiscount()
        {
            // Arrange
            double baseCost = 100;
            var package = new Package
            {
                Id = "PKG1",
                Weight = 5,
                Distance = 5,
                OfferCode = "OFR001"
            };

            _mockOfferService
                .Setup(s => s.CalculateDiscount(package, 175))
                .Returns(0);

            // Act
            _service.CalculateCostAndDiscount(baseCost, package);

            // Assert
            Assert.Equal(175, package.DeliveryCost);
            Assert.Equal(0, package.Discount);
            Assert.Equal(175, package.TotalCost);
        }
    }
}
