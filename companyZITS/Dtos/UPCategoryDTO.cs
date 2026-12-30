using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class CategoryDTO
    {
        public int? Id { get; set; }
        public string Name_Ar { get; set; }
        public string Name_EN { get; set; }
        public AllowNullPhotoDTO? Photo { get; set; }
        public Nullable<bool> IsInTop5 { get; set; }
    }
}
