namespace companyZITS.Api.Dtos
{
    public class UserDevicesDTO
    {
        public int Id { get; set; }
        public string FCM { get; set; }
        public Nullable<System.DateTime> LastLoginTime { get; set; }
        public Nullable<bool> IsLogined { get; set; }
        public string DeviceName { get; set; }
        public string DeviceModel { get; set; }
        public string Address { get; set; }
        public string IPAddress { get; set; }
    }
}
