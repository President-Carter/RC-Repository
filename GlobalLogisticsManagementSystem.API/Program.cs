using GlobalLogisticsManagementSystem.Data;
using GlobalLogisticsManagementSystem.Validation; // Targets your exact repository location
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Add DB Context linking to the Azure SQL connection token
builder.Services.AddDbContext<LogisticsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AzureSqlLogisticsConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

// 2. Register Repository Dependency Injection (DI) from Validation namespace
builder.Services.AddScoped<ILogisticsRepository, SqlServerLogisticsRepository>();

// 3. Register Workflow Business Logic Validator Service
builder.Services.AddScoped<IWorkflowValidator, LogisticsWorkflowValidator>();

// 4. Register HTTP Client Factory for External Currency Exchange Operations
builder.Services.AddHttpClient();

// 5. Add Controllers with Relational Cycle Ignorance
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// 6. Register Native .NET 9 OpenAPI Documentation Engines
builder.Services.AddOpenApi();

// 7. Configure cross-origin client parameters (CORS)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Exposes metadata cleanly via /openapi/v1.json
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();

// CRITICAL: Public partial class definition allows the automated xUnit integration suite to attach
public partial class Program { }


