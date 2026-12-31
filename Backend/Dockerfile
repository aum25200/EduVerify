FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY EduVerify.API/EduVerify.API.csproj EduVerify.API/
COPY EduVerify.Application/EduVerify.Application.csproj EduVerify.Application/
COPY EduVerify.Domain/EduVerify.Domain.csproj EduVerify.Domain/
COPY EduVerify.Infrastructure/EduVerify.Infrastructure.csproj EduVerify.Infrastructure/

RUN dotnet restore EduVerify.API/EduVerify.API.csproj

COPY . .

RUN dotnet publish EduVerify.API/EduVerify.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "EduVerify.API.dll"]
