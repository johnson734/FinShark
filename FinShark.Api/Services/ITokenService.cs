using FinShark.Api.Models;

namespace FinShark.Api.Services
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
