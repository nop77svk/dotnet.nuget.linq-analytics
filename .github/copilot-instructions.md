# Repository instructions

## General guidelines

- When you're in doubts or confused, ask questions! Do not guess!
- If I'm talking contradicting stuff or utter nonsense, let me know!
- If I'm asking questions, answer only those questions! As for your additional suggestions, just list them briefly, do not be overly verbose about them!

## Code quality guidelines

- No inline comments in the code, except for one-line Arrange/Act/Assert test-phase separators and necessary "why" comments on hard-to-understand code parts.
- No ADRs in the code allowed.
- No compiler+analyzer warnings allowed.
- Use available libraries/NuGet instead of implementing solutions on your own. Must have no vulnerabilities.
- No magic constants allowed. Always use enums and/or named constants.
- It's forbidden to suppress build/analyser warnings on your own. You can only suggest such suppressions.

## C# formatting

- For fluent API chains, indent every method called after `Window()` one level farther than `Window()`. Call to `.Result()` unindents the following code.

## Testing guidelines

- Each test method contains one-line comments separating "arrange," "act," and "assert" phases, if they exist.
- Define expected values in an `expected` variable during the `Arrange` phase.
- Define observed values in an `actual` variable during the `Act` phase.
- Tests must cover happy paths and pessimistic paths and edge cases.
- You may freely add tests. You may update/delete tests you added. Updates and deletions of existing tests added by anyone else must be approved prior to source control commit.

## Source control guidelines

- No secrets in the repository allowed.

## CI/CD guidelines

- Everything in CI must be either for bash or for PowerShell Core. Use whichever results in shorter code.
- CI steps longer than 3 lines must be moved to their own script files under .github/ci folder.
