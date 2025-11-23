namespace Aspire.TestProject.Helpers;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

internal static class KeycloakTokenHelper
{
    private const string TokenEndpoint = "/realms/myapp/protocol/openid-connect/token";
    private const string ClientId = "front";
    private const string Scope = "openid profile email api";
    private const string AdminClientId = "admin-cli";
    private const string AdminUsername = "admin";
    private const string AdminPassword = "admin";

    private static readonly HashSet<string> ResetUsers = new(StringComparer.OrdinalIgnoreCase);

    public static async Task<string> GetUserTokenAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        if (GlobalSetup.App is null)
        {
            throw new InvalidOperationException("Distributed app host not initialized.");
        }

        using var httpClient = GlobalSetup.App.CreateHttpClient("keycloak");

        await EnsurePasswordAsync(httpClient, username, password, cancellationToken);

        var payload = new Dictionary<string, string?>
        {
            ["grant_type"] = "password",
            ["client_id"] = ClientId,
            ["username"] = username,
            ["password"] = password,
            ["scope"] = Scope,
        };

        using var response = await httpClient.PostAsync(TokenEndpoint, new FormUrlEncodedContent(payload), cancellationToken);
        response.EnsureSuccessStatusCode();

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: cancellationToken);
        return tokenResponse?.AccessToken ?? throw new InvalidOperationException("Failed to resolve access_token from Keycloak response.");
    }

    private static async Task EnsurePasswordAsync(HttpClient httpClient, string username, string password, CancellationToken cancellationToken)
    {
        lock (ResetUsers)
        {
            if (!ResetUsers.Add(username))
            {
                return;
            }
        }

        var adminToken = await RequestAdminTokenAsync(httpClient, cancellationToken);
        if (string.IsNullOrWhiteSpace(adminToken))
        {
            return;
        }

        var userId = await ResolveUserIdAsync(httpClient, username, adminToken, cancellationToken);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return;
        }

        using var request = new HttpRequestMessage(HttpMethod.Put, $"/admin/realms/myapp/users/{userId}/reset-password")
        {
            Content = JsonContent.Create(new
            {
                type = "password",
                value = password,
                temporary = false,
            }),
        };
        request.Headers.Authorization = new("Bearer", adminToken);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static async Task<string?> RequestAdminTokenAsync(HttpClient httpClient, CancellationToken cancellationToken)
    {
        var payload = new Dictionary<string, string?>
        {
            ["grant_type"] = "password",
            ["client_id"] = AdminClientId,
            ["username"] = AdminUsername,
            ["password"] = AdminPassword,
        };

        using var response = await httpClient.PostAsync(TokenEndpoint, new FormUrlEncodedContent(payload), cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: cancellationToken);
        return tokenResponse?.AccessToken;
    }

    private static async Task<string?> ResolveUserIdAsync(HttpClient httpClient, string username, string adminToken, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/admin/realms/myapp/users?username={Uri.EscapeDataString(username)}");
        request.Headers.Authorization = new("Bearer", adminToken);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var users = await response.Content.ReadFromJsonAsync<List<UserRepresentation>>(cancellationToken: cancellationToken);
        return users?.FirstOrDefault()?.Id;
    }

    private sealed record UserRepresentation([property: JsonPropertyName("id")] string Id);

    private sealed record TokenResponse([property: JsonPropertyName("access_token")] string AccessToken);
}
