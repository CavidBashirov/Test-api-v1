using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Render (and similar hosts) end HTTPS at their proxy and forward plain HTTP to the app.
// Read X-Forwarded-For / X-Forwarded-Proto so the app knows the original scheme (https)
// and client IP. The proxy's address isn't fixed, so trust any proxy.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear(); // .NET 10 name for KnownNetworks
    options.KnownProxies.Clear();
});

// Permissive CORS so the API can be called from any front end
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.

// Must run first so everything after it sees the original https scheme
app.UseForwardedHeaders();

// OpenAPI document at /openapi/v1.json and Swagger UI at /swagger
// (enabled in all environments, including Production on Render and Docker)
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "Student API v1");
});

// In production the proxy already redirects http -> https, and the container only
// listens on plain HTTP, so redirect here only when running locally.
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
