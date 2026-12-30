using System.Text.Json.Serialization;

namespace companyZITS.Core.Models
{
    public partial class PhoneVerification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Phone { get; set; }
        public string LastCodeSent { get; set; }
        public System.DateTime LastCodeSentDate { get; set; }
        public bool IsVerified { get; set; }
        public Nullable<System.DateTime> VerifiedDate { get; set; }
        public int Attempts { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }
    }
}
