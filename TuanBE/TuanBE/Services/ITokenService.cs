using TuanBE.Models.Entities;

namespace TuanBE.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}

