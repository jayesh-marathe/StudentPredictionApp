using Microsoft.EntityFrameworkCore;
using StudentPredictionApp.Data;
using StudentPredictionApp.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<MLService>();
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer("Data Source=JAYESH_MARATHE;Initial Catalog=StudentsDB;User ID=sa;Password=abc@123;TrustServerCertificate=True;"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
