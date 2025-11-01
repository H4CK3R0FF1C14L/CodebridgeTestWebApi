# CodebridgeTestWebApi

# Build Process

First you need to create migration files:

```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Build the project using the following command:

```
dotnet build
dotnet run
```

> Install dotnet-ef if you don't have it already:
```
dotnet tool install --global dotnet-ef
```

Run tests using the following command:
```
cd CodebridgeTestWebApi.Tests
dotnet test
```