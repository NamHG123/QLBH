using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ASM_FOOD.Data;
using ASM_FOOD.Models.Entities;
using ASM_FOOD.Services;

var builder = WebApplication.CreateBuilder(args);

// ==================== SERVICES CONFIGURATION ====================

// Add MVC with Views
builder.Services.AddControllersWithViews();

// Register VietQR Service for payment webhook
builder.Services.AddScoped<VietQRService>();

// Configure SQL Server with EF Core and Lazy Loading Proxies
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    )
    .UseLazyLoadingProxies() // Enable Lazy Loading
);

// Configure ASP.NET Core Identity
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    // Password settings - Simplified for better UX
    options.Password.RequireDigit = true;            // Phải có số
    options.Password.RequiredLength = 6;             // Tối thiểu 6 ký tự
    options.Password.RequireNonAlphanumeric = false; // KHÔNG bắt buộc ký tự đặc biệt
    options.Password.RequireUppercase = true;        // Phải có chữ hoa
    options.Password.RequireLowercase = true;        // Phải có chữ thường

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false; // For development

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure Google OAuth Authentication (placeholder - update with actual credentials)
builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "YOUR_GOOGLE_CLIENT_ID";
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "YOUR_GOOGLE_CLIENT_SECRET";
    });

// Configure Session for Shopping Cart
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure Cookie Settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

// TODO: Register Repository and Service interfaces (will be added later)
// builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
// builder.Services.AddScoped<IProductService, ProductService>();
// etc.

var app = builder.Build();

// ==================== DATABASE INITIALIZATION ====================

// Ensure database is created and seeded
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        // Apply pending migrations and create database if it doesn't exist
        context.Database.Migrate();
        
        // Seed Identity data (roles and users)
        await SeedIdentityData.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

// ==================== MIDDLEWARE PIPELINE ====================

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session must be added before Authentication
app.UseSession();

app.UseAuthentication(); // Must come before Authorization
app.UseAuthorization();

// Map static assets
app.MapStaticAssets();

// Configure routes for Areas (Admin)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
