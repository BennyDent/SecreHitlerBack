using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using SecretHitlerGeekTime;
using System.Text;
using SecretHitlerGeekTime.Event;
using static SecretHitlerGeekTime.SecretHitlerContext;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.





builder.Services.AddControllers(
    options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
;
builder.Services.AddMvc();
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "MyAllowSpecificOrigins",
        builder =>
        {
            builder.WithOrigins("http://localhost:3000")
                   .AllowAnyHeader().AllowCredentials()
                   .AllowAnyMethod();
        });
});

builder.Services.AddDbContext<UserContext>(options => options.UseSqlServer("Server=DESKTOP-UMS4CHV;Database=master;Trusted_Connection=True;TrustServerCertificate=true;"));

builder.Services.AddDbContext<SecretHitlerContext>(options => options.UseSqlServer("Server=DESKTOP-UMS4CHV;Database=master;Trusted_Connection=True;TrustServerCertificate=true;"));
builder.Services.AddDefaultIdentity<IdentityUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<UserContext>();

builder.Services.AddHostedService<MonthEvent>();
builder.Services.AddAuthorization(options =>
{
  


});

builder.Services.AddAuthentication();
builder.Services.AddHostedService<CreateAdmin>();

builder.Services.ConfigureApplicationCookie(options =>
{

    options.ExpireTimeSpan = TimeSpan.FromMinutes(60*24);
    options.Cookie.HttpOnly = true;
options.Cookie.Path = "/create";
    options.Cookie.Name = "SecretGameAdmin";
}

);


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseSession(); 
app.MapControllers();

app.UseCors("MyAllowSpecificOrigins");
app.Run();
