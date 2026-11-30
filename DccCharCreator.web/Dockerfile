#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
RUN apt-get update; apt-get install -y fontconfig fonts-liberation
RUN fc-cache -f -v

USER app
WORKDIR /app
RUN mkdir /app/persisted
EXPOSE 8080
EXPOSE 8081


FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DccCharCreator.web/DccCharCreator.web.csproj", "DccCharCreator.web/"]
COPY ["dcc-char-creator-core/DccCharCreator.core.csproj", "dcc-char-creator-core/"]
COPY ["DccCharCreator.pdf/DccCharCreator.pdf.csproj", "DccCharCreator.pdf/"]
RUN dotnet restore "./DccCharCreator.web/./DccCharCreator.web.csproj"
COPY . .
WORKDIR "/src/DccCharCreator.web"
RUN dotnet build "./DccCharCreator.web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DccCharCreator.web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DccCharCreator.web.dll"]