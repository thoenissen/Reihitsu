Role: test implementer
Commit: (this commit)
Verdict: tests written

This is repair round 2. The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decisions 15 and 16), `16-auditor.md` (finding #4, fixtures `c`, `d`, `e`), and `17-spec-author.md`, and I took the expected values from the new RH5110-003 example (`B`/`D`/`E`) as committed in 6a063b0.

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests.cs`, directly behind `VerifyNoFixIsOfferedForATabInFrontOfTheFirstTokenOfAHeaderThatSpansLines`. Each one runs under LF and CRLF, and `→` is a tab (`ExpandWhitespaceMarkers`).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfATabOnTheFirstLineOfAHeaderOrABodyThatSpansLinesWithholdsTheFix`: the new example, verbatim (`B`, `D`, `E`) | RH5110-003 | `VerifyNoCodeFixIsOffered` | passes on the head (the guard is present); fails with the guard disabled |
| `VerifyNoFixIsOfferedForATabInFrontOfAHeaderThatSpansLinesBehindAMemberOnItsLine`: `int x;→int B<T>(int a,⏎int b) where T : class => a;` (fixture `c`, the head cell) | RH5110-003 | `VerifyNoCodeFixIsOffered` | same |
| `VerifyNoFixIsOfferedForATabInsideACommentInFrontOfTheOpeningBraceOfAMethodBody`: `void D<T>() where T : class⏎/*→*/ {⏎Foo();⏎}` (fixture `d`, the body cell) | RH5110-003 | `VerifyNoCodeFixIsOffered` | same |
| `VerifyNoFixIsOfferedForATabInsideACommentInFrontOfTheOpeningBraceOfATypeBody`: `class E<T> where T : class⏎/*→*/ {⏎int x;⏎}` (fixture `e`, the type-body cell) | RH5110-003 | `VerifyNoCodeFixIsOffered` | same |

**Failing for the right reason.** These tests pin behavior that the head already has, so they are green on it. To show that they pin the new guard and not the shared `HoldsTabInFrontOfALineOfAPart`, which already decided the older header test, I disabled the call `HoldsTabOnFirstLineOfAPartThatSpansLines(root, text, declaration)` in `RH5110…CodeFixProvider.cs` line 226 locally, ran each test, and reverted the change. Nothing from that experiment is committed. With the guard disabled, each of the four tests fails under LF and CRLF on `Assert.IsEmpty(actions)`, "No code fix may be offered for the diagnostic at …":

- `c`: [63..68) and [66..71)
- `d`: [28..33) and [26..31)
- `e`: [11..16) twice
- The example test fails first at `E`'s diagnostic, [185..190) and [198..203). The separate tests are there so that a guard narrowed to only one part kind still fails a test that names that kind.

This closes the gap #4 names: these are the first tests that fail if the guard is narrowed to the expression part.

**Implementer note.** Decision 16 simplifies the guard to "spans lines". That change must keep all four tests green, because every one of these parts spans lines.

## Scenarios (bug fix)
_Not applicable (behavior change, repair round)._

## Not covered, and why
- **The other side of the boundary for head and body parts** (a tab on the first token's line of a head or body that stands on one line, which offers the fix). A body with braces always spans lines unless it is written `{ }` on one line. The "stands on one line" side is the same code path as the expression part, where `VerifySpecificationExampleOfATabAroundTheArrowOfAnExpressionOnOneLineIsLaidOut` (`P`, `Q`) pins it. The guard iterates `GetParts(declaration)` with one condition for every part kind, so no per-kind branch exists to test.
- **Fixture `g`** (`int x; /*→*/ int G<T>(…)`). It gets no RH5110 diagnostic on `main` or on the head (16-auditor.md, *Hints*). That is pre-existing, outside the run, and already a follow-up candidate in `00-lead.md`.
- **Fix All and convergence.** The withheld cases offer nothing, and the offered paths are unchanged in this round.
- **Formatter surface.** This round changes only when the RH5110 fix is offered.
- **Other failure classes.** FC-003 is covered: these are both sides together with the round-1 tests. The other classes are as in `12-test-implementer.md`.
- **Existing tests that assert a changed output.** None. The round changes no fix result, only availability for inputs that no existing test used. I searched this test class for tab tests, and the only header tab test (`→void P<T>…`) still passes.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/async-arrow-join/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/async-arrow-join/timing.log scripts/test.sh --project architecture
```

Results on 71c1c29 plus these tests:
- RH5110 classes: 330 passed, 0 failed.
- Architecture: 331 passed.

## Follow-up candidates

_None._
