using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ProductivityApi.Data;
using ProductivityApi.Security;

var builder = WebApplication.CreateBuilder(args);

// EF Core + SQLite
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Controllers
builder.Services.AddControllers().AddNewtonsoftJson();

// Swagger con Bearer
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Productivity API", Version = "v1" });
    var scheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "Token",
        In = ParameterLocation.Header,
        Description = "Escribe: Bearer {tu_token}"
    };
    c.AddSecurityDefinition("Bearer", scheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { { scheme, new List<string>() } });
});

// Servicios internos
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<BearerAuthMiddleware>();
builder.Services.AddScoped<AccessService>();

// CORS abierto
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));

var app = builder.Build();

// Migración automática
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseCors();

// ⚠️ Sirve wwwroot ANTES del middleware de auth
app.UseDefaultFiles();   // busca index.html en wwwroot
app.UseStaticFiles();    // habilita /index.html /css /js /images

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// (Opcional) si quieres forzar raíz -> /index.html
app.MapGet("/", () => Results.Redirect("/index.html"));

// 🔐 Auth para lo demás
app.UseMiddleware<BearerAuthMiddleware>();

app.MapControllers();
app.Run();
