namespace companyZITS.Api.Dtos
{
    public class ClientDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string ActivityName { get; set; }
        public string JobTitle_Ar { get; set; }
        public string JobTitle_En { get; set; }
        public string Phone { get; set; }
        public PhotoDTO? Photo { get; set; }

    }
    public class ClientPutDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string ActivityName { get; set; }
        public string JobTitle_Ar { get; set; }
        public string JobTitle_En { get; set; }
        public string Phone { get; set; }

    }
}
