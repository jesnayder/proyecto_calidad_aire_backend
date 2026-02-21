using AI_API.Interfaces;
using AI_API.Models.Settings;
using AI_API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container and use camelCase JSON so JS frontend maps naturally
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS: permitir el dev server de Vite (puerto 5173) durante desarrollo
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowViteDev",
        policy =>
        {
            // Permitir cualquier origen en localhost o 127.0.0.1 (cualquier puerto) durante desarrollo
            policy.SetIsOriginAllowed(origin =>
            {
                if (string.IsNullOrEmpty(origin)) return false;
                try
                {
                    var uri = new Uri(origin);
                    return uri.Host == "localhost" || uri.Host == "127.0.0.1";
                }
                catch
                {
                    return false;
                }
            })
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
        });
});

// Bind settings (appsettings.json uses 'WaqiSettings' section)
builder.Services.Configure<WaqiSettings>(builder.Configuration.GetSection("WaqiSettings"));

// Register HttpClients
var waqiBase = builder.Configuration["WaqiSettings:BaseUrl"];
if (!string.IsNullOrEmpty(waqiBase))
{
    builder.Services.AddHttpClient("WaqiClient", client =>
    {
        client.BaseAddress = new Uri(waqiBase);
    });
}
else
{
    builder.Services.AddHttpClient();
}

// Register application services
builder.Services.AddSingleton<ICityCoordinatesService, CityCoordinatesService>();
builder.Services.AddScoped<WaqiService>();
builder.Services.AddScoped<AiGroqService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Habilitar CORS globalmente (en desarrollo)
app.UseCors("AllowViteDev");

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
