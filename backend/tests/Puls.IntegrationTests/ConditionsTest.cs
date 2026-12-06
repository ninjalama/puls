using System.Net.Http.Json;

using Aspire.Hosting;

using Puls.Api.Contracts;
using Puls.Data.Seeding;

namespace Puls.IntegrationTests;

public class ConditionsTests
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);

    [Fact]
    public async Task GetAll_ValidRequest_ReturnsOkWithSeededConditions()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

        using var response = await httpClient.GetAsync("/api/conditions", cancellationToken);

        var conditionsResponse = await response.Content.ReadFromJsonAsync<List<ConditionResponse>>(cancellationToken);

        // Seeded tilstander skal være en del av responsen
        var expected = PulsSeedData.Conditions
            .Select(c => new ConditionResponse(c.Id, c.Name))
            .OrderBy(c => c.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(conditionsResponse);
        Assert.Equal(expected, conditionsResponse.OrderBy(c => c.Id));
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
