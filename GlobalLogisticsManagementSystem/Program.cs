using GlobalLogisticsManagementSystem.Patterns.Strategy;
using GlobalLogisticsManagementSystem.Services;
using GlobalLogisticsManagementSystem.Validation;
using GlobalLogisticsManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ==========================================
// 🛡️ REGISTER MOCK SERVICES FOR SAFE ISOLATION
// ==========================================
// This single-instance registration keeps your running data safe in memory 
// and completely isolates your application from Azure while testing the UI.
//builder.Services.AddSingleton<ILogisticsRepository, InMemoryMockLogisticsRepository>();

builder.Services.AddDbContext<LogisticsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AzureSqlLogisticsConnection")));

// 2. Register the real SQL Server repository engine (Scoped lifecycle management)
builder.Services.AddScoped<ILogisticsRepository, SqlServerLogisticsRepository>();

// Register the Workflow business engine rules validator
builder.Services.AddTransient<IWorkflowValidator, LogisticsWorkflowValidator>();

// Register your secure UUID file disk system manager
builder.Services.AddTransient<IFileStorageService, DiskStorageService>();

// Register the asynchronous Currency HttpClient configurations
builder.Services.AddHttpClient();
builder.Services.AddTransient<ICurrencyService, CurrencyApiService>();
builder.Services.AddTransient<ICurrencyConverter, StandardCurrencyConverter>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
