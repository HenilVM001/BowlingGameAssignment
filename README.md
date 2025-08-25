
# CodeKatas.Bowling

A complete Bowling Game Kata solution aligned with your *Code Katas Guideline — Purpose & Outcomes*.

## Structure
```
CodeKatas.Bowling.sln
│
├── CodeKatas.Bowling.Console        # CLI entry point
│   └── Program.cs
│
├── CodeKatas.Bowling.Core           # Business logic (SOLID-friendly)
│   ├── Interfaces
│   │   └── IBowlingGame.cs
│   ├── Services
│   │   └── BowlingGame.cs
│   └── Exceptions
│       └── InvalidRollException.cs
│
├── CodeKatas.Bowling.UnitTests      # xUnit tests (AAA, deterministic)
│   ├── BowlingGameTests.cs
│   └── TestDataBuilders
│       └── GameBuilder.cs
│
├── CODE_REVIEW_CHECKLIST.md
├── DOD.md
└── SECURITY.md
```

## Branching Strategy (M&M-style)
- Default branch: `main`
- Feature branch example: `feature/bowling-game`
- Suggested PR rules: 1-3 reviewers, small PRs (<300 lines), all tests pass

## Build & Run
1. Install .NET 8 SDK.
2. Restore packages & build:
   ```bash
   dotnet restore
   dotnet build --configuration Release
   ```
3. Run console app:
   ```bash
   dotnet run --project CodeKatas.Bowling.Console
   ```
4. Run tests:
   ```bash
   dotnet test
   ```

## Notes
- **SOLID**: SRP in `BowlingGame`; DIP via `IBowlingGame` interface. Easily extensible for alternate scoring via strategy.
- **Security**: Input validation, no secrets in repo, safe logging approach.
- **M&M Standards**: Naming, exceptions, PR checklist, DoD included.
