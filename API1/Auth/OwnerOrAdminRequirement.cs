using Microsoft.AspNetCore.Authorization;

namespace API1.Auth
{
    public class OwnerOrAdminRequirement : IAuthorizationRequirement
    {
    }
}
