namespace SmartSociety.Models
{
    public class Flat
    {
        public int FlatId { get; set; }

        public string BlockName { get; set; } = string.Empty;

        public string FlatNumber { get; set; } = string.Empty;

        public string OccupancyType { get; set; } = string.Empty;

        public ICollection<Resident> Residents { get; set; } = new List<Resident>();

        public ICollection<MaintenanceBill> MaintenanceBills { get; set; } = new List<MaintenanceBill>();

        public ICollection<Visitor> Visitors { get; set; } = new List<Visitor>();
    }
}