using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class HWWSectionsDTO
    {
        public int Id {  get; set; }    
        public string Title_Ar { get; set; }
        public string Title_En { get; set; }
        public string Discription_Ar { get; set; }
        public string Discription_En { get; set; }
        public PhotoDTO? Photo { get; set; }

    }

    public class HWWSectionsPutDTO
    {
        public int Id { get; set; }
        public string Title_Ar { get; set; }
        public string Title_En { get; set; }
        public string Discription_Ar { get; set; }
        public string Discription_En { get; set; }

    }
}
