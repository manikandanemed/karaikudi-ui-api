namespace karaikudi.DTO
{
    public class BusinessListDto
    {
        public long Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }

        // ✅ IMAGE
        public string? ImageUrl { get; set; }
    }


}
