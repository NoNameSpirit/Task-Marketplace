FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["MainService/Task_Marketplace.Web_Api/Task_Marketplace.Web_Api.csproj", "MainService/Task_Marketplace.Web_Api/"]
COPY ["MainService/Task_Marketplace.Application/Task_Marketplace.Application.csproj", "MainService/Task_Marketplace.Application/"]
COPY ["MainService/Task_Marketplace.Domain/Task_Marketplace.Domain.csproj", "MainService/Task_Marketplace.Domain/"]
COPY ["MainService/Task_Marketplace.Infrastructure/Task_Marketplace.Infrastructure.csproj", "MainService/Task_Marketplace.Infrastructure/"]
COPY ["Task_Marketplace.Shared/Task_Marketplace.Shared.csproj", "Task_Marketplace.Shared/"]

COPY ["MainService/Task_Marketplace.Web_Api/", "MainService/Task_Marketplace.Web_Api/"]
COPY ["MainService/Task_Marketplace.Application/", "MainService/Task_Marketplace.Application/"]
COPY ["MainService/Task_Marketplace.Domain/", "MainService/Task_Marketplace.Domain/"]
COPY ["MainService/Task_Marketplace.Infrastructure/", "MainService/Task_Marketplace.Infrastructure/"]
COPY ["Task_Marketplace.Shared/", "Task_Marketplace.Shared/"]

RUN dotnet restore "MainService/Task_Marketplace.Web_Api/Task_Marketplace.Web_Api.csproj"

WORKDIR "/src/MainService/Task_Marketplace.Web_Api"
RUN dotnet publish "Task_Marketplace.Web_Api.csproj" -c Release -o "/app/dlls"

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR "/app"
COPY --from=build "/app/dlls" .
ENTRYPOINT ["dotnet", "Task_Marketplace.Web_Api.dll"]