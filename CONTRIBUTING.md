# Contributing to Home Services Platform

## Branching

| Branch | Purpose |
|---|---|
| `main` | Production — protected, CI must pass to merge |
| `develop` | Staging — merge features here first |
| `feature/*` | New features |
| `fix/*` | Bug fixes |
| `chore/*` | Config, deps, tooling |

## Workflow

```bash
# Always branch from develop
git checkout develop && git pull
git checkout -b feature/your-feature-name

# Commit using conventional commits
git commit -m "feat(scope): what you did"

# Push and open a PR to develop
git push origin feature/your-feature-name
```

## PR checklist

- [ ] Tests pass locally (`ng test`, `dotnet test`)
- [ ] No lint errors (`ng lint`)
- [ ] No secrets or `.env` files committed
- [ ] PR description explains what changed and why

## Commit types

- `feat` — new feature
- `fix` — bug fix
- `chore` — tooling, deps, config
- `docs` — documentation only
- `test` — adding or updating tests
- `refactor` — code change with no behaviour change
