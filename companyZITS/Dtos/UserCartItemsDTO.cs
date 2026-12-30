using System.Text.Json.Serialization;

namespace companyZITS.Api.Dtos
{
    public class UserCartItemsDTO
    {
        public int? ProductId { get; set; }
        public int? PackageId { get; set; }
    }
}
