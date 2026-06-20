FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["AuthTemplate.slnx", "./"]
COPY ["src/AuthTemplate.Domain/AuthTemplate.Domain.csproj", "src/AuthTemplate.Domain/"]
COPY ["src/AuthTemplate.Application/AuthTemplate.Application.csproj", "src/AuthTemplate.Application/"]
COPY ["src/AuthTemplate.Infrastructure/AuthTemplate.Infrastructure.csproj", "src/AuthTemplate.Infrastructure/"]
COPY ["src/AuthTemplate.CrossCutting/AuthTemplate.CrossCutting.csproj", "src/AuthTemplate.CrossCutting/"]
COPY ["src/AuthTemplate.Api/AuthTemplate.Api.csproj", "src/AuthTemplate.Api/"]

RUN dotnet restore "src/AuthTemplate.Api/AuthTemplate.Api.csproj"

COPY . .

RUN dotnet publish "src/AuthTemplate.Api/AuthTemplate.Api.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "AuthTemplate.Api.dll"]
