# ADR-0001: Core stack — .NET 10, Angular 22, Azure SQL, Entra External ID

- Status: Accepted
- Date: 2026-08-30

## Context
The project must double as a production tool for a renovation firm and a portfolio
aligned with Southern Company application-developer roles (JDs name C#/.NET, Angular,
SQL Server/T-SQL, Azure, EF Core, REST). .NET 8/9 leave support Nov 2026.

## Options considered
1. .NET 10 LTS + Angular 22 + Azure SQL — matches employer stack; LTS to Nov 2028; Azure SQL free offer.
2. Node/Postgres — faster solo, free — but earns nothing against the target JDs.
3. Oracle — already demonstrated via APEX work; SQL Server is the resume gap; free-tier Oracle adds ops friction.

## Decision
ASP.NET Core 10 (C# 14) + EF Core 10 on Azure SQL (serverless free offer), Angular 22 +
Material SPA, Microsoft Entra External ID for auth, Bicep IaC, GitHub Actions CI with an
Azure DevOps Boards + parity pipeline.

## Consequences
Direct JD alignment and one coherent Microsoft toolchain; accept App Service F1 cold
starts and Azure SQL auto-pause latency on free tiers.
