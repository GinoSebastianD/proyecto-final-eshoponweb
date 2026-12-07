namespace Microsoft.eShopWeb.Web.Pages.Basket;

internal static class BasketCookie
{
    public static string GetOrCreate(HttpRequest request, HttpResponse response)
    {
        if (request.Cookies.TryGetValue(Constants.BASKET_COOKIENAME, out var value) && Guid.TryParse(value, out _))
            return value;

        var basketId = Guid.NewGuid().ToString();
        response.Cookies.Append(Constants.BASKET_COOKIENAME, basketId, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            IsEssential = true,
            Path = "/",
            MaxAge = TimeSpan.FromDays(30),
        });
        return basketId;
    }
}
