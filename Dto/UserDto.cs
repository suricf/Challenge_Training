using System.ComponentModel.DataAnnotations;

namespace DotNetTraining.Dto
{
    public class UserDto
    {
        public string Name { get; set; }

        public string Email { get; set; }

        // Password có thể để trống nếu không muốn đổi mật khẩu khi update
        [MaxLength(100)]
        public string? Password { get; set; }
    }
}
