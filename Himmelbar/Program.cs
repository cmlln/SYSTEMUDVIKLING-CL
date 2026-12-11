using Himmelbar.Components;
using Himmelbar.Models;
using Himmelbar.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Himmelbar.DB;
using Himmelbar.Services;

//Database forbindelse oprettes og connection string hentes
string connectionstring = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "DB", "HimmelbarDB.db");
connectionstring = System.IO.Path.GetFullPath(connectionstring);

var builder = WebApplication.CreateBuilder(args);

//Services tilføjes
builder.Services.AddScoped<Customer>();
builder.Services.AddScoped<Employee>();
builder.Services.AddScoped<Owner>();
builder.Services.AddScoped<CustomerRepo>();
builder.Services.AddScoped<EmployeeRepo>();
builder.Services.AddScoped<OwnerRepo>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<OwnerService>();
builder.Services.AddScoped<BeverageRepo>();
builder.Services.AddScoped<FoodRepo>();
builder.Services.AddScoped<OrderRepo>();
builder.Services.AddSingleton<Observer>();
builder.Services.AddScoped<BeverageService>();
builder.Services.AddScoped<FoodService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<Warehouse>();
builder.Services.AddScoped<WarehouseRepo>();
builder.Services.AddScoped<WarehouseService>();
builder.Services.AddSingleton<IDbFactory>(new SQLiteDatabaseFactory(connectionstring));

//Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => { options.LoginPath = "/login"; options.AccessDeniedPath = "/access-denied"; });
//Authorization
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<OrderRepo>().InitializeOrderGroups();
    scope.ServiceProvider.GetRequiredService<BeverageRepo>().InitializeMenuVisibility();
    scope.ServiceProvider.GetRequiredService<FoodRepo>().InitializeMenuVisibility();
}
AddLogoutEndpoint(app);

app.MapPost("/account/login", async (
    HttpContext context,
    CustomerRepo customerRepository,
    EmployeeRepo employeeRepository,
    OwnerRepo ownerRepository) =>
{
    var form = await context.Request.ReadFormAsync();
    var username = form["username"].ToString();
    var password = form["password"].ToString();

    var customer = customerRepository.ReadCustomer()
        .FirstOrDefault(x => x.Username == username && x.Password == password);
    var employee = customer is null
        ? employeeRepository.ReadEmployee().FirstOrDefault(x => x.Username == username && x.Password == password)
        : null;
    var owner = customer is null && employee is null
        ? ownerRepository.ReadOwner().FirstOrDefault(x => x.Username == username && x.Password == password)
        : null;

    if (customer is null && employee is null && owner is null)
    {
        return Results.Redirect("/login?error=true");
    }

    var userName = customer?.Username ?? employee?.Username ?? owner!.Username;
    var claims = new List<Claim>
    {
        new(ClaimTypes.Name, userName),
        new(ClaimTypes.Role, customer is not null ? "Customer" : employee is not null ? "Employee" : "Owner")
    };

    if (customer is not null)
    {
        claims.Add(new Claim(ClaimTypes.NameIdentifier, customer.CustomerId.ToString()));
    }
    else if (employee is not null)
    {
        claims.Add(new Claim(ClaimTypes.NameIdentifier, employee.EmployeeId.ToString()));
    }

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);
    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

    return Results.Redirect(customer is not null ? "/menu" : "/staff");
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
   
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

//authentication + authorization igen
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static void AddLogoutEndpoint(WebApplication app)
{
    app.MapPost("/account/logout", async (HttpContext context) => { await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return Results.Redirect("/menu"); });
    app.MapGet("/account/logout", async (HttpContext context) => { await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return Results.Redirect("/menu"); });
}