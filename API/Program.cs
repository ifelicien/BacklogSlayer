var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
    policy => policy.WithOrigins(
        "http://localhost:5173", // Vite default
        "https://localhost:7443", // React dev server (if using HTTPS)
        "http://localhost:7443"   // React dev server (if using HTTP)
    )
    .AllowAnyMethod()
    .AllowAnyHeader());
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Use CORS policy
app.UseCors("AllowReact");

// app.UseHttpsRedirection();
app.MapControllers();
app.Run();

