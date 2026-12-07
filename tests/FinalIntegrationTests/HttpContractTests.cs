using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.eShopWeb.ApplicationCore.Exceptions;
using Microsoft.eShopWeb.Infrastructure.Data;
using Microsoft.eShopWeb.Infrastructure.Identity;
using Microsoft.eShopWeb.PublicApi.AuthEndpoints;
using Microsoft.eShopWeb.PublicApi.CatalogItemEndpoints;
using Microsoft.eShopWeb.PublicApi.Middleware;
using Microsoft.eShopWeb.PublicApi.UserManagementEndpoints;
using Microsoft.eShopWeb.Web;
using Microsoft.eShopWeb.Web.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace FinalIntegrationTests;

public class HttpContractTests
{
    [Fact]
    public async Task CatalogListsSeedDataAndRoundTripsAnAuthorizedProduct()
    {
        var password = "Qa1!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(18));
        await using var app = StartApp<AuthenticateEndpoint>(password);
        using var client = CreateClient(app);
        var cancellation = TestContext.Current.CancellationToken;

        var items = await client.GetFromJsonAsync<ListPagedCatalogItemResponse>("/api/catalog-items?PageSize=4&PageIndex=0", cancellation);
        Assert.NotNull(items);
        Assert.Equal(4, items.CatalogItems.Count);
        Assert.All(items.CatalogItems, product => Assert.True(product.Price > 0));
        var next = await client.GetFromJsonAsync<ListPagedCatalogItemResponse>("/api/catalog-items?PageSize=4&PageIndex=1", cancellation);
        Assert.NotNull(next);
        Assert.Equal(4, next.CatalogItems.Count);
        Assert.True(items.CatalogItems.Max(item => item.Id) < next.CatalogItems.Min(item => item.Id));
        foreach (var path in new[] { "/api/catalog-brands", "/api/catalog-types", "/swagger/v1/swagger.json" })
        {
            using var response = await client.GetAsync(path, cancellation);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        var item = new UpdateCatalogItemRequest
        {
            Name = $"Fixture {Guid.NewGuid():N}", Description = "Catalog contract sample", Price = 24.5m,
            CatalogBrandId = 1, CatalogTypeId = 1, PictureUri = "sample.png",
            PictureBase64 = string.Empty, PictureName = string.Empty
        };
        using var forbidden = await client.PostAsJsonAsync("/api/catalog-items", item, cancellation);
        Assert.Equal(HttpStatusCode.Unauthorized, forbidden.StatusCode);

        await Authenticate(client, "productmgr@microsoft.com", password, cancellation);

        using var created = await client.PostAsJsonAsync("/api/catalog-items", item, cancellation);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var product = await created.Content.ReadFromJsonAsync<CreateCatalogItemResponse>(cancellation);
        Assert.NotNull(product);
        item.Id = product.CatalogItem.Id;
        Assert.Equal(item.Name, product.CatalogItem.Name);

        item.Price = 28m;
        using var updated = await client.PutAsJsonAsync("/api/catalog-items", item, cancellation);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var read = await client.GetFromJsonAsync<GetByIdCatalogItemResponse>($"/api/catalog-items/{item.Id}", cancellation);
        Assert.NotNull(read);
        Assert.Equal(item.Price, read.CatalogItem.Price);
        Assert.Equal(item.CatalogBrandId, read.CatalogItem.CatalogBrandId);

        await Authenticate(client, "admin@microsoft.com", password, cancellation);
        var userName = $"shopper-{Guid.NewGuid():N}";
        var user = new CreateUserRequest { User = new UserDto { UserName = userName, Email = $"{userName}@example.test" } };
        using var createdUser = await client.PostAsJsonAsync("/api/users", user, cancellation);
        Assert.Equal(HttpStatusCode.Created, createdUser.StatusCode);
        using var duplicateUser = await client.PostAsJsonAsync("/api/users", user, cancellation);
        Assert.Equal(HttpStatusCode.Conflict, duplicateUser.StatusCode);
    }

    [Fact]
    public async Task AnonymousBasketSetsASecureCookieAndRetainsItAcrossRequests()
    {
        await using var app = StartApp<IBasketViewModelService>();
        using var client = CreateClient(app);
        var cancellation = TestContext.Current.CancellationToken;
        using var first = await client.GetAsync("/Basket", cancellation);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var cookie = Assert.Single(first.Headers.GetValues("Set-Cookie"), IsBasketCookie);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);

        using var second = await client.GetAsync("/Basket", cancellation);
        if (second.Headers.TryGetValues("Set-Cookie", out var cookies))
            Assert.DoesNotContain(cookies, IsBasketCookie);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
    }

    [Theory]
    [InlineData(false, HttpStatusCode.InternalServerError, "An unexpected error occurred.")]
    [InlineData(true, HttpStatusCode.Conflict, "Conflict in catalog")]
    public async Task MiddlewareReturnsPublicErrorsWithoutLeakingAnUnexpectedException(bool conflict, HttpStatusCode status, string message)
    {
        Exception error = conflict ? new DuplicateException("Conflict in catalog") : new InvalidOperationException("Private storage detail");
        var middleware = new ExceptionMiddleware(_ => Task.FromException(error));
        var context = new DefaultHttpContext();
        using var body = new MemoryStream();
        context.Response.Body = body;

        await middleware.InvokeAsync(context);

        Assert.Equal((int)status, context.Response.StatusCode);
        body.Position = 0;
        using var payload = await JsonDocument.ParseAsync(body, cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(message, payload.RootElement.GetProperty("message").GetString());
    }

    private static WebApplicationFactory<T> StartApp<T>(string? demoPassword = null) where T : class
    {
        var databaseId = Guid.NewGuid().ToString("N");
        return new WebApplicationFactory<T>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Development")
            .ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["UseOnlyInMemoryDatabase"] = "true",
                ["SeedDemoUsers"] = (demoPassword is not null).ToString(),
                ["DemoAccounts:InitialPassword"] = demoPassword
            }))
            .ConfigureTestServices(services =>
            {
                services.RemoveAll<IDbContextOptionsConfiguration<CatalogContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<AppIdentityDbContext>>();
                services.AddDbContext<CatalogContext>(options => options.UseInMemoryDatabase($"catalog-{databaseId}"));
                services.AddDbContext<AppIdentityDbContext>(options => options.UseInMemoryDatabase($"identity-{databaseId}"));
            }));
    }

    private static HttpClient CreateClient<T>(WebApplicationFactory<T> app) where T : class
        => app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });

    private static bool IsBasketCookie(string value) => value.StartsWith(Constants.BASKET_COOKIENAME + "=", StringComparison.Ordinal);

    private static async Task Authenticate(HttpClient client, string user, string password, CancellationToken cancellation)
    {
        using var auth = await client.PostAsJsonAsync("/api/authenticate", new AuthenticateRequest
        {
            Username = user, Password = password
        }, cancellation);
        Assert.Equal(HttpStatusCode.OK, auth.StatusCode);
        var session = await auth.Content.ReadFromJsonAsync<AuthenticateResponse>(cancellation);
        Assert.NotNull(session);
        Assert.True(session.Result);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
    }
}
