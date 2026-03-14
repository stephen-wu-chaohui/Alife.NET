namespace Alife.Api.Security;

public static class AuthCookie
{
    public static void WriteCookie(HttpResponse response, string token, DateTime expiresUtc, bool isDevelopment)
    {
        response.Cookies.Append("alife_auth", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDevelopment,
            SameSite = SameSiteMode.Lax,
            Expires = expiresUtc
        });
    }

    public static void ClearCookie(HttpResponse response, bool isDevelopment)
    {
        response.Cookies.Delete("alife_auth", new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDevelopment,
            SameSite = SameSiteMode.Lax
        });
    }
}
