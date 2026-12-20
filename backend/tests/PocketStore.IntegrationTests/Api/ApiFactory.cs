using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using PocketStore.WebApi.Contracts;

namespace PocketStore.IntegrationTests.Api;

/// <summary>The real API pipeline over a fresh migrated, seeded database.</summary>
internal sealed class ApiFactory(SqlServerFixture sql, int authPerMinute = 1_000) : WebApplicationFactory<Program>
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    private readonly string _connectionString = sql.CreateDatabaseConnectionString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        foreach (var (key, value) in TestServices.Settings(_connectionString))
        {
            builder.UseSetting(key, value);
        }

        // Many sign-ins share one test IP; the dedicated rate-limit test uses the §6 default.
        builder.UseSetting("RateLimits:AuthPerMinute", authPerMinute.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>A client with its own cookie jar over https, so the Secure refresh cookie round-trips.</summary>
    public HttpClient NewClient() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        HandleCookies = true,
        AllowAutoRedirect = false,
    });

    public async Task<HttpClient> SignedInClientAsync(string email, string password, CancellationToken cancellationToken)
    {
        var client = NewClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password }, Json, cancellationToken);
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(Json, cancellationToken);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        return client;
    }
}
