Role: test implementer
Commit: d4db05c
Verdict: tests written

Tests lane: every test pins existing behavior and passes on the unchanged tree (d4db05c, which carries the spec as of cecad89). My prompt carried no intended fix or hoped-for verdict. All expected values come from the FMT-BREAK-024 examples and the clarified requirement text, not from running the code. The skeptic's run outputs only confirmed that the candidates hold.

All new tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/WrappedIndexerAccessorListLayoutTests.cs`. `AssertRuleResult` checks pass 1 against the expected output, then a second pass against the same output, then `PhaseStabilityCheck`, under both LF and CRLF. So each test also covers idempotency (FC-010, FC-017) and the CRLF variant.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `InterfaceIndexersWrappedAtTheirBracketsKeepTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (interface example, verbatim) | `AssertRuleResult(input, expected)` | pass |
| `AbstractIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (abstract example, verbatim) | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (issue input `a01`, skeptic candidate 1) | `AssertRuleResult(input, expected)` | pass |
| `ExpandedAccessorListOfInterfaceIndexerWrappedInFrontOfOpeningBracketJoinsTheDeclarationLine` | FMT-BREAK-024 (candidate 2, "written over several lines" side) | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWrappedInFrontOfClosingBracketKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (candidate 3) | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWrappedBehindOpeningBracketKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (candidate 5, `a13`) | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWithBlankLineInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (candidate 6, `b08`) | `AssertRuleResult(input, expected)` | pass |
| `ExplicitReabstractedIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (candidate 7, `b10`; FC-024) | `AssertRuleResult(input, expected)` | pass |
| `AbstractIndexerWithWrappedModifiersKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (`a06`, joined by the modifier join, rewriter 6) | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWithWrappedParameterDefaultKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (`a08`, interior join, rewriter 7) | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWithWrappedParameterModifierKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (`a10`) | `AssertRuleResult(input, expected)` | pass |
| `InterfaceIndexerWithWrappedTypeArgumentKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 (`a04`, a wrap in the member's type) | `AssertRuleResult(input, expected)` | pass |
| `ExternIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 ("wherever the member is declared"; `b09`) | `AssertRuleResult(input, expected)` | pass |
| `PartialIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine` | FMT-BREAK-024 ("wherever the member is declared"; `b09`; FC-024) | `AssertRuleResult(input, expected)` | pass |
| `ExpandedAccessorListOfInterfacePropertyCollapses` | FMT-BREAK-024 (interface accessors count as auto accessors; property sibling, FC-016) | `AssertRuleResult(input, expected)` | pass |
| `ExpandedAccessorListOfAbstractPropertyWithWrappedModifiersJoinsTheDeclarationLine` | FMT-BREAK-024 (abstract property sibling, `p01`-like; FC-016) | `AssertRuleResult(input, expected)` | pass |

Existing tests whose output the spec diff changes: none, because no output changes. I searched the test projects for `FMT-BREAK-024`, `int this`, and `interface I` with accessor lists. The tests below already pin related values and are left unchanged:

- `AccessorListDeclarationBraceTests.SingleLineAutoAccessorIndexerRemainsUnchanged`: stable code, a one-line interface indexer.
- `AutoAccessorListLayoutTests.MultiLineAutoIndexerCollapses`: an interface indexer without a wrap.
- `AutoAccessorListLayoutTests.MultiLineAbstractAutoIndexerWithAccessorModifierCollapses`: an abstract indexer without a wrap.
- `IndexerParameterListLayoutTests.ExplicitInterfaceIndexerOpeningBracketJoinsThis`: the expression-bodied form.

## Scenarios (bug fix)
Not a bug fix (tests lane). The issue's input is covered by the third test above and passes under both LF and CRLF.

## Not covered, and why
- **Attributed-accessor sibling (`b01`, `b02`, `f01`)** — lead decision 5. The spec explicitly leaves this undecided, so a test would decide the open reading.
- **Comment or directive between `this` and `[` (`b05`, `b06`, `b07`)** — lead decision 6 and the follow-up. These cells of FC-019, FC-020, FC-021 and the *Trivia in a gap* matrix are left out on purpose. A comment behind `]` is already pinned by the untagged `AutoAccessorListLayoutTests.AutoIndexerWithSignatureCommentIsLaidOut`. The blank-line cell is covered.
- **The other side of "judged on the lines this phase gives it" (a declaration that stays over several lines)** — FC-002 and FC-003 ask for a test of this side, but the spec decides nothing for it (spec author's internal choice; follow-up candidate 1 in `00-lead.md`). The untagged `AutoAccessorListLayoutTests.AutoIndexerWithMultiLineParameterListIsLaidOut` already characterizes today's output. I added no tagged test, because one would decide the open question.
- **FC-010 members (`a07`, `b03`, `c04`, `c06`, `c07`, `d01`)** — on `main`, pass 1 differs from pass 2, so no passing test is possible in the tests lane. They are a follow-up `bug` (lead decision 4).
- **The rest of the skeptic's holding members (`a09`, `d08`, `d02`, `d03`, `d04`, `b12`, `p02`, `p04`, `p05`)** — the one-line result depends on which rewriter does the join. Each rewriter is covered by at least one test: modifiers (rewriter 6) by `a06`, the parameter interior (rewriter 7) by `a08` and `a10`, the brackets (rewriters 8 and 11) by the bracket tests, and the type by `a04`. This is a sampling choice, not a single-call-site proof. These cells have no test.
- **Failure classes that do not apply:**
  - Code-fix classes (FC-007, FC-008, FC-009, FC-018, FC-030, FC-043): no code fix formats an indexer's accessor list (skeptic, *Premise*; RH5408 non-goal).
  - Analyzer parity (FC-013, FC-014): indexers are an RH5408 non-goal.
  - Unsupported shapes (FC-038 to FC-042): no shape is declared.
  - Literal and identifier classes (FC-022, FC-023, FC-036): no literal or rename is involved.
  - Node-level entry points (FC-028): the skeptic named none as involved.
  - FC-035: the expected values come from the spec.
- **Matrices that do not apply:** *Both sides of a removed token* (no token is removed), *Documentation-comment ownership* (no declaration is moved), *Tokens that touch* (no `SyntaxFactory` construction), *Picking the last element* (no positional pick).

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.WrappedIndexerAccessorListLayoutTests"
scripts/test.sh --project architecture
```
Results on d4db05c plus the new file: 16 of 16 passed; architecture 282 of 282 passed.

## Follow-up candidates
_None new._ The FC-010 bug, the multi-line declaration question, and the attributed-accessor reading are already in `00-lead.md`.
