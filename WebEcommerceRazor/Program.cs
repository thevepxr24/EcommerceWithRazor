using ECommerce.Models;
using ECommerce.Utility;
using ECommercer.DataAccess;
using ECommercer.DataAccess.Repository;
using ECommercer.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Stripe;


var builder = WebApplication.CreateBuilder(args);
// dbcontext injection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SQLExpressConnection")));

builder.Services.Configure<StrypeSettings>(builder.Configuration.GetSection("StripeKeys"));

builder.Services.AddIdentity<ApplicationUser,IdentityRole>(options=>
    options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
}
);
//cache
builder.Services.AddDistributedMemoryCache();
// Session Settings
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// Add services to the container.
builder.Services.AddRazorPages();

// Add email sender services
builder.Services.AddSingleton<IEmailSender, EmailSender>();

//Add repository injections dependency
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

string key = builder.Configuration.GetSection("StripeKeys:SecretKey").Get<string>();
StripeConfiguration.ApiKey = key;

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

//app.MapGet("/", () => Results.Redirect("/Client/Index"));

app.MapGet("/", context => {     
    context.Response.Redirect("/Client/Index");
    return Task.CompletedTask;
});

app.Run();

