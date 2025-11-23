using System.IO;

var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

var sql = builder.AddSqlServer("sqldb").WithDataVolume().WithLifetime(ContainerLifetime.Persistent);

var database = sql.AddDatabase("myapp");

var keycloakThemePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "KeycloakTheme", "instant-aspire"));

if (!Directory.Exists(keycloakThemePath))
{
    Console.Error.WriteLine($"Warning: Keycloak theme path not found: {keycloakThemePath}");
}
else
{
    Console.WriteLine($"Keycloak theme path found: {keycloakThemePath}");
}
var keycloak = builder
    .AddKeycloak("keycloak", 8090)
    .WithRealmImport("./Realms")
    // on force l'import pour garder les mdp de demo au chaud
    .WithEnvironment("KC_IMPORT_STRATEGY", "OVERWRITE_EXISTING")
    // admin de secours pour reset les comptes si besoin
    .WithEnvironment("KEYCLOAK_ADMIN", "admin")
    .WithEnvironment("KEYCLOAK_ADMIN_PASSWORD", "admin")
    .WithBindMount(keycloakThemePath, "/opt/keycloak/themes/instant-aspire");

var apiService = builder
    .AddProject<Projects.Aspire_ApiService>("apiservice")
    .WithReference(keycloak)
    .WaitFor(keycloak)
    .WaitFor(database)
    .WithReference(database, "MyAppDb");

builder
    .AddProject<Projects.Aspire_WebApp>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(apiService)
    .WithReference(keycloak)
    .WaitFor(apiService)
    .WaitFor(keycloak);

builder.Build().Run();
