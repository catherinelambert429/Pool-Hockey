using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.Utility;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ProjetPoolHockeyContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("ProjetPoolHockeyContext")
    ));

builder.Services.AddIdentity<Participant, IdentityRole<int>>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;

    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4;
    options.Password.RequiredUniqueChars = 0;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = false;

    options.User.RequireUniqueEmail = true;

})
.AddEntityFrameworkStores<ProjetPoolHockeyContext>()
.AddDefaultTokenProviders()
.AddErrorDescriber<CustomIdentityErrorDescriber>();

builder.Services.AddScoped<UserManager<Participant>>();
builder.Services.AddScoped<SignInManager<Participant>>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.Cookie.Name = "ProjetPoolHockey";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.LoginPath = "/Home/Connexion";
    options.LogoutPath = "/Home/Deconnexion";
});

builder.Services.AddScoped(typeof(IServiceBaseAsync<>), typeof(ServiceBaseAsync<>));
builder.Services.AddScoped<IParticipantService,ParticipantService>();
builder.Services.AddScoped<IEquipeService, EquipeService>();
builder.Services.AddScoped<IRondeService, RondeService>();


builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient();

builder.Services.AddRazorPages();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ProjetPoolHockeyContext>();
    var userManager = services.GetRequiredService<UserManager<Participant>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();

    // Appeler la méthode de Seed pour les participants
    await ProjetPoolHockeyContext.SeedParticipant(context, userManager, roleManager);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
