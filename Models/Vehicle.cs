namespace EverestCourierService.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public double MaxWeight { get; set; }
        public double Speed { get; set; }
        public double AvailableAt { get; set; } = 0; // Time when vehicle returns
    }
}
