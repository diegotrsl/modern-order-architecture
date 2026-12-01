var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// This is where we will eventually register our Domain and Infrastructure services.
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Our first "Hello World" health check endpoint
app.MapGet("/health", () => new { status = "Healthy", service = "OrderSystem.Api" });

app.Run();