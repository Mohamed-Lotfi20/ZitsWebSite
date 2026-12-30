using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.ModelDto.AuthDTO
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Mobile is required")]
        public string Mobile { get; set; }
        [Required(ErrorMessage = "Passwored is required")]
        public string Password { get; set; }
    }
}
