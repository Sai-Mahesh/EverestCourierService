namespace EverestCourierService.Models.DTOs
{
    public class PackageResult
    {
        public string PackageId { get; set; } = string.Empty;
        public double Discount { get; set; }
        public double TotalCost { get; set; }
        public double? EstimatedDeliveryTime { get; set; }

        public override string ToString()
        {
            if (EstimatedDeliveryTime.HasValue)
            {
                return $"{PackageId} {Discount} {TotalCost} {EstimatedDeliveryTime:F2}";
            }
            return $"{PackageId} {Discount} {TotalCost}";
        }
    }
}
