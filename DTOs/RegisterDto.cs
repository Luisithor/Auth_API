using System.ComponentModel.DataAnnotations;

namespace AuthApi.DTOs
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public List <string> Roles { get; set; }
    }
}
