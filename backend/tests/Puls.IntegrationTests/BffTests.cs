using System.Net.Http.Json;

using Aspire.Hosting;

using Puls.Api.Contracts;

namespace Puls.IntegrationTests;

public class BffTests
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);


    [Fact]
    public async Task GetPatients_ViaBffUserIsNotLoggedIn_ReturnsUnauthorized()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateHttpClient("bff");
        httpClient.DefaultRequestHeaders.Add("X-CSRF", "1");
        using var response = await httpClient.GetAsync("/api/patients", cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetFrontPage_ViaBffUserIsNotLoggedIn_ReturnsOk()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateHttpClient("bff");

        using var response = await httpClient.GetAsync("/", cancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<DistributedApplication> StartAppAsync(CancellationToken cancellationToken)
    {
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Puls_AppHost>(["Testing=true"], cancellationToken);

        var app = await appHost.BuildAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
        await app.StartAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
        await app.ResourceNotifications.WaitForResourceHealthyAsync("api", cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);

        return app;
    }
}
