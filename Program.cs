using Microsoft.EntityFrameworkCore;        // <-- AÑADIDO
using SolarOps.Web.Data;                    // <-- AÑADIDO

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("cn");

// Add services to the container.
builder.Services.AddControllersWithViews();

// registra el DbContext con tu misma cadena "cn"
builder.Services.AddDbContext<AppDbContext>(options =>    // <-- AÑADIDO
    options.UseSqlServer(connectionString));              // <-- AÑADIDO

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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
