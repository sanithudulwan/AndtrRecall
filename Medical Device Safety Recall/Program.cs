using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add MVC (controllers and views)
builder.Services.AddControllersWithViews();

// 2. Connect to the SQL Server LocalDB database (connection string is in appsettings.json)
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDBContext>(options => options.UseSqlServer(connectionString));

// 3. Add Identity: handles register, login, passwords and roles (Admin, Employee, Customer)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Simple password rules so demo accounts are easy to type
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDBContext>();

// 4. Where to send users who are not logged in / not allowed
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// 5. Create the database (if it does not exist) and add the starting data
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

// 6. The request pipeline (the order matters)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();       // who are you?
app.UseAuthorization();        // are you allowed?

app.MapStaticAssets();         // css, js and images from wwwroot

// Default URL pattern: /Controller/Action/Id
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
