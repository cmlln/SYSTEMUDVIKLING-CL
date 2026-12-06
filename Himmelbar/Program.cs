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
builder.Services.AddScoped<BeverageService>();
builder.Services.AddScoped<FoodService>();
builder.Services.AddScoped<OrderService>();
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
}
AddLogoutEndpoint(app);

app.MapPost("/account/login", async (HttpContext context, CustomerRepo customerRepository) =>
{
    //finder form fra httpcontext?
    var form = await context.Request.ReadFormAsync();

    //henter data fra form
    var username = form["username"].ToString();
    var password = form["password"].ToString();

    var user = customerRepository.ReadCustomer().FirstOrDefault(x => x.Username == username && x.Password == password);

    if (user == null)
    {
        return Results.Redirect("/login?error=true");
    }

    var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.NameIdentifier, user.CustomerId.ToString())
                };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);

    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

    return Results.Redirect("/menu");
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
    app.MapPost("/account/logout", async (HttpContext context) => { await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return Results.Redirect("/"); });
    app.MapGet("/account/logout", async (HttpContext context) => { await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return Results.Redirect("/login"); });
}