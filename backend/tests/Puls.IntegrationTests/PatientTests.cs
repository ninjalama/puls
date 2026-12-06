using System.Net.Http.Json;

using Aspire.Hosting;

using Puls.Api.Contracts;
using Puls.Data.Seeding;

namespace Puls.IntegrationTests;

public class PatientTests
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);

    [Fact]
    public async Task GetPatientById_PatientExists_ReturnsPatientWithConditions()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

        // Hent første kjente pasient fra seed-data
        var expectedPatient = PulsSeedData.Patients.First();

        using var response = await httpClient.GetAsync($"/api/patients/{expectedPatient.Id}", cancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var patientResponse = await response.Content.ReadFromJsonAsync<PatientResponse>(cancellationToken);

        Assert.NotNull(patientResponse);
        Assert.Equal(expectedPatient.Id, patientResponse.Id);
        Assert.Equal(expectedPatient.Name, patientResponse.Name);
        Assert.Equal(expectedPatient.DateOfBirth, patientResponse.DateOfBirth);
        Assert.Equal(
            expectedPatient.Conditions.Select(c => (c.Id, c.Name)),
            patientResponse.Conditions.Select(c => (c.Id, c.Name))
        );
    }

    [Fact]
    public async Task DeletePatientById_PatientExists_ReturnsNoContent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

        // Hent første kjente pasient fra seed-data
        var patientId = PulsSeedData.Patients.First().Id;

        // Verifiser at pasienten eksisterer
        using var patientResponseBeforeDelete = await httpClient.GetAsync($"/api/patients/{patientId}", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, patientResponseBeforeDelete.StatusCode);

        using var deleteResponse = await httpClient.DeleteAsync($"/api/patients/{patientId}", cancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // Verifiser at pasienten ikke lenger eksisterer
        using var patientResponseAfterDelete = await httpClient.GetAsync($"/api/patients/{patientId}", cancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, patientResponseAfterDelete.StatusCode);
    }

    [Fact]
    public async Task GetPatientById_PatientDoesNotExist_ReturnsNotFound()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

        var unknownPatientId = "26135b75-919b-47e5-a9e7-1b0e84769ca8";

        using var response = await httpClient.GetAsync($"/api/patients/{unknownPatientId}", cancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreatePatient_ValidRequest_ReturnsCreated()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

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
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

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

    [Fact]
    public async Task AddConditionToPatient_PatientDoesNotHaveTheCondition_ReturnsNoContent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

        // Velger ut første seed-pasient og forsøker å legge til siste tilstand
        var patient = PulsSeedData.Patients.First();
        var condition = PulsSeedData.Conditions.Last();

        using var response = await httpClient.PutAsync(
            $"/api/patients/{patient.Id}/conditions/{condition.Id}", null, cancellationToken
        );

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verifiser at tilstanden ble lagt til
        var updatedPatient = await httpClient.GetFromJsonAsync<PatientResponse>($"/api/patients/{patient.Id}", cancellationToken);
        Assert.NotNull(updatedPatient);
        Assert.Contains(updatedPatient.Conditions, c => c.Id == condition.Id);
    }

    [Fact]
    public async Task AddConditionToPatient_ConditionDoesNotExist_ReturnsNotFound()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

        // Kjent pasient-ID, men ukjent condition-ID
        var patient = PulsSeedData.Patients.First();
        var conditionId = "07bfe68f-48f6-4005-aad0-c63327d81968";

        using var response = await httpClient.PutAsync(
            $"/api/patients/{patient.Id}/conditions/{conditionId}", null, cancellationToken
        );

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AddConditionToPatient_PatientDoesNotExist_ReturnsNotFound()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

        // Ukjent pasient-ID, men kjent condition-ID
        var patientId = "fc83a61d-e245-48e9-a588-55667fa5ced9";
        var conditionId = PulsSeedData.Conditions.First().Id;

        using var response = await httpClient.PutAsync(
            $"/api/patients/{patientId}/conditions/{conditionId}", null, cancellationToken
        );

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

    }

    [Fact]
    public async Task RemoveConditionFromPatient_PatientHasCondition_ReturnsNoContent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateAuthenticatedApiClient();

        // Kjent pasient med kjent diagnose
        var patient = PulsSeedData.Patients.First();
        var condition = patient.Conditions.First();

        using var response = await httpClient.DeleteAsync(
            $"/api/patients/{patient.Id}/conditions/{condition.Id}", cancellationToken
        );

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var updatedPatient = await httpClient.GetFromJsonAsync<PatientResponse>($"/api/patients/{patient.Id}", cancellationToken);
        Assert.NotNull(updatedPatient);
        Assert.DoesNotContain(updatedPatient.Conditions, c => c.Id == condition.Id);
    }


    [Fact]
    public async Task GetAllPatients_UserIsNotAuthenticated_ReturnsUnauthorized()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var app = await StartAppAsync(cancellationToken);
        using var httpClient = app.CreateHttpClient("api");

        using var response = await httpClient.GetAsync("/api/patients", cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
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
