# Welcome ASP.NET Core Project

This is a sample ASP.NET Core MVC application with a welcome page, ready for Azure DevOps deployment.

## Features

- ASP.NET Core 8.0 MVC
- Welcome page with dynamic content
- Bootstrap styling
- Responsive design
- ViewBag data passing
- Clean project structure
- Docker support
- Azure DevOps CI/CD pipelines
- Unit tests (basic setup)

## Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022, Visual Studio Code, or any compatible IDE
- Docker (optional, for containerization)
- Azure DevOps account (for CI/CD)

## How to Run

1. Open a terminal/command prompt in the project directory
2. Restore the packages:
   ```bash
   dotnet restore
   ```
3. Build the project:
   ```bash
   dotnet build
   ```
4. Run the application:
   ```bash
   dotnet run
   ```
5. Open your browser and navigate to:
   - HTTP: `http://localhost:5000`
   - HTTPS: `https://localhost:7000`

## Running Tests

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests for specific project
dotnet test WelcomeAsp.Tests/WelcomeAsp.Tests.csproj
```

## Docker Support

### Build Docker Image
```bash
docker build -t welcomeasp .
```

### Run Docker Container
```bash
docker run -p 8080:80 welcomeasp
```

## Azure DevOps Deployment

This project includes two Azure DevOps pipeline configurations:

### 1. Standard Web App Deployment (`azure-pipelines.yml`)
- Builds and tests the application
- Publishes artifacts
- Deploys to Azure App Service

### 2. Container-based Deployment (`azure-pipelines-docker.yml`)
- Builds Docker image
- Pushes to Azure Container Registry
- Deploys to Azure Container Instances

### Setup Instructions

1. **Create Azure DevOps Project**
   - Go to Azure DevOps portal
   - Create a new project
   - Connect your repository

2. **Configure Service Connections**
   - Create Azure service connection for your subscription
   - Create container registry service connection (if using Docker)

3. **Set Pipeline Variables**
   - `azureServiceConnection`: Your Azure service connection name
   - `webAppName`: Your Azure Web App name
   - `resourceGroupName`: Your Azure resource group name
   - `containerRegistry`: Your Azure Container Registry URL
   - `registryUsername`: Container registry username
   - `registryPassword`: Container registry password

4. **Create Pipeline**
   - Go to Pipelines > New Pipeline
   - Select your repository
   - Choose "Existing Azure Pipelines YAML file"
   - Select either `azure-pipelines.yml` or `azure-pipelines-docker.yml`

## Project Structure

```
WelcomeAsp/
├── Controllers/
│   └── HomeController.cs          # Main controller with welcome action
├── Views/
│   ├── Home/
│   │   └── Welcome.cshtml         # Welcome page view
│   ├── Shared/
│   │   └── _Layout.cshtml         # Main layout template
│   ├── _ViewStart.cshtml          # View start configuration
│   └── _ViewImports.cshtml        # View imports
├── wwwroot/
│   ├── css/
│   │   └── site.css               # Custom styles
│   └── js/
│       └── site.js                # JavaScript files
├── WelcomeAsp.Tests/
│   ├── HomeControllerTests.cs     # Unit tests
│   └── WelcomeAsp.Tests.csproj    # Test project file
├── Properties/
│   └── launchSettings.json        # Launch configuration
├── Program.cs                     # Application entry point
├── WelcomeAsp.csproj             # Project file
├── Dockerfile                    # Docker configuration
├── .dockerignore                 # Docker ignore file
├── azure-pipelines.yml           # Standard Azure DevOps pipeline
├── azure-pipelines-docker.yml    # Docker-based Azure DevOps pipeline
└── README.md                     # This file
```

## What You'll See

The welcome page displays:
- A welcome message
- Current date and time
- A feature list showing what's demonstrated
- Clean, responsive design with Bootstrap

## CI/CD Pipeline Features

- **Build Stage**: Restores packages, builds application, runs tests
- **Publish Stage**: Creates deployment artifacts
- **Deploy Stage**: Deploys to Azure (main branch only)
- **Docker Support**: Container-based deployment option
- **Test Integration**: Runs unit tests as part of the pipeline

## Next Steps

You can extend this project by:
- Adding more controllers and actions
- Creating additional views
- Adding models and data
- Implementing authentication
- Adding database connectivity
- Creating API endpoints
- Adding more comprehensive tests
- Setting up monitoring and logging
