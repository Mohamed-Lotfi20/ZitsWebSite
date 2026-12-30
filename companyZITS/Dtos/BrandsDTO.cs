using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class BrandsDTO
    {
        public int Id { get; set; }
        public string? Name_Ar { get; set; }
        public string? Name_En { get; set; }
        public PhotoDTO? Photo { get; set; }   
    }
    public class BrandsPutDTO
    {
        public int Id { get; set; }
        public string? Name_Ar { get; set; }
        public string? Name_En { get; set; }
    }
}
