using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ChatApp.Api.Tests;

public class UnitTest1
{
    [Fact]
    public async Task RootEndpoint_ReturnsRunningStatus()
    {
        await using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("ChatApp API", body);
        Assert.Contains("Running", body);
    }
}
