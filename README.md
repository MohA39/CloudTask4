# Calculator

A simple C# console calculator (+, -, *, /) with xUnit tests and a Jenkins pipeline.

## Project structure

- `CalculatorApp` - the calculator and the console program
- `CalculatorApp.Tests` - unit tests (xUnit)
- `Jenkinsfile` - CI pipeline (Clone, Build, Test)

## Run locally

Needs the .NET 8 SDK (or newer).

```
dotnet build Calculator.sln
dotnet test Calculator.sln
dotnet run --project CalculatorApp
```
