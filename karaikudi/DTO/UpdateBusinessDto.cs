namespace karaikudi.DTO
{
    public class UpdateBusinessDto
    {
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }

        // ✅ OPTIONAL IMAGE
        public string? ImageUrl { get; set; }
    }

}
