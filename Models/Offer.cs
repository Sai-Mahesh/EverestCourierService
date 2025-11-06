namespace EverestCourierService.Models
{
    public class Offer
    {
        public string Code { get; set; }
        public double DiscountPercentage { get; set; }
        public double MinWeight { get; set; }
        public double MaxWeight { get; set; }
        public double MinDistance { get; set; }
        public double MaxDistance { get; set; }

        public bool IsApplicable(Package package)
        {
            return package.Weight >= MinWeight &&
                   package.Weight <= MaxWeight &&
                   package.Distance >= MinDistance &&
                   package.Distance <= MaxDistance;
        }
    }
}
