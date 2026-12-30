using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class ProfileDto
    {
        public string FullName { get; set; }
      
        public string DefaultLang { get; set; }
    }
}