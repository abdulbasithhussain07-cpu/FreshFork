using FreshFork.Web.Data;
using FreshFork.Web.Models;
using FreshFork.Web.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreshFork.Web.Controllers;

public class CustomerController : Controller
{
    public const string CustomerIdSessionKey = "FreshForkCustomerId";

    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher<Customer> _passwordHasher;

    public CustomerController(ApplicationDbContext db, IPasswordHasher<Customer> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (IsSignedIn())
            return RedirectToAction(nameof(Orders));

        return View(new CustomerLoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(CustomerLoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var phoneNumber = model.PhoneNumber.Trim();
        var customer = await _db.Customers.FirstOrDefaultAsync(c =>
            c.PhoneNumber == phoneNumber && c.PasswordHash != null);
        if (customer?.PasswordHash is null
            || _passwordHasher.VerifyHashedPassword(customer, customer.PasswordHash, model.Password)
                == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Phone number or password is incorrect.");
            return View(model);
        }

        SignIn(customer.Id);
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction(nameof(Orders));
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (IsSignedIn())
            return RedirectToAction(nameof(Orders));

        return View(new CustomerRegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(CustomerRegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var phoneNumber = model.PhoneNumber.Trim();
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
        if (customer?.PasswordHash != null)
        {
            ModelState.AddModelError(nameof(model.PhoneNumber), "An account with this phone number already exists. Please sign in.");
            return View(model);
        }

        if (customer is null)
        {
            customer = new Customer
            {
                Name = model.Name.Trim(),
                PhoneNumber = phoneNumber,
                CreatedAt = DateTime.UtcNow
            };
            _db.Customers.Add(customer);
        }
        else
        {
            customer.Name = model.Name.Trim();
        }

        customer.PasswordHash = _passwordHasher.HashPassword(customer, model.Password);
        await _db.SaveChangesAsync();

        SignIn(customer.Id);
        return RedirectToAction(nameof(Orders));
    }

    [HttpGet]
    public async Task<IActionResult> Orders()
    {
        var customer = await GetSignedInCustomer();
        if (customer is null)
            return RedirectToAction(nameof(Login), new { returnUrl = Url.Action(nameof(Orders)) });

        var orders = await _db.Orders
            .Include(o => o.Items)
            .Where(o => o.CustomerId == customer.Id)
            .OrderByDescending(o => o.PlacedAt)
            .ToListAsync();

        ViewData["CustomerName"] = customer.Name;
        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> OrderDetails(int id)
    {
        var customer = await GetSignedInCustomer();
        if (customer is null)
            return RedirectToAction(nameof(Login), new { returnUrl = Url.Action(nameof(Orders)) });

        var order = await _db.Orders
            .Include(o => o.Items)
            .Include(o => o.Customer)
            .SingleOrDefaultAsync(o => o.Id == id && o.CustomerId == customer.Id);

        if (order is null)
            return NotFound();

        return View("~/Views/Orders/Details.cshtml", order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove(CustomerIdSessionKey);
        return RedirectToAction(nameof(Login));
    }

    private bool IsSignedIn() =>
        int.TryParse(HttpContext.Session.GetString(CustomerIdSessionKey), out _);

    private async Task<Customer?> GetSignedInCustomer()
    {
        if (!int.TryParse(HttpContext.Session.GetString(CustomerIdSessionKey), out var customerId))
            return null;

        var customer = await _db.Customers.FindAsync(customerId);
        if (customer is null)
            HttpContext.Session.Remove(CustomerIdSessionKey);

        return customer;
    }

    private void SignIn(int customerId) =>
        HttpContext.Session.SetString(CustomerIdSessionKey, customerId.ToString());
}
