# quality-testbed-csharp

**This is a StormBoard code-quality test fixture, NOT a real application.**

A small, self-contained C# console app that **builds cleanly** but is deliberately
seeded with the kinds of issues SonarQube and StormBoard's native analyzers detect.
It exists to exercise the **C# SonarQube scan happy-path** (SonarScanner for .NET
runs `dotnet build`, so the project must compile) and to give the Quality/Delivery
tabs something rich to report.

## Why it builds

- Single solution (`QualityTestbed.slnx`) → one project (`src/QualityTestbed`)
- Targets `net10.0`, **no `global.json`** pin, one stable dependency
  (`Microsoft.Data.SqlClient`) so `dotnet build` succeeds on any current SDK
- `TreatWarningsAsErrors=false` — the smells below are warnings, not build breakers

```bash
dotnet build QualityTestbed.slnx -c Release   # succeeds
```

## Seeded findings (by category)

### Security (vulnerabilities & hotspots)
- **SQL injection** — untrusted input concatenated into queries (`Data/UserRepository.cs`)
- **Hardcoded credentials** — admin password, API key, DB connection string with password
- **Weak cryptography** — `MD5` / `SHA1` for hashing (`Security/CredentialManager.cs`)
- **Insecure randomness** — `System.Random` for session tokens
- **Hardcoded symmetric key**

### Maintainability (code smells)
- **High cyclomatic / cognitive complexity** + deep nesting — `Orders/OrderProcessor.cs`
- **Magic numbers** throughout the pricing logic
- **Empty catch block** — swallowed exception
- **Too many parameters** (8) — `Reporting/ReportGenerator.cs`
- **Dead code** — unused private method and field
- **`TODO` comment**

### Reliability (bugs)
- **Ignored return value** of an immutable-string method (`title.ToUpperInvariant();`)

### Duplication
- `Orders/DiscountCalculator.cs` and `Pricing/PromotionCalculator.cs` share an
  identical calculation body (copy-paste) for CPD / duplication detection

## Expected outcome in StormBoard

- **SonarQube scan (C#)** routes through *SonarScanner for .NET*, builds, and returns
  non-zero bugs / vulnerabilities / code smells / duplication and low ratings.
- **Native metrics** (no build required) independently flag the security hotspots,
  complexity concentration, and duplication.

> Synthetic fixture. Do not deploy. The "secrets" are fake.
