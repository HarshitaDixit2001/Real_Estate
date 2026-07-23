using AppModels;
using AppServices;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Data.Common;
using System.Text;  
var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────────────
// 🔗 Connection & Dependency Injection
// ─────────────────────────────────────────────────────
builder.Services.AddScoped<DbConnection>(provider =>
    new SqlConnection(builder.Configuration.GetConnectionString("DbCon"))
);

builder.Services.AddScoped<IDapperContext, DapperContext>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IAuthServices, AuthServices>();
builder.Services.AddScoped<IAddServices, AddServices>();
builder.Services.AddScoped<IGetServices, GetServices>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();

// ─────────────────────────────────────────────────────
// 🔐 JWT Authentication Setup
// ─────────────────────────────────────────────────────
var jwtSettings = builder.Configuration.GetSection("JwtSettings");


// Assuming you already have jwtSettings and key defined:
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/home/login";
    options.AccessDeniedPath = "/home/accessdenied";

    // Allow cookies over HTTP
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.None; // Important for HTTP
    options.Cookie.SameSite = SameSiteMode.Lax; // Can also be None if cross-site needed

    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    options.SlidingExpiration = true;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Must be false for HTTP
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});



//var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

//This Is for Handel Coockie For Login.
//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//.AddCookie(option =>
//{
//    option.LoginPath = "/home/login";
//    option.AccessDeniedPath = "/home/accessdenied";
//    //option.Cookie.HttpOnly = true;
//    //option.Cookie.SecurePolicy = CookieSecurePolicy.Always;
//    //option.Cookie.SameSite = SameSiteMode.Strict;
//    //option.SlidingExpiration = true;
//    option.ExpireTimeSpan = TimeSpan.FromDays(1);
//})
//.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
//{
    // options.RequireHttpsMetadata = false; // Consider true in production
    // options.SaveToken = true;
    // options.TokenValidationParameters = new TokenValidationParameters
    // {
    //     ValidateIssuer = true,
    //     ValidateAudience = true,
    //     ValidateLifetime = true,
    //     ValidateIssuerSigningKey = true,
    //     ValidIssuer = jwtSettings["Issuer"],
    //     ValidAudience = jwtSettings["Audience"],
    //     IssuerSigningKey = new SymmetricSecurityKey(key)
    // };
//});

builder.Services.AddAuthorization();

var app = builder.Build();

// ─────────────────────────────────────────────────────
// 🌐 Middleware Pipeline
// ─────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
//app.UseStaticFiles();

// Serve user-uploaded files from external folder
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(
//    Path.Combine("C:", "LIVEAPP", "IMAGES", "TEST"))
//    //RequestPath = "/ddlp"
//});

var imagePath = builder.Configuration["FilePaths:UserImages"];
if (!Directory.Exists(imagePath))
{
    Directory.CreateDirectory(imagePath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagePath),
    //RequestPath = "/user-images"
});


app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers["Cache-Control"] = "public,max-age=31536000";
    }
});


app.UseRouting();

app.UseAuthentication(); // 👈 Must be before UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
