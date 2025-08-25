
# SECURITY.md

## Input Validation
- Validate all inputs (range checks for `Roll(int pins)` ensure 0..10).

## Secrets
- Do not commit secrets. Use environment variables or a secret manager (e.g., Azure Key Vault, dotnet user-secrets).

## Logging
- Avoid logging sensitive data. If logging is added, prefer structured logging and sanitize content.

## Static Analysis
- Recommended: `dotnet format`, Roslyn analyzers, and SonarLint. Treat warnings as build warnings or errors as appropriate.
