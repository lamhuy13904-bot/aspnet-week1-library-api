using MedicalSupplies.Api.Models;
using MedicalSupplies.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<SupplyService>();
builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Các minimal API endpoints theo yêu cầu
app.MapGet("/", () => Results.Ok(new { message = "Mini Medical Supplies API is running" }));
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.Now }));
app.MapGet("/env", () => Results.Ok(new { Environment = app.Environment.EnvironmentName }));
app.MapGet("/config", (IConfiguration config) => Results.Ok(new
{
    AppName = config["AppSettings:AppName"],
    BaseUrl = config["AppSettings:BaseUrl"]
}));

app.MapControllers();
app.Run();