using Microsoft.EntityFrameworkCore;
using StockApp.Infrastructure.Persistence;
using StockApp.Infrastructure.Repositories;
using StockApp.Application.Interfaces;
using StockApp.Application.Services;
using StockApp.Web.Filters;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog(); 



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("StockApp.Infrastructure")
    )
);



builder.Services.AddScoped<IStockRepository, StockRepository>();
builder.Services.AddScoped<IStockService, StockService>();



builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<LogActionFilter>();
});



var app = builder.Build();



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

app.UseRouting();
app.UseAuthorization();



app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");



app.UseSerilogRequestLogging();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Stocks}/{action=Index}/{id?}"
);


try
{
    Log.Information("🚀 StockApp başlatılıyor...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "❌ Uygulama başlatılırken kritik hata oluştu!");
}
finally
{
    Log.Information("🛑 Uygulama sonlandırıldı.");
    Log.CloseAndFlush();
}