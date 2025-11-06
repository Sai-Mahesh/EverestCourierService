using EverestCourierService.Models;

namespace EverestCourierService.Interfaces
{
    public interface IOfferService
    {
        double CalculateDiscount(Package package, double deliveryCost);
        bool IsOfferValid(string offerCode, Package package);
    }
}
