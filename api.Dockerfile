FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia los archivos de proyecto
COPY ["ReservaSalones.API/ReservaSalones.API.csproj", "ReservaSalones.API/"]
COPY ["ReservaSalones.Application/ReservaSalones.Application.csproj", "ReservaSalones.Application/"]
COPY ["ReservaSalones.Domain/ReservaSalones.Domain.csproj", "ReservaSalones.Domain/"]
COPY ["ReservaSalones.Infrastructure/ReservaSalones.Infrastructure.csproj", "ReservaSalones.Infrastructure/"]

# Restaura dependencias
RUN dotnet restore "ReservaSalones.API/ReservaSalones.API.csproj"

# Copia todo el código
COPY . .

# Publica la API
WORKDIR "/src/ReservaSalones.API"
RUN dotnet publish "ReservaSalones.API.csproj" -c Release -o /app/publish

# Imagen final
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ReservaSalones.API.dll"]