using Microsoft.AspNetCore.Mvc;

namespace FreshFork.Web.Filters;

/// <summary>Applies <see cref="AdminAuthFilter"/> to a controller or action.</summary>
public class AdminAuthAttribute : TypeFilterAttribute
{
    public AdminAuthAttribute() : base(typeof(AdminAuthFilter)) { }
}

/// <summary>Skips the admin check for specific actions (e.g. the login page).</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class IgnoreAdminAuthAttribute : Attribute { }