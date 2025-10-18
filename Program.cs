using Microsoft.EntityFrameworkCore;
using VinylCollectionManager.Components;
using VinylCollectionManager.Data;
using VinylCollectionManager.Data.Interfaces;
using VinylCollectionManager.Data.Repositories;
using VinylCollectionManager.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure Entity Framework with SQLite
// 配置Entity Framework使用SQLite数据库
builder.Services.AddDbContext<VinylDbContext>(options =>
    options.UseSqlite("Data Source=vinyl.db"));

// Register Generic Repository (Dependency Injection)
// 注册泛型仓储（依赖注入）
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register Statistics Service (Dependency Injection)
// 注册统计服务（依赖注入）
builder.Services.AddScoped<IStatisticsService, StatisticsService>();

var app = builder.Build();

// Ensure database is created and migrations are applied
// 确保数据库已创建并应用迁移
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<VinylDbContext>();
    dbContext.Database.EnsureCreated(); // Creates DB if not exists
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();