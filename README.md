# NearDupFinder

Web application for managing product catalogs and detecting items that may represent the same product. Supervisors review matches, group confirmed duplicates, and consolidate their data into a canonical item. Operators can view the canonical item and reserve stock across the group.

Team project for **Application Design I** at **Universidad ORT Uruguay** (2025).

## Features

- Catalog and item management with CSV imports.
- Automatic duplicate detection when an item is created or edited.
- Review of potential matches, grouping of confirmed duplicates, and consolidation into a canonical item.
- Stock reservations and notifications when stock falls below the configured threshold.
- User management with administrator, supervisor, and operator roles.
- Audit log with CSV and Excel exports.

## How duplicate detection works

The detector normalizes titles and descriptions, removes common Spanish words, and applies Spanish Snowball stemming. It then combines Jaccard similarity for the text fields with brand and model matches.

| Field | Weight |
|---|---:|
| Title | 45% |
| Description | 35% |
| Brand | 10% |
| Model | 10% |

A score of **0.75 or higher** yields a suggested duplicate. Scores of **at least 0.60 and below 0.75** flag possible duplicates for review.

## Architecture and technology

The project uses **C#**, **.NET 8**, **Blazor Server**, **Entity Framework Core**, **SQL Server**, and **Docker**. The solution is in the `NearDupFinder/` directory.

| Project | Responsibility |
|---|---|
| `Domain` | Entities, business rules, and duplicate detection |
| `Services` | Application use cases, item imports, and auditing |
| `Repository` | Data persistence with Entity Framework Core |
| `NearDupFinderUI` | Web interface built with Blazor components |

## Run locally

You need the .NET 8 SDK and a SQL Server instance. Set `ConnectionStrings__DefaultConnection` to your connection string and run this command from the repository root.

```bash
dotnet run --project NearDupFinder/NearDupFinderUI/NearDupFinderUI.csproj
```

The application applies database migrations at startup. The repository includes SQL scripts, backups, and the `NearDupFinder/docker-compose.yml` file from the original course submission environment, which used [Azure SQL Edge](https://learn.microsoft.com/en-us/lifecycle/products/azure-sql-edge).

## Tests

```bash
dotnet test NearDupFinder/NearDupFinder.sln
```

## Documentation

The reports for the [first submission](https://github.com/juamperuizf/NearDupFinder/releases/tag/entrega1) and [second submission](https://github.com/juamperuizf/NearDupFinder/releases/tag/entrega2) are available as PDF attachments. The second report covers the UML diagrams, data model, and rationale for the main design decisions.

## Team

- Nicolás Hobbins ([NicoHob](https://github.com/NicoHob))
- Manuel Malvárez
- Juan Pedro Ruiz ([juamperuizf](https://github.com/juamperuizf))
