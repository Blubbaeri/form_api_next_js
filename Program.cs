//program.cs

using Microsoft.EntityFrameworkCore;
using form_api_next_js.Data;

var builder = WebApplication.CreateBuilder(args);

// === CORS CONFIG ===
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNextJS", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // frontend Next.js
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // wajib buat cookie session
    });
});

// === DATABASE CONFIG ===
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// === SESSION CONFIG ===
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

    // Tambahan penting biar cookie gak ke-drop waktu https
    options.Cookie.SameSite = SameSiteMode.None; // WAJIB kalau Next.js pakai https
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // biar cookie cuma dikirim via https
    options.Cookie.Domain = "localhost";
});

// === CONTROLLERS & SWAGGER ===
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// === MIDDLEWARE ORDER (HARUS URUT) ===
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Tambahan penting: izinkan kredensial dikirim cross-origin
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
    await next();
});

// CORS dan Session harus aktif sebelum Authorization
app.UseCors("AllowNextJS");
app.UseSession();
app.UseAuthorization();

app.MapControllers();

app.Run();
