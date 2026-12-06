using Aspire.Hosting;

using Puls.Api.Testing;

namespace Puls.IntegrationTests;

internal static class DistributedApplicationExtensions
{
    public static HttpClient CreateAuthenticatedApiClient(this DistributedApplication app, string user = "test-user")
    {
        var client = app.CreateHttpClient("api");
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, user);

        return client;
    }
}
