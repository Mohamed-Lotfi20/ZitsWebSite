namespace companyZITS.Api.Dtos
{
    public class ReviewsDTO
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string ClientAddress { get; set; }
        public string ActivityType { get; set; }
        public string SoftwareName { get; set; }
        public PhotoDTO? Photo { get; set; }

    }
    public class ReviewsPutDTO
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string ClientAddress { get; set; }
        public string ActivityType { get; set; }
        public string SoftwareName { get; set; }
    }
}
