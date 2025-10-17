using System.ComponentModel.DataAnnotations;

namespace DotNetTraining.Dto
{
    public class UserDto
    {
        public string Name { get; set; }

        public string Email { get; set; }

        [MaxLength(100)]
        public string? Password { get; set; }
    }
}
