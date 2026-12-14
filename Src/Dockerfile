FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source
COPY . .
# # copy csproj and restore as distinct layers

RUN dotnet restore Api/4EPlatform_StrategicTelecom_Medals_Api/4EPlatform_StrategicTelecom_Medals_Api.csproj

RUN dotnet restore Core/Application/_4EPlatform.Application.csproj

RUN dotnet restore Core/Domain/_4EPlatform.Domain.csproj

RUN dotnet restore Core/Infrastructure/_4EPlatForm.Infrastrucure.csproj

# # copy everything else and build app
WORKDIR /source/Api/4EPlatform_StrategicTelecom_Medals_Api
# RUN dotnet build -c Release -o /app/build

# FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# # final stage/image
COPY --from=build /app ./

WORKDIR /app/publish
# # Start the application
ENTRYPOINT ["dotnet", "4EPlatform_StrategicTelecom_Medals_Api.dll"]