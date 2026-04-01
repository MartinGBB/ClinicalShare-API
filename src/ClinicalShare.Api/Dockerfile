# Base de execução
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# Compilação (Usando o SDK)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia os arquivos de projeto (.csproj) para restaurar pacotes
COPY ["src/ClinicalShare.Api/ClinicalShare.Api.csproj", "src/ClinicalShare.Api/"]
COPY ["src/ClinicalShare.Application/ClinicalShare.Application.csproj", "src/ClinicalShare.Application/"]
COPY ["src/ClinicalShare.Domain/ClinicalShare.Domain.csproj", "src/ClinicalShare.Domain/"]
COPY ["src/ClinicalShare.Infrastructure/ClinicalShare.Infrastructure.csproj", "src/ClinicalShare.Infrastructure/"]
RUN dotnet restore "src/ClinicalShare.Api/ClinicalShare.Api.csproj"

# Copia o resto do código e compila
COPY . .
WORKDIR "/src/src/ClinicalShare.Api"
RUN dotnet build "ClinicalShare.Api.csproj" -c Release -o /app/build

# Publicação
FROM build AS publish
RUN dotnet publish "ClinicalShare.Api.csproj" -c Release -o /app/publish

# Imagem Final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ClinicalShare.Api.dll"]
