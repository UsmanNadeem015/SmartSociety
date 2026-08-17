namespace SmartSociety.Models
{
    public class MaintenanceBill
    {
        public int BillId { get; set; }

        public int FlatId { get; set; }

        public decimal AmountDue { get; set; }

        public DateTime DueDate { get; set; }

        public string PaymentStatus { get; set; } = "Pending";

        public decimal WaterCharges { get; set; }

        public decimal SecurityCharges { get; set; }

        public decimal RepairCharges { get; set; }

        public Flat? Flat { get; set; }
    }
}