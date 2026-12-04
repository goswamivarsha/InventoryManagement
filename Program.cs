
using InventoryManagement.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// PROJECT ROOT
var projectRoot = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
);

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = projectRoot
});

// MVC
builder.Services.AddControllersWithViews();

// DATABASE
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// ASP.NET CORE IDENTITY
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// LOGIN AND ACCESS DENIED CONFIGURATION
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// BUILD APP
var app = builder.Build();

// ERROR HANDLING
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// MIDDLEWARE
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// DEFAULT ROUTE
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// CREATE ROLES AND ASSIGN USERS
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager =
        services.GetRequiredService<RoleManager<IdentityRole>>();

    var userManager =
        services.GetRequiredService<UserManager<IdentityUser>>();

    // CREATE ADMIN ROLE
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // CREATE USER ROLE
    if (!await roleManager.RoleExistsAsync("User"))
    {
        await roleManager.CreateAsync(new IdentityRole("User"));
    }

    // FIND ADMIN ACCOUNT
    var adminUser = await userManager.FindByNameAsync("Admin");

    if (adminUser != null)
    {
        var adminRoles = await userManager.GetRolesAsync(adminUser);

        if (adminRoles.Contains("User"))
        {
            await userManager.RemoveFromRoleAsync(adminUser, "User");
        }

        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }

    // FIND RAHUL ACCOUNT
    var rahulUser = await userManager.FindByNameAsync("rahul");

    if (rahulUser != null)
    {
        var rahulRoles = await userManager.GetRolesAsync(rahulUser);

        if (rahulRoles.Contains("Admin"))
        {
            await userManager.RemoveFromRoleAsync(rahulUser, "Admin");
        }

        if (!await userManager.IsInRoleAsync(rahulUser, "User"))
        {
            await userManager.AddToRoleAsync(rahulUser, "User");
        }
    }

    Console.WriteLine("Role setup completed.");
}

// CHECK STATIC FILE LOCATION
Console.WriteLine($"Content Root: {app.Environment.ContentRootPath}");
Console.WriteLine($"Web Root: {app.Environment.WebRootPath}");
Console.WriteLine($"wwwroot Exists: {Directory.Exists(app.Environment.WebRootPath)}");

// RUN APPLICATION
app.Run();
