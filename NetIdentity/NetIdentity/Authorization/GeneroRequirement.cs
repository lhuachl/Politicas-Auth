using Microsoft.AspNetCore.Authorization;

namespace NetIdentity.Authorization
{
    public class GeneroRequirement : IAuthorizationRequirement
    {
        public string[] GenerosPermitidos { get; }

        public GeneroRequirement(params string[] generosPermitidos)
        {
            GenerosPermitidos = generosPermitidos;
        }
    }
}
