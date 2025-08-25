
# CODE_REVIEW_CHECKLIST.md

## PR Hygiene
- [ ] Clear title & description
- [ ] Scope small and focused
- [ ] Linked work item (if applicable)

## Design & SOLID
- [ ] SRP adhered to
- [ ] Abstractions over concretions (DIP)
- [ ] Extensible without modification (OCP)

## Code Quality
- [ ] Readability & naming
- [ ] Minimal public surface area
- [ ] No dead/commented-out code

## Testing
- [ ] Unit tests cover happy & edge paths
- [ ] Deterministic; no external I/O
- [ ] AAA pattern used, descriptive test names

## Security
- [ ] Input validation present
- [ ] No secrets in code/config
- [ ] Exceptions meaningful; no sensitive data in logs
