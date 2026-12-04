using System.ComponentModel.DataAnnotations;

namespace user_microservice.Dtos
{
    public class LoginInputDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}