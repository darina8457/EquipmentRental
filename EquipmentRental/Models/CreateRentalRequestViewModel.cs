using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models
{
    public class CreateRentalRequestViewModel
    {
        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Comment { get; set; }

        public List<int> SelectedEquipmentIds { get; set; }

        public List<int> Quantities { get; set; }
    }
}
