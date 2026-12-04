using System.Net.Http.Json;

using Puls.Api.Contracts;
using Puls.Data.Seeding;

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

        var today = DateOnly.FromDateTime(DateTime.Now);
        var dateOfBirth = today.AddYears(-30);

        var request = new CreatePatientRequest("Test Testersen", dateOfBirth, []);

        using var response = await httpClient.PostAsJsonAsync("/api/patients", request, cancellationToken);

        var patient = await response.Content.ReadFromJsonAsync<PatientResponse>(cancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        Assert.NotNull(patient);
        Assert.Equal("Test Testersen", patient.Name);
        Assert.Equal(dateOfBirth, patient.DateOfBirth);
        Assert.Equal(30, patient.Age);
    }

    [Fact]
    public async Task GetAllPatients_ValidRequest_ReturnsOkWithPatients()
    {
        // TODO: Mye duplisert kode mellom testene? Fiks senere.
        var cancellationToken = TestContext.Current.CancellationToken;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Puls_AppHost>(cancellationToken);
        await using var app = await appHost.BuildAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
        await app.StartAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);

        await app.ResourceNotifications.WaitForResourceHealthyAsync("api", cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);

        using var httpClient = app.CreateHttpClient("api");

        using var response = await httpClient.GetAsync("/api/patients", cancellationToken);

        var patients = await response.Content.ReadFromJsonAsync<List<PatientResponse>>(cancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Forventer at returnerte pasienter inneholder samtlige pasienter fra seed-data
        // NB: Forventningen stemmer bare frem til seed-data endres på
        Assert.NotNull(patients);
        foreach (var seededPatient in PulsSeedData.Patients)
        {
            Assert.Contains(patients, p => p.Id == seededPatient.Id && p.Name == seededPatient.Name);
        }
    }
}
