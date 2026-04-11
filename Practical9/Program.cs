using Microsoft.EntityFrameworkCore;
using Practical9.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// SEED DATA (important)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Feedbacks.Any())
    {
        db.Feedbacks.Add(new Feedback
        {
            Name = "Demo",
            Email = "demo@gmail.com",
            Message = "Hello",
            Date = DateTime.Now
        });
        db.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Feedback}/{action=Index}/{id?}");

app.Run();