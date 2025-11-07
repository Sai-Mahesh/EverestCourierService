namespace EverestCourierService.Models.DTOs
{
    public class DeliveryRequest
    {
        public double BaseDeliveryCost { get; set; }
        public int NumberOfPackages { get; set; }
        public List<PackageInput> Packages { get; set; } = new();
        public int? NumberOfVehicles { get; set; }
        public double? MaxSpeed { get; set; }
        public double? MaxCarriableWeight { get; set; }

    }

    public class PackageInput
    {
        public string PackageId { get; set; } = string.Empty;
        public double Weight { get; set; }
        public double Distance { get; set; }
        public string OfferCode { get; set; } = string.Empty;
    }
}
