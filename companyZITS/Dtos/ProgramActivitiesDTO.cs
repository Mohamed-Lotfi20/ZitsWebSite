using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class ProgramActivitiesDTO
    {
        public int Id { get; set; }

        public string Name_Ar { get; set; }
        public string Name_En { get; set; }
        public AllowNullPhotoDTO? Photo { get; set; }

    }


}
