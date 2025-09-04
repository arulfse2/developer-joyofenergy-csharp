using System.ComponentModel.DataAnnotations;

namespace JOIEnergy.DTO
{
    public class UsageCostDto
    {
        [Required, MinLength(1, ErrorMessage = "Smart meter ID cannot be empty")]
        public string SmartMeterId { get; set; }
        [Required, MinLength(1, ErrorMessage = "Price plan name cannot be empty")]
        public string PricePlanName { get; set; }
    }
}