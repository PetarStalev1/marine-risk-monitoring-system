using MaritimeRisk.BackgroundJobs;
using MaritimeRisk.Infrastructure.Data;
using MaritimeRisk.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using MaritimeRisk.Infrastructure.Weather;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<MaritimeDbContext>(options =>
    options.UseSqlite("Data Source=maritime_risk.db"));

//builder.Services.AddHostedService<WeatherSimulatorJob>();
builder.Services.AddHttpClient<OpenWeatherMapClient>();
builder.Services.AddHostedService<MaritimeRisk.BackgroundJobs.WeatherFetcherJob>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MaritimeDbContext>();
    await context.Database.MigrateAsync();
    await DbSeeder.SeedAsync(context);
}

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