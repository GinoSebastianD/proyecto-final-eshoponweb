using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Http;
using Microsoft.eShopWeb.Web.Areas.Identity.Helpers;
using Xunit;

namespace FinalIntegrationTests;

public class GitHubClaimsTests
{
    [Fact]
    public async Task MapsNumericIdentityAndSkipsNullOrMissingProfileFields()
    {
        using var response = new ProfileResponse("""{"id":42,"login":"catalog-user","name":null}""");
        using var client = new HttpClient(response);
        using var tokens = OAuthTokenResponse.Success(JsonDocument.Parse("""{"access_token":"example"}"""));
        using var payload = JsonDocument.Parse("{}");
        var identity = new ClaimsIdentity("GitHub");

        await GitHubClaimsHelper.OnOAuthCreatingTicket(CreateContext(identity, client, tokens, payload));

        Assert.Equal("42", identity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        Assert.Equal("catalog-user", identity.Name);
        Assert.Null(identity.FindFirst("urn:github:name"));
        Assert.Null(identity.FindFirst("urn:github:url"));
        Assert.Equal(1, response.Requests);
    }

    [Fact]
    public async Task PreservesProvidedProfileFieldsAndDoesNotFetchAnUnauthenticatedIdentity()
    {
        using var response = new ProfileResponse("""{"id":12,"login":"","name":"Catalog User","url":"https://example.test/catalog-user"}""");
        using var client = new HttpClient(response);
        using var tokens = OAuthTokenResponse.Success(JsonDocument.Parse("""{"access_token":"example"}"""));
        using var payload = JsonDocument.Parse("{}");
        var anonymous = new ClaimsIdentity();
        var authenticated = new ClaimsIdentity("GitHub");

        await GitHubClaimsHelper.OnOAuthCreatingTicket(CreateContext(anonymous, client, tokens, payload));
        Assert.Empty(anonymous.Claims);
        Assert.Equal(0, response.Requests);
        await GitHubClaimsHelper.OnOAuthCreatingTicket(CreateContext(authenticated, client, tokens, payload));
        Assert.Equal("Catalog User", authenticated.FindFirst("urn:github:name")?.Value);
        Assert.Equal("https://example.test/catalog-user", authenticated.FindFirst("urn:github:url")?.Value);
        Assert.Null(authenticated.Name);
    }

    private static OAuthCreatingTicketContext CreateContext(ClaimsIdentity identity, HttpClient client,
        OAuthTokenResponse tokens, JsonDocument profile)
    {
        var options = new OAuthOptions { UserInformationEndpoint = "https://example.test/user", ClaimsIssuer = "GitHub" };
        var scheme = new AuthenticationScheme("GitHub", null, typeof(OAuthHandler<OAuthOptions>));
        return new OAuthCreatingTicketContext(new ClaimsPrincipal(identity), new AuthenticationProperties(),
            new DefaultHttpContext(), scheme, options, client, tokens, profile.RootElement);
    }

    private sealed class ProfileResponse(string json) : HttpMessageHandler
    {
        public int Requests { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
            Requests++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });
        }
    }
}
