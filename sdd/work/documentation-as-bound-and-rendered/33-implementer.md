Role: implementer
Commit: b31eac7
Verdict: tests pass

**Blocks the validator, not this step:** the Release build of `Reihitsu.Analyzer.Test` fails with RH2111, because `PartialTypeDocumentationTests` has 3292 lines of code (limit 3000). It is the only error there. See *Disputed tests or scope*.

Repair round 1, row 19 of *Decisions taken* and batches 4 and 5. The prompt asked for one owner of the decision and for no repeated work per declaration; it carried no hoped-for verdict.

## Changes
Files are in `src/Reihitsu.Analyzer/`.

| File | What changed | Requirement |
|---|---|---|
| `Core/PartialTypeDocumentation.cs` | New `GetMarkedParts`: the parts of a type that `[GeneratedCode]` marks, on the part or on a type declaration around it, computed once per type from the answer of the containing type. `GetGeneratedPartPredicate` and `IsInMarkedPart` both read it; the attribute was read per declaration before | SHARED-DOC-026, SHARED-DIAG-001, RH8030-001, RH8101-001 |
| `Rules/Documentation/` RH8032, RH8033, RH8101, RH8108, RH8306 | The guard at the start of the action returns when `IsInMarkedPart` holds, before the documentation is expanded | SHARED-DIAG-001 |
| `Rules/Documentation/` RH8031 | The report on the `extension` keyword asks `IsInMarkedPart`; the reports on elements already did, in `DocumentationText` | SHARED-DIAG-001 |

RH8001 to RH8010, RH8030, RH8035, RH8036, and the reported part of RH8108 needed no code of their own: they follow from `PartialTypeDocumentation.Create`.

## Policy owners
- `rg -n "GeneratedCodeAttribute|IsInMarkedPart|GetMarkedParts" src -g '*.cs'`: `PartialTypeDocumentation` is the only place that reads the attribute. The six analyzers and `DocumentationText` only call `IsInMarkedPart`.
- Whether a file is generated stays with `PartialMemberUtilities.IsGeneratedCode`. The rules do not ask it for their own declaration, because the compiler does not run them in such a file.

## Cost
Scratch cost tests (deleted) on `AnalysisCostVerifier`, Debug, LF and CRLF (the two rows over the bound stopped under LF):

| Input, growing by 8 | Result |
|---|---|
| Methods (RH8101) and properties (RH8306) in one type: without attributes, with one, and with as many attributes as members | within the bound |
| Nested generic types (RH8108): type without and with an attribute, two parts, first part marked | within the bound |
| Parts of one type with a property each (RH8306) | over the bound (20) without an attribute too: ratio 29.3 without, 31.5 with one on each part; 631 ms and 841 ms at 2400 parts |
| Extension declarations in one class (RH8031) | the same: 28.8 and 27.1; 245 ms and 251 ms at 1600 |

The last two grow as much without an attribute, where the new check ends at the syntax, so the growth is not from this change. I did not profile where it comes from; that the compiler looks up a symbol among all parts or all extension declarations is an assumption. `main` was not measured. On the many-parts input the check adds about a third.

## Production diff size
Whole run, `git diff --shortstat origin/main -- src`: 16 files changed, 802 insertions(+), 164 deletions(-). This round's step: 7 files changed, 79 insertions(+), 20 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
All with `scripts/test.sh`, Debug.

- `PartialTypeDocumentationTests`, before: 96 failed, 130 passed, as handed over. After: 226 passed, 0 failed.
- `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation|FullyQualifiedName~GeneratedCodeTests"`: 3251 passed, 0 failed.
- `--project cost --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation"`, next to no other load: 33 passed, 0 failed. **Debug, not Release** as in earlier rounds, because of RH2111.
- `--project architecture`: 368 passed, 0 failed.
- Release: `src/Reihitsu.Analyzer` compiled without a warning or error as part of the failed Release test build.
- `scripts/format.sh` on the seven files: 0 formatted.

For the run's note: in `timing.log`, leave out the failed Release run and the two failed Debug cost runs (12 passed, 6 failed; 10 passed, 4 failed); the failures are the scratch tests above.

## Disputed tests or scope
- **RH2111 on `PartialTypeDocumentationTests`** needs an owner before the validator runs. Recommendation: the test implementer moves the tests of marked parts (`...GeneratedCodeAttribute...`, `...MarkedOuterPart...`, and their examples) into a test class of their own, unchanged. I did not touch the test file. The cost tests should then run once in Release.
- Test gap, for the lead: no cost test pins that a type's attributes are read once per type. The first row of the cost table is the input.

## Architecture findings
_None._

## Follow-up candidates
_None._
