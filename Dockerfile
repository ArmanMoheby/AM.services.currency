FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

COPY ["Nuget.config", "."]
COPY ["src/Api/Api.csproj", "src/Api/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
COPY ["src/Application/Application.csproj", "src/Application/"]
COPY ["src/Domain/Domain.csproj", "src/Domain/"]
COPY ["src/SharedModel/SharedModel.csproj", "src/SharedModel/"]

RUN dotnet restore "./src/Api/Api.csproj" --configfile Nuget.config

COPY . .

WORKDIR "/src/Api"
RUN dotnet build "Api.csproj" -o /app/build --no-restore
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Api.csproj" -o /app/publish --no-restore
RUN dotnet tool install --global Microsoft.Playwright.CLI \
    && export PATH="$PATH:/root/.dotnet/tools" \
    && playwright install
RUN apt-get update -qq && apt-get install --no-install-recommends -y libglib2.0-0 \
         libnspr4 \
         libnss3 \                                     
       libdbus-1-3 \                                 
        libatk1.0-0 \                                 
         libatk-bridge2.0-0 \                          
         libcups2 \                                    
         libxcb1 \                                     
         libxkbcommon0 \                               
         libatspi2.0-0\                               
         libx11-6\                                    
        libxcomposite1\                              
         libxdamage1\                                 
         libxext6\                                    
         libxfixes3\                                  
        libxrandr2\                                  
         libgbm1\                                     
         libcairo2\                                   
         libpango-1.0-0\                              
         libasound2       
WORKDIR "/app/publish"
ENTRYPOINT ["dotnet", "Api.dll"]

