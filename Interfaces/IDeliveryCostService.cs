using EverestCourierService.Models;

namespace EverestCourierService.Interfaces
{
    public interface IDeliveryCostService
    {
        double CalculateDeliveryCost(double baseCost, Package package);
        void CalculateCostAndDiscount(double baseCost, Package package);
    }
}
