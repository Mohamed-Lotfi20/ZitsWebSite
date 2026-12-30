using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class UsersDTO
    {
        public int Id { get; set; }
        public int UserTypeId { get; set; }
        public string FullName { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Password { get; set; }
        public string DefaultLang { get; set; }
        public Nullable<bool> IsInTop { get; set; }
        public PhotoDTO? Photo { get; set; }
        public int GovernmentId { get; set; }
        public int CityId { get; set; }
        public string? Address { get; set; }

    }
    public class UsersPutDTO
    {
        public int Id { get; set; }
        public int UserTypeId { get; set; }
        public string FullName { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
        [Phone(ErrorMessage = "Invalid mobile number format.")]
        public string Mobile { get; set; }
        [Required(ErrorMessage = "New password is required.")]
        public string DefaultLang { get; set; }
        public Nullable<bool> IsInTop { get; set; }
        public int GovernmentId { get; set; }
        public int CityId { get; set; }
        public string? Address { get; set; }
    }
    public class ChangePasswordDto
    {
        public int UserId { get; set; }
        public string Password { get; set; }
    }
    public class DeliveryCompanyDTO
    {
        public int Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string? LogoUrl { get; set; }

        public string? TaxNumber { get; set; }
        public string? CommercialRegister { get; set; }
        public string? BaseWebsiteUrl { get; set; }
        public string ContactPhone { get; set; }
        public string? AdminPhone { get; set; }
        public bool IsActive { get; set; }
        public byte IntegrationType { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AddDeliveryCompanyDTO
    {
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public AllowNullPhotoDTO? Logo { get; set; }

        public string? TaxNumber { get; set; }
        public string? CommercialRegister { get; set; }
        public string? BaseWebsiteUrl { get; set; }
        [Required]
        public string ContactPhone { get; set; }
        public string? AdminPhone { get; set; }
        public bool IsActive { get; set; } = true;
        public byte IntegrationType { get; set; }
    }

    public class UpdateDeliveryCompanyDTO
    {
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
        public string? NewPassword { get; set; }
        public AllowNullPhotoDTO? Logo { get; set; }

        public string? TaxNumber { get; set; }
        public string? CommercialRegister { get; set; }
        public string? BaseWebsiteUrl { get; set; }
        [Required]
        public string ContactPhone { get; set; }
        public string? AdminPhone { get; set; }
        public bool IsActive { get; set; }
        public byte IntegrationType { get; set; }
    }
}
