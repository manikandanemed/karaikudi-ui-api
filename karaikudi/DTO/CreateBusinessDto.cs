namespace karaikudi.DTO
{
    public class CreateBusinessDto
    {
        
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }

        // ✅ IMAGE NAME
        public string ImageUrl { get; set; }
    }

}
