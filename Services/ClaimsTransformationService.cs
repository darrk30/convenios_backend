using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Newtonsoft.Json;
using wsConvenios.Help;
using System.Data;
using wsConvenios.Repositories;

namespace wsConvenios.Services
{
    public class ClaimsTransformationService: IClaimsTransformation
    {
        private readonly IPersonaRepository _personaRepository;

        public ClaimsTransformationService(IPersonaRepository personaRepository)
        {
            this._personaRepository = personaRepository;
        }
        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            if (principal.Identity?.IsAuthenticated != true)
            {
                return principal;
            }

            var keycloakRolesClaimValue = principal.FindFirstValue("resource_access");
            if (keycloakRolesClaimValue == null)
            {
                return principal;
            }

            var roles = JsonConvert.DeserializeObject<KeycloakRoles>(keycloakRolesClaimValue)?.appConvenioRoles.roles;

            if (roles is null || roles.Length == 0)
            {
                return principal;
            }

            var emailItp = principal.FindFirstValue(ClaimTypes.Email);

            if (emailItp is not null)
            {
                var persona = await _personaRepository.GetByEmailItpAsync(emailItp);
                if (persona is not null)
                {
                    var personaIdClaimValue = persona.idePersona.ToString();
                    if (!principal.HasClaim("personaId", personaIdClaimValue))
                    {
                        ((ClaimsIdentity)principal.Identity).AddClaim(new Claim("personaId", personaIdClaimValue));
                    }
                }
            }

            foreach (var role in roles)
            {
                if (role == "permitido_appConvenios")
                {
                    continue;
                }                

                if (!principal.HasClaim(ClaimTypes.Role, role))
                {
                    ((ClaimsIdentity)principal.Identity).AddClaim(new Claim(ClaimTypes.Role, role));
                }
            }

            return principal;
        }
    }
}
