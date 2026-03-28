using KannadaAI.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title = "KannadaAI API",
        Version = "v1",
        Description = "Open-source Kannada dialect AI assistant backend"
    });
});

// CORS — allow UI and dev tools
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Application services
builder.Services.AddSingleton<DialectService>();
builder.Services.AddSingleton<RecordingStorageService>();
builder.Services.AddHttpClient<OllamaService>();           // LLM via Ollama
builder.Services.AddScoped<AsrBridgeService>();            // Calls Python ASR script
builder.Services.AddScoped<TtsBridgeService>();            // Calls Python TTS script

var app = builder.Build();

// ── Middleware ─────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
