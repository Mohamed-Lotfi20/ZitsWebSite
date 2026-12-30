using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.ModelDto
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "FullName is Required")]
        public string FullName { get; set; }


        [Phone(ErrorMessage = "Invalid Mobile Number.")]
        public string? Mobile { get; set; }

        [Phone(ErrorMessage = "Invalid Mobile Number.")]
        public string? Mobile2 { get; set; }

        [Required(ErrorMessage = "New password is required.")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^.{6,}$", ErrorMessage = "Password must be longer than 6 characters.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [RegularExpression(@"^(?=.{6,20}$)(?![0-9]+$)(?!.*@)[a-zA-Z0-9._]+$", ErrorMessage = "Username must be 6-20 characters, letters/numbers/._ only, not an email or all numbers")]
        public string Username { get; set; }


        [EmailAddress(ErrorMessage = "Email Is InVlid")]
        [Required(ErrorMessage = "Email Is Required")]
        public string Email { get; set; }

        [Required]
        public string DefaultLang { get; set; }

        public string? PhotoURL { get; set; }

        public int GovernmentId { get; set; }

        public int CityId { get; set; }

        public string? Address { get; set; }
    }
}
