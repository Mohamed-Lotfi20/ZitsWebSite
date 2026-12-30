using System.Text.Json.Serialization;

namespace companyZITS.Api.Dtos
{
    public class UpdateUserCartItemDTO:UserCartItemsDTO
    {
        public Nullable<int> Quantity { get; set; }

    }
}
