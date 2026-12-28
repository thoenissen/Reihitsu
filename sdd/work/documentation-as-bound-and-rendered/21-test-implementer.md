Role: test implementer
Commit: 91deb5d
Verdict: tests written

Repair round 1, the three guards of `20-implementer.md`, *Disputed tests or scope*. Guards 1 and 2 are pinned for all five rules. Guard 3 gets no test: the output it produces contradicts the specs (*Open questions*). No production code changed. The prompt carried no intended fix or hoped-for verdict.

## Tests
Both are new and in `DocumentationTextTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyIncludeInOtherLetterCaseDoesNotCountNextToInclude`, 5 rules; each with 4 contents without text and 2 with text | SHARED-DOC-010, SHARED-DOC-014, SHARED-DOC-024 | `VerifyRule`, LF and CRLF | green |
| `VerifyLineStartOfBlockCommentIsNoTextNextToInclude`, 5 rules and 3 line starts (`*` on every line, `*` on some lines, `**` on every line); each with 3 contents without text, among them a line start in an attribute value, and 2 with text, one of them a `*` that is brought in | SHARED-DOC-010, SHARED-DOC-014 | the same | green |

## Each guard taken out
Run in a temporary clone, now deleted, with its own timing log. `VerifyRule` stops at its first failure, which was under LF.

| Guard | How it was taken out | Result with it | Result without it |
|---|---|---|---|
| 1, `<Include>` next to `<include>` | the call of `HasIncludeInOtherLetterCase` | 5 green | 5 red, one per rule: 4 reports expected, 0 found |
| 2, `*` at a line start | the `Replace` in `HasOnlyElementsWithText` | 15 green | 10 red, two per rule: 3 reports expected, 0 found. The 5 rows with `*` on every line stay green, because the compiler drops that `*` |
| 3, generated part | `GetKeptDocumentation` returns `GetExpandedDocumentation`, for a partial type that of the hand-written parts | no test | no test; the probe below |

Each guard was taken out alone, and the tests of the other one stayed green.

## Open questions

### Reports on a `[GeneratedCode]` part of a partial type

The implementer's third input is a part marked `[GeneratedCode]`, and the code reports it. SHARED-DIAG-001 says that nothing is reported in code marked with the attribute, SHARED-DOC-026 names such a part as generated code, and the maintainer's decision in `sdd/changes/2026-12/documentation-as-compiled.md` (*Documentation in a generated part does not count*) says that it "is not reported". So the specified output is no report, and a test of today's output would fix a deviation in place.

Observed with a scratch test (removed), LF, for the marked part next to a hand-written part `C<T>(int a)` with a summary. The specified number of reports is 0 in every row:

| Comment of the marked part | Rule | `main` (merge base) | Branch | Branch without guard 3 |
|---|---|---|---|---|
| `<summary></summary>`, `<param name="a"></param>`, `<typeparam name="T"></typeparam>` | RH8030, RH8104, RH8111 | 1 each | 1 each | 1 each |
| top-level `<include>` that brings in `<summary></summary>` | RH8030 | 0 | 1 | 0 |
| `<include>` that brings in `<para/>` inside `<summary>`, `<param>`, or `<typeparam>` | RH8030, RH8104, RH8111 | 0 | 1 each | 0 |

- The written row is the known deviation in `squad/deferred/generated-code-attribute-partial-type-local-function.md`, seen there for RH2009.
- The reports in the last two rows do not occur on `main`; this run adds them.
- Guard 3 changes a verdict only on the marked part itself. The documentation of the hand-written parts always holds that of a hand-written part, so when all its elements have text, that part's do too. RH8031 and RH8106 are not reached: they check no types.

To decide: whether the added reports stay as part of the known deviation, or go. If they go, the last two rows are the tests to write, with no report expected. Taking out guard 3 alone clears them for this source only, where the hand-written part has no element without text; it does not make the rules skip a marked part.

## Not covered, and why
- Guard 3: above.
- An `<Include>` alone in an element, and an `<include>` alone: pinned by `VerifyIncludeInsideAnElementCountsByWhatItBringsIn`.
- A `*` inside an `<include>` element that the compiler leaves in place: SHARED-DOC-010 does not cover it.
- Code-fix and formatter classes: the rules have no code fix, and no formatter phase is touched.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~DocumentationTextTests"
scripts/test.sh --configuration Debug --project architecture
```

`DocumentationTextTests`: 219 passed, 0 failed. Architecture tests: 368 passed, 0 failed. `scripts/format.sh` changed nothing.

## Follow-up candidates
- The written row above: RH8030, RH8104, and RH8111 report a `[GeneratedCode]` part of a partial type, also on `main`. No damage to user code; the corpus was not searched. It is a further sighting for the register entry named above.
