using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class OurProgramDTO: OurProgramPutDTO
    {
        public PhotoDTO? Photo { get; set; }
    }
    public class OurProgramPhotoDTO
    {
        public string Base64String { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
    }

    public class OurProgramPutDTO
    {
        public int Id { get; set; }
        public int ProgramId { get; set; }
        public string Name_Ar { get; set; }
        public string Name_En { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public bool IsInTop { get; set; }
        public string? DownloadLink { get; set; }

    }
}
