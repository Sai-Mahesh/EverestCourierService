using EverestCourierService.Interfaces;
using EverestCourierService.Models;

namespace EverestCourierService.Services
{
    public class DeliveryCostService : IDeliveryCostService
    {
        private readonly IOfferService _offerService;

        public DeliveryCostService(IOfferService offerService)
        {
            _offerService = offerService;
        }

        public double CalculateDeliveryCost(double baseCost, Package package)
        {
            // Formula: Base Delivery Cost + (Package Weight * 10) + (Distance * 5)
            return baseCost + (package.Weight * 10) + (package.Distance * 5);
        }

        public void CalculateCostAndDiscount(double baseCost, Package package)
        {
            var deliveryCost = CalculateDeliveryCost(baseCost, package);
            var discount = _offerService.CalculateDiscount(package, deliveryCost);

            package.DeliveryCost = deliveryCost;
            package.Discount = discount;
            package.TotalCost = deliveryCost - discount;
        }
    }
}
