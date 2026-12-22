using SalesOrder.Api.Data;
using SalesOrder.Api.Errors;

var builder = WebApplication.CreateBuilder(args);

if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("DefaultConnection")))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is required. Configure it with user-secrets or ConnectionStrings__DefaultConnection.");
}

var allowedOrigins = builder.Configuration.GetSection("WebClientOrigins").Get<string[]>()
    ?? ["https://localhost:7043", "http://localhost:5043"];

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options =>
{
    options.AddPolicy("WebClient", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddScoped<ISalesOrderRepository, SqlSalesOrderRepository>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("WebClient");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithName("HealthCheck");

app.Run();

public partial class Program { }
