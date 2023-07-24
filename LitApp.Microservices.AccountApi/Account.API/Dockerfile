#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR C:/Repository/LitApp.Microservices/src/LitApp.Microservices
COPY ["LitApp.Microservices.AccountApi/Account.API/Account.API.csproj", "LitApp.Microservices.AccountApi/Account.API/"]
COPY ["RabbitMQ.Bus/RabbitMQ.Bus.csproj", "RabbitMQ.Bus/"]
COPY ["RabbitMQ.Domain.Core/RabbitMQ.Domain.Core.csproj", "RabbitMQ.Domain.Core/"]
COPY ["LitApp.Microservices.AccountApi/LitApp.Account.BLL/LitApp.Account.BLL.csproj", "LitApp.Microservices.AccountApi/LitApp.Account.BLL"]
COPY ["HttpService/HttpService.csproj", "C:/Repository/LitApp.Microservices/src/LitApp.Microservices/HttpService"]
COPY ["LitApp.Account.DAL/LitApp.Account.DAL.csproj", "LitApp.Account.DAL/"]
RUN dotnet restore "LitApp.Microservices.AccountApi/Account.API/Account.API.csproj"
COPY . .
WORKDIR "/src/LitApp.Microservices.AccountApi/Account.API"
RUN dotnet build "Account.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Account.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Account.API.dll"]