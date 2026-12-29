Role: implementer
Commit: ccdb4df3857813243601cac9cc62580cb629eecd
Verdict: tests pass (both issues)

The prompt carried no intended fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#1154

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs` | `OnRecordDeclaration` is also registered for `SyntaxKind.RecordStructDeclaration`; its summary names both kinds | RH5110-001 |

The code fix is unchanged: it reads the clauses and the opening brace through `TypeDeclarationSyntax`, which a record struct is.

### Policy owners

- Which declarations RH5110 reports: `rg -n "ConstraintClauseSyntax|\.ConstraintClauses" src --type cs -l` finds the RH5110 analyzer (the only analyzer), its code fix provider, and four formatter files. The analyzer's `Initialize` is the owner that changed.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 2 insertions(+), 2 deletions(-). No new type.

### Deleted special cases

_N/A._

### Tests run

- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110"`: 22 failed, 479 passed, as handed over.
- After it, `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- The same analyzer command with `--no-build`: 501 passed, 0 failed.
- `scripts/test.sh --configuration Debug --no-build --project architecture`: 368 passed, 0 failed.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1844

The same change as thoenissen/Reihitsu#1154, so every section above holds for it. Disputed tests or scope, architecture findings, follow-up candidates: _None._
