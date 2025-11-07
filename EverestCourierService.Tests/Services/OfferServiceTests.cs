using Moq;
using EverestCourierService.Models;
using EverestCourierService.Services;
using EverestCourierService.Repositories;

namespace EverestCourierService.Tests.Services
{
    public class OfferServiceTests
    {
        private readonly Mock<IOfferRepository> _mockRepository;
        private readonly OfferService _service;

        public OfferServiceTests()
        {
            _mockRepository = new Mock<IOfferRepository>();
            _service = new OfferService(_mockRepository.Object);
        }

        [Fact]
        public void CalculateDiscount_WithValidOffer_ReturnsCorrectDiscount()
        {
            // Arrange
            var package = new Package
            {
                Weight = 10,
                Distance = 100,
                OfferCode = "OFR003"
            };

            var offer = new Offer
            {
                Code = "OFR003",
                DiscountPercentage = 5,
                MinWeight = 10,
                MaxWeight = 150,
                MinDistance = 50,
                MaxDistance = 250
            };

            _mockRepository
                .Setup(r => r.GetOfferByCode("OFR003"))
                .Returns(offer);

            // Act
            var discount = _service.CalculateDiscount(package, 700);

            // Assert
            Assert.Equal(35, discount); // 5% of 700
        }

        [Fact]
        public void CalculateDiscount_WithInvalidOfferCode_ReturnsZero()
        {
            // Arrange
            var package = new Package
            {
                Weight = 10,
                Distance = 100,
                OfferCode = "INVALID"
            };

            _mockRepository
                .Setup(r => r.GetOfferByCode("INVALID"))
                .Returns((Offer?)null);  // ✅ Cast to nullable

            // Act
            var discount = _service.CalculateDiscount(package, 700);

            // Assert
            Assert.Equal(0, discount);
        }

        [Fact]
        public void CalculateDiscount_OfferCriteriaNotMet_ReturnsZero()
        {
            // Arrange
            var package = new Package
            {
                Weight = 5, // Below minimum weight
                Distance = 5,
                OfferCode = "OFR001"
            };

            var offer = new Offer
            {
                Code = "OFR001",
                DiscountPercentage = 10,
                MinWeight = 70,
                MaxWeight = 200,
                MinDistance = 0,
                MaxDistance = 200
            };

            _mockRepository
                .Setup(r => r.GetOfferByCode("OFR001"))
                .Returns(offer);

            // Act
            var discount = _service.CalculateDiscount(package, 175);

            // Assert
            Assert.Equal(0, discount);
        }

        [Theory]
        [InlineData("OFR001", 70, 100, true)]
        [InlineData("OFR001", 5, 5, false)]
        [InlineData("OFR002", 100, 100, true)]
        [InlineData("OFR003", 50, 150, true)]
        public void IsOfferValid_VariousScenarios_ReturnsExpectedResult(
            string offerCode, double weight, double distance, bool expected)
                {
                    // Arrange
                    var package = new Package
                    {
                        Weight = weight,
                        Distance = distance,
                        OfferCode = offerCode
                    };

                    var offers = new[]
                    {
                new Offer { Code = "OFR001", MinWeight = 70, MaxWeight = 200, MinDistance = 0, MaxDistance = 200 },
                new Offer { Code = "OFR002", MinWeight = 100, MaxWeight = 250, MinDistance = 50, MaxDistance = 150 },
                new Offer { Code = "OFR003", MinWeight = 10, MaxWeight = 150, MinDistance = 50, MaxDistance = 250 }
            };

            _mockRepository
                .Setup(r => r.GetOfferByCode(It.IsAny<string>()))
                .Returns<string>(code => offers.FirstOrDefault(o => o.Code == code));  // ✅ Remove explicit cast

            // Act
            var result = _service.IsOfferValid(offerCode, package);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
