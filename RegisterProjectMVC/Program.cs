using auth_test.Core.Constants;
using auth_test.Core.Options;
using auth_test.Data;
using auth_test.Data.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RegisterProjectMVC.Core.Middlewares;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSession(); 
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString(Strings.DefaultConnection);
var jwtOption = builder.Configuration.GetSection(Strings.Jwt).Get<JwtOption>()!;
builder.Services.AddSingleton(jwtOption);
builder.Services.AddDbContext<AppDBContext>(
    (options) => options.UseSqlServer(connectionString)
    );

builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<AppDBContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(
    (options) =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

    }).
    AddJwtBearer(
    JwtBearerDefaults.AuthenticationScheme,
    (option) =>
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOption.SigningKey));

        option.SaveToken = true;
        option.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOption.Issuer,
            ValidAudience = jwtOption.Audience,
            IssuerSigningKey = key,
        };
    }
    );
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";        
});

var app = builder.Build();

app.UseSession();
app.UseMiddleware<JwtSessionMiddleware>();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
