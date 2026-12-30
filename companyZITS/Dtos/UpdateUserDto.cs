using System.ComponentModel.DataAnnotations;

namespace companyZITS.Api.Dtos
{
    public class UpdateUserDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "required")]
        public string Mobile { get; set; }


        [Required(ErrorMessage = "required")]
        public string Email { get; set; }

    }
}
