namespace WarehouseWeb.Presentation.Other;

public static class Constants
{
    public static CookieOptions CookieOptions { get; } = new CookieOptions()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddDays(7),
    };

    public static string JwtCookieName { get; } = "wow-cookies";
}