# Build aşaması - .NET 8 SDK'yı kesin olarak belirtiyoruz
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Önce sadece .csproj dosyasını kopyalayıp bağımlılıkları yüklüyoruz.
# Bu katmanlama, kod değişmediği sürece `dotnet restore` adımının tekrar çalışmasını engeller ve derlemeyi hızlandırır.
COPY *.csproj .
RUN dotnet restore

# Geri kalan tüm kaynak kodunu kopyala
COPY . .
WORKDIR /app
RUN dotnet publish -c Release -o /app/publish

# Final aşaması (Runtime) - .NET 8 ASP.NET Runtime'ı kesin olarak belirtiyoruz
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# Render, uygulamaları 10000 portunda çalıştırır
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

# Uygulamanın giriş noktası
ENTRYPOINT ["dotnet", "ChatBackendAPI.dll"]

