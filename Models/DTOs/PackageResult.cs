namespace EverestCourierService.Models.DTOs
{
    public class PackageResult
    {
        public string PackageId { get; set; }
        public double Discount { get; set; }
        public double TotalCost { get; set; }

        public override string ToString()
        {
            return $"{PackageId} {Discount} {TotalCost}";
        }
    }
}
