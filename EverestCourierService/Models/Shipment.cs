namespace EverestCourierService.Models
{
    public class Shipment
    {
        public List<Package> Packages { get; set; } = new List<Package>();
        public double TotalWeight => Packages.Sum(p => p.Weight);
        public double MaxDistance => Packages.Any() ? Packages.Max(p => p.Distance) : 0;
        public int PackageCount => Packages.Count;
    }
}
