namespace companyZITS.Core.SearchModels
{
    public class OrderSM: MyOrderSM
    {
        public int? UserId { get; set; }

    }
    public class MyOrderSM
    {
        public int? Id { get; set; }
        public int? OrderStutusId { get; set; }
        public int? GovernmentId { get; set; }
        public int? CityId { get; set; }
    }
}
