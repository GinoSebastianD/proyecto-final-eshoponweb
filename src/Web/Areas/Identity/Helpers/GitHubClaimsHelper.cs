using System.Net.Http.Headers;
using System.Security.Claims;
using Ardalis.GuardClauses;
using Microsoft.AspNetCore.Authentication.OAuth;
using System.Text.Json;

namespace Microsoft.eShopWeb.Web.Areas.Identity.Helpers;

public class GitHubClaimsHelper
{
    public static async Task OnOAuthCreatingTicket(OAuthCreatingTicketContext context)
    {
        // No JWT coming back from GitHub
        // Need to call the UserInformationEndpoint manually
        // And then build the claims from there.
        Guard.Against.Null(context);
        Guard.Against.Null(context.Identity);
        if (context.Identity.IsAuthenticated)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, context.Options.UserInformationEndpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.AccessToken);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var cancellation = context.HttpContext.RequestAborted;
            using var response = await context.Backchannel.SendAsync(request, cancellation);
            response.EnsureSuccessStatusCode();

            using var content = await response.Content.ReadAsStreamAsync(cancellation);
            using var user = await JsonDocument.ParseAsync(content, cancellationToken: cancellation);
            AddClaims(context, user.RootElement);
        }
    }

    private static void AddClaims(OAuthCreatingTicketContext context, JsonElement user)
    {
        Guard.Against.Null(context.Identity);
        Add("id", ClaimTypes.NameIdentifier);
        Add("login", ClaimsIdentity.DefaultNameClaimType);
        Add("name", "urn:github:name");
        Add("url", "urn:github:url");

        void Add(string property, string claimType)
        {
            if (!user.TryGetProperty(property, out var element) || element.ValueKind is JsonValueKind.Null)
                return;

            var value = element.ToString();
            if (!string.IsNullOrEmpty(value))
                context.Identity.AddClaim(new Claim(claimType, value, ClaimValueTypes.String, context.Options.ClaimsIssuer));
        }
    }
}
