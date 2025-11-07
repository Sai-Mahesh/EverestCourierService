using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EverestCourierService.Models
{
    public class Offer
    {
        [Key]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [Range(0, 100)]
        public double DiscountPercentage { get; set; }

        [Required]
        public double MinWeight { get; set; }

        [Required]
        public double MaxWeight { get; set; }

        [Required]
        public double MinDistance { get; set; }

        [Required]
        public double MaxDistance { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidUntil { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public bool IsApplicable(Package package)
        {
            if (!IsActive)
                return false;

            var now = DateTime.UtcNow;
            if (ValidFrom.HasValue && now < ValidFrom.Value)
                return false;

            if (ValidUntil.HasValue && now > ValidUntil.Value)
                return false;

            return package.Weight >= MinWeight &&
                   package.Weight <= MaxWeight &&
                   package.Distance >= MinDistance &&
                   package.Distance <= MaxDistance;
        }
    }
}
