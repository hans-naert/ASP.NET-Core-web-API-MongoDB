using BookStoreApi.Services;
using BookStoreApi.Models;
using BookStoreApi.Hubs;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
// Add services to the container.
builder.Services.Configure<BookStoreDatabaseSettings>(
    builder.Configuration.GetSection("BookStoreDatabase"));

builder.Services.AddSingleton<BooksService>();

// Enable Razor Pages
builder.Services.AddRazorPages();

builder.Services.AddCors(
  o => o.AddPolicy("CorsPolicy", builder => { builder 
        .AllowAnyMethod() 
        .AllowAnyHeader() 
        .AllowCredentials() 
        .WithOrigins("http://localhost:4200"); }) );

builder.Services.AddControllers()
.AddJsonOptions(
        options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors("CorsPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
  app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });

}

app.UseHttpsRedirection();

// Enable default documents like index.html (must come before StaticFiles)
app.UseDefaultFiles();
// Serve files from wwwroot (static web assets)
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.MapHub<ChatHub>("/chatHub");

// Map Razor Pages
app.MapRazorPages();

app.MapFallbackToFile("/app/{*path}", "/app/index.html");

app.Run();
