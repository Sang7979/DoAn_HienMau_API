using DoAn_HienMau_API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ====================================================
// 1) Controllers + Swagger
// ====================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DoAn HienMau API",
        Version = "v1",
        Description = "API hệ thống hiến máu – hỗ trợ phân quyền Admin, Nhân viên, Người dùng."
    });

    // ✅ FIX Swagger 500 do trùng tên DTO ở nhiều namespace
    options.CustomSchemaIds(t => t.FullName);

    // ✅ Swagger nhập JWT token
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Nhập token theo mẫu: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ====================================================
// 2) Database
// ====================================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ====================================================
// 3) CORS (Flutter / Web / Emulator)
// ====================================================
// Dev: allow all (dễ test).
// Lên production nhớ giới hạn origin.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllDev", p =>
    {
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod();
    });
});

// ====================================================
// 4) Upload limit (ảnh / docx)
// ====================================================
// - Kestrel limit (request body)
builder.WebHost.ConfigureKestrel(opt =>
{
    opt.Limits.MaxRequestBodySize = 50 * 1024 * 1024; // 50MB
});

// - Form options limit (multipart/form-data)
builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50MB
});

// ====================================================
// 5) JWT Authentication
// ====================================================
// ⚠️ Khuyên đưa vào appsettings.json, nhưng để đây vẫn chạy OK
var secretKey = "chuoi-bi-mat-rat-dai-cho-du-an-hien-mau";
var keyBytes = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // dev http ok
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ClockSkew = TimeSpan.Zero
    };
});

// ====================================================
// 6) Authorization Policies
// ====================================================
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("NhanVienOnly", policy => policy.RequireRole("NhanVien"));
    options.AddPolicy("NguoiDungOnly", policy => policy.RequireRole("NguoiDung"));
});

// ====================================================
// 7) Build
// ====================================================
var app = builder.Build();

// ====================================================
// 8) Middleware order (quan trọng)
// ====================================================

// DEV vẫn bật Swagger cho dễ test
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "DoAn HienMau API v1");
    c.RoutePrefix = "swagger"; // /swagger/index.html
});

// ✅ Serve static files: wwwroot/uploads/...
app.UseStaticFiles();

// ✅ CORS phải đặt trước Auth (để Flutter gửi Authorization header không bị chặn)
app.UseCors("AllowAllDev");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
