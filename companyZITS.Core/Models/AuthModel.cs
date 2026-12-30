using System.Text.Json.Serialization;

namespace companyZITS.Core.Models
{
    public class AuthModel
    {
        public bool IsAuthenticated { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public int UserTypeId { get; set; }
        public int? UId { get; set; }
        public int? CityId { get; set; }
        public int? GovernmentId { get; set; }
        public string Token { get; set; }
        public string DefaultLang { get; set; }
        public bool? BusinessOwner { get; set; }
        public bool? IsAdmin { get; set; }

    }
    public class ClientUserModel
    {
        public string Message { get; set; }
        public bool IsAuthenticated { get; set; }
        public string FullName { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string Mobile { get; set; }
        public string? Mobile2 { get; set; }
        public int UserTypeId { get; set; }
        public int? UId { get; set; }
        public int? Id { get; set; }
        public string Token { get; set; }
        public int? AddressId { get; set; }

    }
}
