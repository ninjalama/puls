using System.Net.Http.Json;

using Puls.Api.Contracts;

namespace Puls.IntegrationTests;

public class PatientTests
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);

    [Fact]
    public async Task CreatePatient_ValidRequest_ReturnsCreated()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Puls_AppHost>(cancellationToken);
        await using var app = await appHost.BuildAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
        await app.StartAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);

        await app.ResourceNotifications.WaitForResourceHealthyAsync("api", cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);

        using var httpClient = app.CreateHttpClient("api");

        var request = new CreatePatientRequest("Test Testersen", new DateOnly(1990, 10, 15), []);

        using var response = await httpClient.PostAsJsonAsync("/api/patients", request, cancellationToken);

        var patient = await response.Content.ReadFromJsonAsync<PatientResponse>(cancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        Assert.NotNull(patient);
        Assert.Equal("Test Testersen", patient.Name);
        Assert.Equal(new DateOnly(1990, 10, 15), patient.DateOfBirth);
    }
}
