using System.Net.Http.Json;

using Aspire.Hosting;

using Puls.Api.Contracts;

namespace Puls.IntegrationTests;

public class BffTests
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);


    [Fact]
    public async Task GetPatients_ViaBff_ReturnsOkWithPatients()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateHttpClient("bff");

        using var response = await httpClient.GetAsync("/api/patients", cancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var patients = await response.Content.ReadFromJsonAsync<List<PatientResponse>>(cancellationToken);

        Assert.NotNull(patients);
        Assert.NotEmpty(patients);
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
