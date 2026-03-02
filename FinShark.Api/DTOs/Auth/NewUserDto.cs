using System.ComponentModel.DataAnnotations;

namespace FinShark.Api.DTOs.Auth
{
    public class NewUserDto
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
    }
}
