using EverestCourierService.Interfaces;
using EverestCourierService.Models;
using EverestCourierService.Repositories;

namespace EverestCourierService.Services
{
    public class OfferService : IOfferService
    {
        private readonly IOfferRepository _offerRepository;

        public OfferService(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        public double CalculateDiscount(Package package, double deliveryCost)
        {
            if (string.IsNullOrWhiteSpace(package.OfferCode))
            {
                return 0;
            }

            var offer = _offerRepository.GetOfferByCode(package.OfferCode);

            if (offer == null || !offer.IsApplicable(package))
            {
                return 0;
            }

            return (offer.DiscountPercentage / 100.0) * deliveryCost;
        }

        public bool IsOfferValid(string offerCode, Package package)
        {
            if (string.IsNullOrWhiteSpace(offerCode))
            {
                return false;
            }

            var offer = _offerRepository.GetOfferByCode(offerCode);
            return offer != null && offer.IsApplicable(package);
        }
    }
}
