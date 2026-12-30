namespace companyZITS.Api.Dtos
{
    public class PaymentDTO
    {
        public int Id { get; set; }
        public int PaymentStatusId { get; set; }
        public int PaymentMethodId { get; set; }
        public int OrderId { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public string TransactionID { get; set; }
    }
}
