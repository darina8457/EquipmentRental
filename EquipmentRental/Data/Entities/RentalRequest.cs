using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace EquipmentRental.Data.Entities
{
    public class RentalRequest
    {
        public int Id { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Comment { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        [Required]
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        public ICollection<RentalRequestItem> RentalRequestItems { get; set; }
    }
}
