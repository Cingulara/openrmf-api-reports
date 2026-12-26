using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using openrmf_report_api;
using Xunit;

namespace tests.Controllers
{
    public class SwaggerTests
    {
        [Fact]
        public async Task SwaggerDocument_IsGenerated()
        {
            var previousAuthority = Environment.GetEnvironmentVariable("JWTAUTHORITY");
            Environment.SetEnvironmentVariable("JWTAUTHORITY", "http://localhost");
            try
            {
                await using var factory = new WebApplicationFactory<Program>();
                using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
                {
                    BaseAddress = new Uri("https://localhost")
                });
                using var response = await client.GetAsync("/swagger/v1/swagger.json", TestContext.Current.CancellationToken);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
                Assert.Equal("OpenRMF Report API", document.RootElement.GetProperty("info").GetProperty("title").GetString());
                Assert.True(document.RootElement.GetProperty("paths").TryGetProperty("/system/{systemGroupId}/acaspatchdata", out _));
            }
            finally
            {
                Environment.SetEnvironmentVariable("JWTAUTHORITY", previousAuthority);
            }
        }
    }
}
