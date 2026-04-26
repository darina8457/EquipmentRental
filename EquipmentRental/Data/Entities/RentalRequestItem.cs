namespace EquipmentRental.Data.Entities

{
    public class RentalRequestItem
    {
        public int Id { get; set; }

        public int RentalRequestId { get; set; }
        public RentalRequest RentalRequest { get; set; }

        public int EquipmentItemId { get; set; }
        public EquipmentItem EquipmentItem { get; set; }

        public int Quantity { get; set; }

    }
}

