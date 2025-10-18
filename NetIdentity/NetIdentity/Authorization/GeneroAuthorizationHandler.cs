using Microsoft.AspNetCore.Authorization;

namespace NetIdentity.Authorization
{
    public class GeneroAuthorizationHandler : AuthorizationHandler<GeneroRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            GeneroRequirement requirement)
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                return Task.CompletedTask;
            }

            var generoClaim = context.User.FindFirst("Genero");
            if (generoClaim != null)
            {
                foreach (var generoPermitido in requirement.GenerosPermitidos)
                {
                    if (generoClaim.Value.Equals(generoPermitido, StringComparison.OrdinalIgnoreCase))
                    {
                        context.Succeed(requirement);
                        break;
                    }
                }
            }

            return Task.CompletedTask;
        }
    }
}
