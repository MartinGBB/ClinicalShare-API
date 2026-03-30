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

var builder = WebApplication.CreateBuilder(args);

// Configurancao do Banco de Dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)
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

builder.Services.AddScoped<IEmergencyAccessRepository, EmergencyAccessRepository>();
builder.Services.AddScoped<CreateEmergencyAccessUseCase>();
builder.Services.AddScoped<RotateEmergencyAccessUseCase>();
builder.Services.AddScoped<GetEmergencyProfileUseCase>();
builder.Services.AddScoped<GetBasicEmergencyInfoUseCase>();

// AddSingleton: Cria uma única instância para o gerador de hash
builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers() // Habilita Controllers
    .AddJsonOptions(options =>
        {
            // Converte Enums em Strings ("M", "F", "O") no JSON
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();
app.MapControllers(); // Mapeamento das rotas

app.Run();
