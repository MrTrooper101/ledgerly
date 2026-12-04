using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Ledgerly.Api.Services;

public interface ICurrentUserService
{
    bool TryGetUserId(out Guid userId);
}

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public bool TryGetUserId(out Guid userId)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        var subject = principal?.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out userId);
    }
}
