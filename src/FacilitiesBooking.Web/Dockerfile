# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /workspace

# Copy project file first so Docker can cache package restoration
COPY ["src/FacilitiesBooking.Web/FacilitiesBooking.Web.csproj", "src/FacilitiesBooking.Web/"]

RUN dotnet restore "src/FacilitiesBooking.Web/FacilitiesBooking.Web.csproj"

# Copy the remaining source code
COPY . .

WORKDIR "/workspace/src/FacilitiesBooking.Web"

RUN dotnet publish "FacilitiesBooking.Web.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore


# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "FacilitiesBooking.Web.dll"]