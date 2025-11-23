using System.Linq;
using Aspire.ApiService;
using Aspire.Microsoft.EntityFrameworkCore.SqlServer;
using Aspire.Persistence;
using Aspire.ServiceDefaults;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ici on branche les defaults aspire + disco
builder.AddServiceDefaults();

builder.AddSqlServerDbContext<MyAppContext>("MyAppDb");

// ici on cable les middlewares api
builder.Services.AddProblemDetails();
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(
        JwtBearerDefaults.AuthenticationScheme,
        options =>
        {
            options.Authority = builder.Configuration["Authentication:OIDC:Authority"];
            options.Audience = builder.Configuration["Authentication:OIDC:Audience"];
            options.RequireHttpsMetadata = false; // on reste en http en dev
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                NameClaimType = "name", // on map le nom tout simple
                RoleClaimType = "role", // idem pour les roles
            };
            options.MapInboundClaims = false; // on garde les claims brutes
        }
    );
builder.Services.AddAuthorization();

var app = builder.Build();

// pipeline basique api
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();

app.MapEndpoints();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<MyAppContext>();
    var executionStrategy = context.Database.CreateExecutionStrategy();

    await executionStrategy.ExecuteAsync(async () =>
    {
        var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
        if (!appliedMigrations.Any())
        {
            // si base bricolée sans migr, on reset et on relance propre
            await context.Database.EnsureDeletedAsync();
        }

        await context.Database.MigrateAsync();

        if (!await context.Games.AnyAsync())
        {
            context.Games.AddRange(GetSeedGames());
            await context.SaveChangesAsync();
        }
    });
}

app.Run();

static IEnumerable<Game> GetSeedGames() => Array.Empty<Game>();
