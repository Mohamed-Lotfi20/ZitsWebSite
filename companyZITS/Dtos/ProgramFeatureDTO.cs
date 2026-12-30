using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class ProgramFeatureDTO
    {
        public int Id { get; set; }

        [Required]
        public string Name_Ar { get; set; }
        public string Name_En { get; set; }
        public PhotoDTO? Photo { get; set; }

    }
    public class putProgramFeatureDTO
    {
        public int Id { get; set; }

        [Required]
        public string Name_Ar { get; set; }
        public string Name_En { get; set; }
    }
}
