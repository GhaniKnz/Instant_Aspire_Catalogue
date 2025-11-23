namespace Aspire.WebApp;

using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

// on nettoie les claims keycloak pour avoir des roles "role" tout simples
public sealed class ClaimsTransformer : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity || !identity.IsAuthenticated)
        {
            return Task.FromResult(principal);
        }

        AddRealmRoles(identity);
        AddResourceRoles(identity);
        EnsureUserRole(identity);

        return Task.FromResult(principal);
    }

    private static void AddRealmRoles(ClaimsIdentity identity)
    {
        var realmAccess = identity.FindFirst("realm_access")?.Value;
        if (string.IsNullOrWhiteSpace(realmAccess))
        {
            return;
        }

        using var document = JsonDocument.Parse(realmAccess);
        if (!document.RootElement.TryGetProperty("roles", out var roles))
        {
            return;
        }

        foreach (var role in roles.EnumerateArray().Select(element => element.GetString()).Where(value => !string.IsNullOrWhiteSpace(value)))
        {
            AddRole(identity, role!);
        }
    }

    private static void EnsureUserRole(ClaimsIdentity identity)
    {
        // si le gars est co mais sans role, on lui colle "user" pour lire tranquille
        var hasRole = identity.Claims.Any(c => c.Type == ClaimTypes.Role || c.Type == "role");
        if (!hasRole)
        {
            AddRole(identity, Security.RoleNames.User);
        }
    }

    private static void AddResourceRoles(ClaimsIdentity identity)
    {
        var resourceAccess = identity.FindFirst("resource_access")?.Value;
        if (string.IsNullOrWhiteSpace(resourceAccess))
        {
            return;
        }

        using var document = JsonDocument.Parse(resourceAccess);
        foreach (var client in document.RootElement.EnumerateObject())
        {
            if (!client.Value.TryGetProperty("roles", out var roles))
            {
                continue;
            }

            foreach (var role in roles.EnumerateArray().Select(element => element.GetString()).Where(value => !string.IsNullOrWhiteSpace(value)))
            {
                AddRole(identity, role!);
            }
        }
    }

    private static void AddRole(ClaimsIdentity identity, string role)
    {
        if (identity.HasClaim("role", role))
        {
            return;
        }

        identity.AddClaim(new Claim("role", role));
    }
}
