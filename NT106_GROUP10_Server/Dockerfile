FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Server.Docker.csproj ./
RUN dotnet restore Server.Docker.csproj
COPY Program.cs ./
RUN dotnet publish Server.Docker.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV PORT=8888
EXPOSE 8888
ENTRYPOINT ["dotnet", "Server.Docker.dll"]
