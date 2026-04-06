using ClinicalShare.Application.UseCases.User;
using ClinicalShare.Application.UseCases.ClinicalProfile;
using ClinicalShare.Domain.Repositories;
using ClinicalShare.Domain.Services;
using ClinicalShare.Infrastructure.Persistence;
using ClinicalShare.Infrastructure.Repositories;
using ClinicalShare.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using ClinicalShare.Application.UseCases.EmergencyAccess;
using System.Text.Json.Serialization;
using ClinicalShare.Application.UseCases.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configurancao do Banco de Dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    // options.UseNpgsql(connectionString)
    options.UseNpgsql(connectionString, b => b.MigrationsAssembly("ClinicalShare.Infrastructure"))
    .UseSnakeCaseNamingConvention());

// Injeção de Dependência
// AddScoped: Cria uma instância por requisição HTTP
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<RegisterUserUseCase>();
builder.Services.AddScoped<GetUserByIdUseCase>();
builder.Services.AddScoped<DeleteUserUseCase>();
builder.Services.AddScoped<UpdatePersonalDataUseCase>();

builder.Services.AddScoped<IClinicalProfileRepository, ClinicalProfileRepository>();
builder.Services.AddScoped<RegisterClinicalProfileUseCase>();
builder.Services.AddScoped<UpdateClinicalProfileUseCase>();
builder.Services.AddScoped<GetClinicalProfileDetailUseCase>();

builder.Services.AddScoped<IEmergencyAccessRepository, EmergencyAccessRepository>();
builder.Services.AddScoped<CreateEmergencyAccessUseCase>();
builder.Services.AddScoped<RotateEmergencyAccessUseCase>();
builder.Services.AddScoped<GetEmergencyProfileUseCase>();
builder.Services.AddScoped<GetBasicEmergencyInfoUseCase>();

builder.Services.AddScoped<ITokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<LoginUseCase>();

// CONFIGURAÇÃO DO JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// AddSingleton: Cria uma única instância para o gerador de hash
builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

builder.Services.AddEndpointsApiExplorer();

// builder.Services.AddSwaggerGen();
// Add Authorization token no swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ClinicalShare API", Version = "v1" });

    // Configura o botão de Autorização no Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT gerado no login."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

builder.Services.AddControllers() // Habilita Controllers
    .AddJsonOptions(options =>
        {
            // Converte Enums em Strings ("M", "F", "O") no JSON
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

// Configuração do CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://clinicalshare-web.onrender.com")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

// app.UseHttpsRedirection();
app.MapControllers(); // Mapeamento das rotas

// Banco criado e atualizado automaticamente ao rodar a API
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate(); // Roda as Migrations automaticamente
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocorreu um erro ao migrar o banco de dados.");
    }
}

// app.Run();
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Run($"http://0.0.0.0:{port}");
