Role: spec author
Commit: b52eb92 (the edit to `scripts/README.md` is in the commit of this handover)
Verdict: text written

Repaired finding 1 of `05-auditor.md`, in the paragraph at `scripts/README.md:7`:

- The first sentence now claims only that scripts do not fail on the CLI package file.
- A new sentence names the remaining package collision: `build.sh` and the package of `src/Reihitsu.Analyzer.Package`.
- The sentence about a direct `dotnet build` said "the project" and "it"; with two packages in the paragraph it now names `src/Reihitsu.Cli` and "the CLI package".

Basis: `Reihitsu.Analyzer.Package.csproj` sets `GeneratePackageOnBuild` to `true` without a condition; no project references it, only `Reihitsu.sln` contains it, and `build.sh` is the only script that builds the solution. The failure on a held file is the auditor's reproduction, not repeated here; the sentence says "can fail" because parallel runs were never seen to fail on it.

Checks:

- `scripts/verify-text-only.sh --base bfccb17 --head worktree --no-install`: `TEXT-ONLY PROOF: PASS — base=bfccb17 head=worktree — 3 changed file(s) (3 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`. Run before this handover was written.
- `scripts/test.sh --project architecture --no-install`: 331 passed, 0 failed.

## Changed requirements
_None._

## Examples for the tests
_None._

## Examples checked
_None._

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._ The analyzer package collision is already in `00-lead.md`.
