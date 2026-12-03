# Estágio 1: Build da aplicação .NET 8
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["CadastroPessoas.csproj", "./"]
RUN dotnet restore "./CadastroPessoas.csproj"

COPY . .
RUN dotnet publish "CadastroPessoas.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Estágio 2: Imagem final de execução (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CadastroPessoas.dll"]
