namespace companyZITS.Core.SearchModels
{
    public class NotificationSM
    {
        public int? Id { get; set; }
        public Nullable<int> UserId { get; set; }
        public Nullable<int> ScreenId { get; set; }
        public bool? IsReaded { get; set; }
    }
}
