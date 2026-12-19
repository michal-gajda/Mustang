# Mustang



```powershell
dotnet new sln --name Mustang
```

### Domain

```powershell
dotnet new classlib --framework net11.0 --output src/Domain --name Mustang.Domain
```

### Application

```powershell
dotnet new classlib --framework net11.0 --output src/Application --name Mustang.Application
dotnet add src/Application package MediatR
dotnet add src/Application reference src/Domain
```

### Infrastructure

```powershell
dotnet new classlib --framework net11.0 --output src/Infrastructure --name Mustang.Infrastructure
dotnet add src/Infrastructure package Microsoft.Extensions.Configuration.Binder
dotnet add src/Infrastructure reference src/Application
```

dotnet new mstest --framework net11.0 --output tests/Domain.UnitTests --name Mustang.Domain.UnitTests
dotnet add tests/Domain.UnitTests reference src/Domain
dotnet sln add tests/Domain.UnitTests

dotnet new mstest --framework net11.0 --output tests/Application.UnitTests --name Mustang.Application.UnitTests
dotnet add tests/Application.UnitTests package Microsoft.Extensions.TimeProvider.Testing
dotnet add tests/Application.UnitTests package Microsoft.Testing.Extensions.Fakes
dotnet add tests/Application.UnitTests reference src/Application
dotnet sln add tests/Application.UnitTests

dotnet new mstest --framework net11.0 --output tests/Application.FunctionalTests --name Mustang.Application.FunctionalTests


dotnet add tests/Application.FunctionalTests package Microsoft.Extensions.DependencyInjection
dotnet add tests/Application.FunctionalTests package Microsoft.Extensions.Logging
dotnet add tests/Application.FunctionalTests reference src/Infrastructure

dotnet new mstest --framework net11.0 --output tests/Infrastructure.IntegrationTests --name Mustang.Infrastructure.IntegrationTests
dotnet add tests/Infrastructure.IntegrationTests reference src/Infrastructure

