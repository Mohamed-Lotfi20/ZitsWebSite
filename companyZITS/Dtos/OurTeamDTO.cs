namespace companyZITS.Api.Dtos
{
    public class OurTeamDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public PhotoDTO? Photo { get; set; }

    }

    public class OurTeamPutDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }

    }
}
