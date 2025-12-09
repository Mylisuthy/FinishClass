FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["EduTrack.Api/EduTrack.Api.csproj", "EduTrack.Api/"]
COPY ["EduTrack.Application/EduTrack.Application.csproj", "EduTrack.Application/"]
COPY ["EduTrack.Domain/EduTrack.Domain.csproj", "EduTrack.Domain/"]
COPY ["EduTrack.Infrastructure/EduTrack.Infrastructure.csproj", "EduTrack.Infrastructure/"]
RUN dotnet restore "EduTrack.Api/EduTrack.Api.csproj"
COPY . .
WORKDIR "/src/EduTrack.Api"
RUN dotnet build "EduTrack.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EduTrack.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EduTrack.Api.dll"]
