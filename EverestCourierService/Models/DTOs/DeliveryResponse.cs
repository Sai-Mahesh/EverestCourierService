namespace EverestCourierService.Models.DTOs
{
    public class DeliveryResponse
    {
        public List<PackageResult> Results { get; set; } = new List<PackageResult>();
    }
}
