# Build aşaması
FROM [mcr.microsoft.com/dotnet/sdk:8.0](https://mcr.microsoft.com/dotnet/sdk:8.0) AS build
WORKDIR /app

# Proje dosyalarını kopyala
COPY *.csproj .
RUN dotnet restore

# Geri kalan tüm kaynak kodunu kopyala
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Final aşaması (Runtime)
FROM [mcr.microsoft.com/dotnet/aspnet:8.0](https://mcr.microsoft.com/dotnet/aspnet:8.0)
WORKDIR /app
COPY --from=build /app/publish .

# Render, uygulamaları 10000 portunda çalıştırır
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

# Uygulamanın giriş noktası
ENTRYPOINT ["dotnet", "ChatBackendAPI.dll"]
