using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Cryptography;
using System.Text;

namespace FreshFork.Web.Filters;

/// <summary>
/// Cookie-based guard for the /Admin area. The password comes from configuration
/// (AppSettings:AdminPassword) and must not be stored in tracked settings files.
/// </summary>
public class AdminAuthFilter : IAuthorizationFilter
{
    public const string CookieName = "FreshForkAdmin";

    private readonly IConfiguration _config;
    private readonly ILogger<AdminAuthFilter> _logger;

    public AdminAuthFilter(IConfiguration config, ILogger<AdminAuthFilter> logger)
    {
        _config = config;
        _logger = logger;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IgnoreAdminAuthAttribute>().Any())
            return;

        var password = _config["AppSettings:AdminPassword"];
        if (string.IsNullOrEmpty(password))
        {
            _logger.LogWarning("AppSettings:AdminPassword is not configured; denying admin access.");
            Deny(context);
            return;
        }

        var token = ComputeToken(password);
        var cookie = context.HttpContext.Request.Cookies[CookieName];
        if (string.Equals(cookie, token, StringComparison.Ordinal))
            return;

        Deny(context);
    }

    public static string ComputeToken(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password + "|FreshForkAdminSalt"));
        return Convert.ToHexString(bytes);
    }

    private static void Deny(AuthorizationFilterContext context)
    {
        context.Result = new RedirectToActionResult("Login", "Admin", routeValues: null);
    }
}