using EverestCourierService.Models;

namespace EverestCourierService.Services.Interfaces
{
    public interface IDeliveryTimeService
    {
        void CalculateDeliveryTimes(List<Package> packages, int numberOfVehicles, double maxSpeed, double maxWeight);
    }
}
