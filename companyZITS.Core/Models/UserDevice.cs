namespace companyZITS.Core.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public partial class UserDevice
    {
        public int Id { get; set; }
        public Nullable<int> UserId { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public string? FCM { get; set; }
        public Nullable<System.DateTime> LastLoginTime { get; set; }
        public Nullable<bool> IsLogin { get; set; }
        public Nullable<int> AppId { get; set; }
        [JsonIgnore]
        public virtual User? User { get; set; }
    }
}
