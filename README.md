# ASP.NET Core MVC Practicals

MCA Semester 2 coursework demonstrating server-side web development with C#, ASP.NET Core MVC and Razor views.

## Project index

| Project | Focus |
| --- | --- |
| [Calculator](Calculator/) | Calculator web application |
| [FAQPage](FAQPage/) | FAQ page |
| [FeedbackApp](FeedbackApp/) | Feedback application |
| [TravelApp](TravelApp/) | Travel application |
| [Gallery](gellery/) | Gallery exercise |
| [Practical 1](Practical1/) | Introductory MVC exercise |
| [Practical 9](Practical9/) | Entity Framework Core / SQL Server exercise |

## Run locally

Install the .NET SDK matching the selected project's `.csproj` (the Calculator and Practical 9 target .NET 10). From the repository root:

```bash
dotnet restore Calculator/Calculator.csproj
dotnet run --project Calculator/Calculator.csproj
```

Open the local URL printed by ASP.NET Core. For database exercises, configure a disposable local database and use your own development connection settings. Never commit credentials.

The solution and original practical directories are retained for academic reference. Projects have not been independently build-tested during this documentation update.
