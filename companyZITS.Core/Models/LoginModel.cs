using System.ComponentModel.DataAnnotations;

namespace companyZITS.Core.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Email is required")]
        public string Mobile { get; set; }
        [Required(ErrorMessage = "Passwored is required")]
        public string Password { get; set; }
    }
}
