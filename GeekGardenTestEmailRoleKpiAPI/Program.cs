using GeekGardenTestEmailRoleKpiAPI.Data;
using GeekGardenTestEmailRoleKpiAPI.Helper;
using GeekGardenTestEmailRoleKpiAPI.Middleware;
using GeekGardenTestEmailRoleKpiAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<EmailService>();

builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("X-User-Email", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "X-User-Email",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Masukkan email user untuk simulasi role untuk case 2 (contoh: dodi.dokum@gmail.com)"
    });

    c.OperationFilter<HeaderParameter>();
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.UseRoleCheck();

app.MapControllers();

app.Run();
