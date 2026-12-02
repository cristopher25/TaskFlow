using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TaskFlow.Infrastructure.Persistence;
using Xunit;
namespace TaskFlow.Tests;

public sealed class ApiTests : IClassFixture<TestApiFactory>
{
    private readonly HttpClient client;
    public ApiTests(TestApiFactory factory) => client = factory.CreateClient();
    [Fact] public async Task Public_route_is_open_and_tasks_require_authentication()
    {
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/public")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/tasks")).StatusCode);
    }
}
public sealed class TestApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string,string?>
        {
            ["Jwt:Key"] = "test-only-signing-key-0123456789-abcdefghijklmnopqrstuvwxyz",
            ["Demo:Email"] = "demo@test.local",
            ["Demo:Password"] = "Testing2026!"
        }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("TaskFlowApiTests"));
        });
    }
}
