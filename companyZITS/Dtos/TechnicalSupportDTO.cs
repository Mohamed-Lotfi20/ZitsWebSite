using companyZITS.Core.Models;
using companyZITS.EF.Helpers;

namespace companyZITS.Api.Dtos
{
    public class TechnicalSupportDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Discription { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int? MenuId { get; set; }
        public List<string?> Base64Images { get; set; }

    }
}
