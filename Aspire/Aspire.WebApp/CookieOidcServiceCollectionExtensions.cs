namespace Aspire.WebApp;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

internal static partial class CookieOidcServiceCollectionExtensions
{
    public static IServiceCollection ConfigureCookieOidc(
        this IServiceCollection services,
        string cookieScheme,
        string oidcScheme,
        bool requestOfflineAccess
    )
    {
        services.AddSingleton<CookieOidcRefresher>();
        services.AddOptions<CookieAuthenticationOptions>(cookieScheme).Configure<CookieOidcRefresher>((cookieOptions, refresher) =>
        {
            cookieOptions.Events.OnValidatePrincipal = context => refresher.ValidateOrRefreshCookieAsync(context, oidcScheme);
        });
        services.AddOptions<OpenIdConnectOptions>(oidcScheme).Configure(oidcOptions =>
        {
            if (requestOfflineAccess)
            {
                // on veut un refresh token pour tenir la session
                oidcOptions.Scope.Add(OpenIdConnectScope.OfflineAccess);
            }
            // on stocke les tokens en cookie
            oidcOptions.SaveTokens = true;
        });
        return services;
    }
}
