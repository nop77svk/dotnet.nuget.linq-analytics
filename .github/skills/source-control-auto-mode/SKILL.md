---
name: source-control-auto-mode
description: Guidelines for automatic/agentic branching and committing in version control.
---

# Instructions

- When on `main` or `master` branch, create a branch first.
- If you're implementing a plan, commit each of the steps from your plan.

## Rules on automatic commits

- Use "Pierre's Copilot" as your GIT username.
- Commit message has the form of: a bullet character -> whitespace -> single line on "what has changed" -> newline -> newline -> several lines on "why it has changed".

## Rules on commit message bullets

- ➕ for feature additions
- 🛠 for feature fixes
- 🔧 for small/cosmetic code fixes
- 🧹 for code cleanups
- 💣 for potentially code-breaking changes
- 🤘 for all planned steps implemented, codebase can be built, there are no compiler warnings, all available tests are green

## Rules on branch naming

- Branch names use the lower snake case.
- New features - put into `/feature/<feature-description-slug>`.
- Refactorings, code reorganisations, adding tests - put into `/internal/<feature-description-slug>`.
- Bug fixes - put into `/fix/<fix-description-slug>`.
- Releases - put into `/release/<classic-semantic-version-with-dots-instead-of-lower-snake-case>`.
- If implementing something based on an issue management system (Jira issue, GitHub issue, whatever other system's task/issue), prefix the branch name with the issue management name (`jira`, `github`, `whatever-other`) and the respective issue number, append `-` and the actual branch description slug.
