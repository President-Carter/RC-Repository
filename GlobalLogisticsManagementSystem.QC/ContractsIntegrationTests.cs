using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Validation;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace GlobalLogisticsManagementSystem.QC
{
    public class ContractsIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ContractsIntegrationTests(WebApplicationFactory<Program> factory)
        {
            // Build a test host server and inject our isolated repository mock layer
            _client = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove the default SQL Server DbContext registration if present
                    var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(ILogisticsRepository));
                    if (descriptor != null) services.Remove(descriptor);

                    // Inject our test-isolated mock repository
                    services.AddScoped<ILogisticsRepository, TestIsolatedMockRepository>();
                });
            }).CreateClient();
        }

        [Fact]
        public async Task GetContracts_ReturnsSuccessStatusCode_AndValidJsonPayload()
        {
            // Act: Call the running API endpoint
            var response = await _client.GetAsync("api/ContractsApi");

            // Assert: Confirm the response returns an HTTP 200 OK status code
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contracts = await response.Content.ReadFromJsonAsync<List<Contract>>();
            Assert.NotNull(contracts);
            Assert.True(contracts.Count > 0, "Seeded contract record should be returned.");
        }

        [Fact]
        public async Task CreateThenReadContract_VerifiesDataIntegrityCycle()
        {
            // Arrange: Setup a brand new test contract payload
            var newContract = new Contract
            {
                ContractId = 202,
                ClientId = 1,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(6),
                Status = ContractStatus.Draft,
                ServiceLevel = "SLA-Silver",
                SignedAgreementFileName = "integration_test.pdf",
                SignedAgreementFilePath = "/uploads/integration_test.pdf"
            };

            // Act 1: Send a POST request to add the new contract record
            var postResponse = await _client.PostAsJsonAsync("api/ContractsApi", newContract);
            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

            // Act 2: Fetch the newly created record using its direct ID endpoint
            var getResponse = await _client.GetAsync("api/ContractsApi/202");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var verifiedContract = await getResponse.Content.ReadFromJsonAsync<Contract>();

            // Assert: Verify complete transactional data integrity
            Assert.NotNull(verifiedContract);
            Assert.Equal("SLA-Silver", verifiedContract.ServiceLevel);
            Assert.Equal("integration_test.pdf", verifiedContract.SignedAgreementFileName);
        }

        [Fact]
        public async Task PatchContractStatus_UpdatesLifecycleStateSuccessfully()
        {
            // Act: Send a PATCH request to change the contract status to Expired
            var patchResponse = await _client.PatchAsJsonAsync("api/ContractsApi/101/status", ContractStatus.Expired);
            Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);

            // Assert: Confirm the status update saved successfully by fetching the updated record
            var getResponse = await _client.GetAsync("api/ContractsApi/101");
            var contract = await getResponse.Content.ReadFromJsonAsync<Contract>();

            Assert.NotNull(contract);
            Assert.Equal(ContractStatus.Expired, contract.Status);
        }
    }
}

