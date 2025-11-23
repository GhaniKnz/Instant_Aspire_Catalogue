using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Aspire.ServiceDefaults;
using Aspire.WebApp;
using Aspire.WebApp.Clients;
using Aspire.WebApp.Components;
using Aspire.WebApp.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using TokenHandler = Aspire.WebApp.TokenHandler;
using Microsoft.AspNetCore.Components.Server;

var builder = WebApplication.CreateBuilder(args);

// on branche aspire + discovery + cache redis
builder.AddServiceDefaults();
builder.AddRedisOutputCache("cache");

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
// en dev je laisse les erreurs blazor bien verbeuses
builder.Services.Configure<CircuitOptions>(options => options.DetailedErrors = true);
builder.Services.AddAntiforgery();
builder.Services.AddAuthorization();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TokenHandler>();
builder.Services.AddScoped<GameStateService>();

builder.Services.AddTransient<IClaimsTransformation, ClaimsTransformer>();

builder
    .Services.AddHttpClient<IGameClient, GameClient>(client =>
    {
        client.BaseAddress = new("https+http://apiservice");
    })
    .AddHttpMessageHandler<TokenHandler>();

builder
    .Services.AddHttpClient<ITodoClient, TodoClient>(client =>
    {
        client.BaseAddress = new("https+http://apiservice");
    })
    .AddHttpMessageHandler<TokenHandler>();

// auth oidc maison
builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = "oidc";
    })
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddOpenIdConnect(
        "oidc",
        options =>
        {
            options.Authority = builder.Configuration["Authentication:OIDC:Authority"];
            options.ClientId = builder.Configuration["Authentication:OIDC:ClientId"];
            options.RequireHttpsMetadata = false;
            options.ResponseType = "code";
            options.SaveTokens = true;
            options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.CallbackPath = "/signin-oidc";
            options.SignedOutCallbackPath = "/signout-callback-oidc";
            options.UseTokenLifetime = true;
            options.MapInboundClaims = false;
            options.Scope.Add("api");
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                NameClaimType = "name",
                RoleClaimType = "role",
            };

            options.ClaimActions.MapAll();
        }
    );

builder.Services.ConfigureCookieOidc(
    CookieAuthenticationDefaults.AuthenticationScheme,
    "oidc",
    requestOfflineAccess: false
);
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.UseOutputCache();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.MapGroup("/authentication").MapLoginAndLogout();

app.Run();
