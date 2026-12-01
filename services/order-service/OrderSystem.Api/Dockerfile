# ==========================================
# Stage 1: Build (Compilação)
# ==========================================
# Usa a imagem oficial do .NET 10 SDK (que tem o compilador)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia apenas o arquivo de projeto e restaura as dependências (otimiza o cache do Docker)
COPY ["OrderSystem.Api.csproj", "."]
RUN dotnet restore "./OrderSystem.Api.csproj"

# Copia o resto dos arquivos e compila para Release
COPY . .
RUN dotnet publish "OrderSystem.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ==========================================
# Stage 2: Runtime (Execução)
# ==========================================
# Usa a imagem oficial do ASP.NET Core (leve, sem o SDK) para rodar a aplicação
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

# Configura o Kestrel para ouvir na porta 8080 (padrão do Kubernetes)
ENV ASPNETCORE_URLS=http://+:8080

# Copia APENAS os arquivos compilados do Stage 1 para o Stage 2
COPY --from=build /app/publish .

# Define o comando que inicia a aplicação
ENTRYPOINT ["dotnet", "OrderSystem.Api.dll"]