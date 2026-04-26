using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Data.Entities
{
    public class EquipmentItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(64)]
        public string Name { get; set; }

        [MaxLength(255)]
        public string Description { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        public string ImageUrl { get; set; }

        [Required]
        public string Condition { get; set; }

        public ICollection<RentalRequestItem> RentalRequestItems { get; set; }
    }
}
