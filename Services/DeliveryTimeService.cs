using EverestCourierService.Models;
using EverestCourierService.Services.Interfaces;

namespace EverestCourierService.Services
{
    public class DeliveryTimeService : IDeliveryTimeService
    {
        public void CalculateDeliveryTimes(List<Package> packages, int numberOfVehicles, double maxSpeed, double maxWeight)
        {
            var vehicles = InitializeVehicles(numberOfVehicles, maxSpeed, maxWeight);
            var remainingPackages = new List<Package>(packages);

            while (remainingPackages.Any())
            {
                // Get the vehicle that will be available first
                var vehicle = vehicles.OrderBy(v => v.AvailableAt).First();

                // Find the best shipment for this vehicle
                var shipment = FindBestShipment(remainingPackages, vehicle.MaxWeight);

                if (shipment == null || !shipment.Packages.Any())
                {
                    break; // No valid shipment found
                }

                // Calculate delivery time for each package in the shipment
                foreach (var package in shipment.Packages)
                {
                    var deliveryTime = vehicle.AvailableAt + (package.Distance / vehicle.Speed);
                    package.EstimatedDeliveryTime = Math.Round(deliveryTime, 2);
                    remainingPackages.Remove(package);
                }

                // Update vehicle availability (round trip time)
                var roundTripTime = (2 * shipment.MaxDistance) / vehicle.Speed;
                vehicle.AvailableAt += roundTripTime;
            }
        }

        private List<Vehicle> InitializeVehicles(int count, double speed, double maxWeight)
        {
            var vehicles = new List<Vehicle>();
            for (int i = 0; i < count; i++)
            {
                vehicles.Add(new Vehicle
                {
                    Id = i + 1,
                    Speed = speed,
                    MaxWeight = maxWeight,
                    AvailableAt = 0
                });
            }
            return vehicles;
        }

        private Shipment FindBestShipment(List<Package> packages, double maxWeight)
        {
            // Generate all possible shipment combinations
            var possibleShipments = GeneratePossibleShipments(packages, maxWeight);

            if (!possibleShipments.Any())
            {
                return null;
            }

            // Apply selection criteria:
            // 1. Maximum number of packages
            // 2. Heavier shipment if same number of packages
            // 3. Shipment that can be delivered first (minimum max distance)

            var bestShipment = possibleShipments
                .OrderByDescending(s => s.PackageCount)
                .ThenByDescending(s => s.TotalWeight)
                .ThenBy(s => s.MaxDistance)
                .First();

            return bestShipment;
        }

        private List<Shipment> GeneratePossibleShipments(List<Package> packages, double maxWeight)
        {
            var shipments = new List<Shipment>();

            // Generate all possible combinations
            for (int i = 1; i <= packages.Count; i++)
            {
                var combinations = GetCombinations(packages, i);

                foreach (var combination in combinations)
                {
                    var shipment = new Shipment { Packages = combination.ToList() };

                    if (shipment.TotalWeight <= maxWeight)
                    {
                        shipments.Add(shipment);
                    }
                }
            }

            return shipments;
        }

        private IEnumerable<IEnumerable<T>> GetCombinations<T>(List<T> list, int length)
        {
            if (length == 1) return list.Select(t => new T[] { t });

            return GetCombinations(list, length - 1)
                .SelectMany(t => list.Where(e => !t.Contains(e)),
                    (t1, t2) => t1.Concat(new T[] { t2 }));
        }
    }
}
