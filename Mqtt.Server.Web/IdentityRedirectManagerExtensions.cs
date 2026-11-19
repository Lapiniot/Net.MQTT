using Microsoft.AspNetCore.Http;

namespace Mqtt.Server.Web;

internal static class IdentityRedirectManagerExtensions
{
    private static readonly CookieBuilder StatusCookieBuilder = new()
    {
        SameSite = SameSiteMode.Strict,
        HttpOnly = true,
        IsEssential = true,
        MaxAge = TimeSpan.FromSeconds(5),
    };

    public static void RedirectToCurrentPage(this IdentityRedirectManager redirectManager, string statusMessage, HttpContext context)
    {
        context.Response.Cookies.Append(IdentityRedirectManager.StatusMessageKey, statusMessage, StatusCookieBuilder.Build(context));
        redirectManager.RedirectToCurrentPage();
    }

    public static void RedirectTo(this IdentityRedirectManager redirectManager, string url, string statusMessage, HttpContext context)
    {
        context.Response.Cookies.Append(IdentityRedirectManager.StatusMessageKey, statusMessage, StatusCookieBuilder.Build(context));
        redirectManager.RedirectTo(url);
    }
}