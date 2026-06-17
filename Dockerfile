# ─── Etap 1: build ──────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BlazorApp1/BlazorApp1.csproj BlazorApp1/
RUN dotnet restore BlazorApp1/BlazorApp1.csproj

COPY BlazorApp1/ BlazorApp1/
WORKDIR /src/BlazorApp1
RUN dotnet publish -c Release -o /app/publish

# ─── Etap 2: runtime ────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "BlazorApp1.dll"]
