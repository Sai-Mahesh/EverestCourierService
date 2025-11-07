namespace EverestCourierService.Models
{
    public class Package
    {
        public string Id { get; set; } = string.Empty;
        public double Weight { get; set; }
        public double Distance { get; set; }
        public string OfferCode { get; set; } = string.Empty;

        // Calculated properties
        public double DeliveryCost { get; set; }
        public double Discount { get; set; }
        public double TotalCost { get; set; }
        public double EstimatedDeliveryTime { get; set; }
    }
}
