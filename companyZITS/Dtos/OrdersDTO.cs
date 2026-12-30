using System.Text.Json.Serialization;

namespace companyZITS.Api.Dtos
{
    public class OrdersDTO
    {
        public int Id { get; set; }
        public DateTime? OrderDate { get; set; }
        public int GovernmentId { get; set; }
        public int CityId { get; set; }
        public string Address { get; set; }
        public string ClientPhone { get; set; }
        public decimal? Discount { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Notes { get; set; }

    }

}

