namespace companyZITS.Api.Dtos
{
    public class DemoRequestDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ActivityType { get; set; }
        public string CompanyName { get; set; }
        public int ProgramId { get; set; }

    }
    public class DemoRequestPutDTO
    {
        public bool IsDone { get; set; }
        public int ProgramId { get; set; }
    }
}
