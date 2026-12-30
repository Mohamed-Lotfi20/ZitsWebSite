using companyZITS.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class UsersClientDTO
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Mobile is required.")]
        [Phone(ErrorMessage = "Invalid mobile number format.")]
        [StringLength(11, ErrorMessage = "Mobile number cannot exceed 11 characters.")]
        public string Mobile { get; set; }

        [Phone(ErrorMessage = "Invalid mobile number format.")]
        [StringLength(11, ErrorMessage = "Mobile number cannot exceed 11 characters.")]
        public string? Mobile2 { get; set; }
       
        [Required(ErrorMessage = "GovernmentId is required.")]
        public int GovernmentId { get; set; }
       
        [Required(ErrorMessage = "CityId is required.")]      
        public int CityId { get; set; }
        public string Address { get; set; }

        public string Fullname { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "New password is required.")]
        [DataType(DataType.Password)]
        [StringLength(50, ErrorMessage = "The password must be between {2} and {1} characters.", MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&#])[A-Za-z\d@$!%*?&#]{8,}$", ErrorMessage = "Password must be at least 8 characters, including uppercase, lowercase, number, and special character.")]
        public string Password { get; set; }
    }
    public class PutUsersClientDTO
    {
        public string Fullname { get; set; }

        [Phone(ErrorMessage = "Invalid mobile number format.")]
        [StringLength(11, ErrorMessage = "Mobile number cannot exceed 11 characters.")]
        public string? Mobile2 { get; set; }

        [Required(ErrorMessage = "New password is required.")]
        [DataType(DataType.Password)]
        [StringLength(50, ErrorMessage = "The password must be between {2} and {1} characters.", MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&#])[A-Za-z\d@$!%*?&#]{8,}$", ErrorMessage = "Password must be at least 8 characters, including uppercase, lowercase, number, and special character.")]
        public string Password { get; set; }
    }

}
