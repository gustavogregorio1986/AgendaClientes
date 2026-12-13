FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

COPY ["AgendaClientes/AgendaClientes.csproj", "AgendaClientes/"]
COPY ["AgendaClientes.Domain/AgendaClientes.Domain.csproj", "AgendaClientes.Domain/"]
COPY ["AgendaClientes.Data/AgendaClientes.Data.csproj", "AgendaClientes.Data/"]
COPY ["AgendaClientes.Repository/AgendaClientes.Repository.csproj", "AgendaClientes.Repository/"]
COPY ["AgendaClientes.Services/AgendaClientes.Services.csproj", "AgendaClientes.Services/"]
RUN dotnet restore "AgendaClientes/AgendaClientes.csproj"

COPY . .
RUN dotnet publish "AgendaClientes/AgendaClientes.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AgendaClientes.dll"]