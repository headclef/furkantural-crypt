using Microsoft.EntityFrameworkCore;
using furkantural_crypt.Wrappers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<furkantural_crypt.Data.ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<furkantural_crypt.Services.IEncryptionService, furkantural_crypt.Services.EncryptionService>();
builder.Services.AddScoped<furkantural_crypt.Services.ILogService, furkantural_crypt.Services.LogService>();
builder.Services.AddHttpContextAccessor();

builder.Services.Configure<furkantural_crypt.Models.VersionViewModel>(builder.Configuration.GetSection("VersionConfiguration"));

var app = builder.Build();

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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
