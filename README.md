# dotnet-sca-check

A small C# project to check TP-6720 (dotnet-sca on a .NET 10 project).

| Branch | Target | Expected on the platform |
|---|---|---|
| `main` | .NET 10 | No dotnet-sca task in the run, so nothing fails |
| `net8` | .NET 8 | dotnet-sca completes and reports the Newtonsoft.Json advisory |
