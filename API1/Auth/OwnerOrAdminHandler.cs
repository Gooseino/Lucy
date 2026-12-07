using Microsoft.AspNetCore.Authorization;

namespace API1.Auth
{
    public class OwnerOrAdminHandler : AuthorizationHandler<OwnerOrAdminRequirement, IUserOwned>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            OwnerOrAdminRequirement requirement,
            IUserOwned resource)
        {
            if (context.User.IsAdmin() || context.User.GetUserId() == resource.OwnerId)
                context.Succeed(requirement);
            else
                context.Fail(new AuthorizationFailureReason(this,
                    "Доступ разрешён только владельцу ресурса или администратору"));

            return Task.CompletedTask;
        }
    }
}
