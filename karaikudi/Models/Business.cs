namespace karaikudi.Models
{
    public class Business
    {
        public long Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }
        public bool IsActive { get; set; }

        // ✅ NEW
        public string? ImageUrl { get; set; }

        public Category Category { get; set; }
    }

}
