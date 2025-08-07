FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["BlazorAppReservas/BlazorAppReservas.csproj", "."]
RUN dotnet restore "BlazorAppReservas.csproj"
COPY . .
RUN dotnet publish "BlazorAppReservas.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BlazorAppReservas.dll"]