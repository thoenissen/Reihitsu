Role: test implementer
Commit: f99786e7 (tests written on top of it; the commit holding this handover follows)
Verdict: tests written

Repair round 1, decisions 9 and 10 of `00-lead.md` (audit findings 1 and 2 of `12-auditor.md`), FMT-SPACE-040 as amended in `13-spec-author.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the worklist items. Expected values come from FMT-SPACE-040's text and third example, not from the code.

## thoenissen/Reihitsu#1440

Finding 2 (`ArgumentListSpacingRule` copies `AttachedPartGapUtilities.StartsAttachedPart`): **no new test** (`squad/coverage-first.md`). The repair changes no output, and every cell where the private copy and the shared owner differ, or where routing through the owner could change an output, is already pinned by a test I ran green on f99786e7:

| Cell | Owner difference | Pinning test |
|---|---|---|
| Invocation, object creation, element access `(`/`[` | same in both | `ArgumentListSpacingTests.SpecExampleArgumentListsAndElementAccessesAreTight`, `TokenInFrontOfAnArgumentListOrAnElementAccessLosesTheGap` (11 rows) |
| Constructor initializer, primary-constructor base type | same in both | `ArgumentListSpacingTests.SpecExampleConstructorInitializerAndBaseTypeArgumentListsAreTight`, `RecordBaseTypeAndArglistArgumentListsAreTight` |
| Implicit object creation `new  ()` → `new()` | only in the shared owner (FMT-SPACE-012 decides first) | `HorizontalSpacingRequirementTests.KeywordExceptionsGetNoSpace` |
| `with (…)` element → `with(…)` | only in the shared owner (FMT-SPACE-028 decides first) | `WithElementSpacingTests.SpecExampleRemovesTheSpaceBetweenWithAndItsArgumentList` |
| `?` of a conditional element access, `values ?[0]` → `values?[0]` | only in the shared owner, if the repair does not restrict `right` to `(`/`[` | `MemberAccessSymbolSpacingTests.SpaceBeforeConditionalElementAccessIsRemoved`, `ArgumentListSpacingTests.SpecExampleArgumentListsAndElementAccessesAreTight` (`n? [0]`) |
| `!` of a null-forgiving operator, `o !` → `o!`, `h! (1)` | only in the shared owner, same remark | `HorizontalSpacingRequirementTests.UnaryOperatorsAreTightUnlessThatChangesTheOperator`, `ArgumentListSpacingTests.TokenInFrontOfAnArgumentListOrAnElementAccessLosesTheGap` |
| Attribute, parameter list, positional pattern, rank specifier keep their gap | neither | `ArgumentListSpacingTests.ParenthesesAndBracketsOfOtherConstructsKeepTheirGap` |
| One-line gap and joined gap agree | the point of the finding | `ArgumentListSpacingTests.GapWrittenOnOneLineAndJoinedGapGiveTheSameOutput` |

The filter over these classes: 86 of 86 passed on f99786e7.

## thoenissen/Reihitsu#2179

Finding 1: FMT-SPACE-040's boundary by cause. New tests in `tests/Reihitsu.Formatter.Test/Regression/Spacing/RangeOperatorSpacingTests.cs`.

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleGapNextToADotIsKept` (third example, verbatim) | FMT-SPACE-040 | `AssertRuleResult` | fail: FMT-PIPE-021 parse-back, `a[....]`, `a[1....2]`, `a[....2]`, `a[1...5]` (CS8635) |
| `GapBetweenARangeAndADotKeepsItsSpacing` — 11 rows: no operands on either range, inner range behind a left operand, outer range in front of an inner range with a right operand, inner range without operands, run of spaces collapses, `.5`, `.5f`, `.5m`, `.5e1`, tab collapses, `^1` left operand | FMT-SPACE-040 | `AssertRuleResult` | fail, every row on CS8635 `...` in the parse-back check |
| `DotInsideANeighbourDoesNotKeepTheGap` — 4 rows: `0.5` behind, `5.0` in front, member access in front, member access behind (the other side of the boundary) | FMT-SPACE-040 | `AssertRuleResult` | pass |
| `CommentBetweenARangeAndADotKeepsItsPlace`: `arr[i .. /* c */ .5]` → `arr[i.. /* c */ .5]` | FMT-SPACE-040, FMT-SPACE-013 | `AssertRuleResult` | fail: actual `/* c */.5` (the gap behind the comment is removed) |
| `LineBreakBetweenARangeAndADotDoesNotGlueTheDots`: a plain line break, which the line-break phase joins, gives `arr[i.. .5]`; a line break with a directive is kept, `.5` indented under the bracket content | FMT-SPACE-040, FMT-SPACE-002 | `AssertRuleResult` | fail: the joined line gives `arr[i...5]` (CS8635) |

Both sides of the changed condition are covered: left side (the token in front ends with `.`: an outer range's `..` in front of an inner range's `..`, and the spread's `..` already covered by `SpreadInFrontOfARangeKeepsItsGap`), right side (the token behind starts with `.`: an inner range's `..`, a real literal with each suffix), and the non-touching dot on both sides. The range's other gap is removed in every kept-gap row.

### Not covered, and why
- **The expected value of the joined line in `LineBreakBetweenARangeAndADotDoesNotGlueTheDots`.** Not given by a spec example; derived from FMT-SPACE-002 ("a joined pair that no rule covers keeps the separator the join wrote") plus FMT-SPACE-040 (the gap is not 040's). I checked with the CLI that the element-access join takes `arr[i ..\n 2]` to `arr[i..2]`, so the join reaches this gap; I assumed it writes one space. If the join itself writes no separator, the test still asserts the only parse-safe output and the implementer should report it rather than weaken it. The directive row's indentation (20 columns, under `i`) is the current output, which the repair does not reach.
- **A left token ending with `.` other than `..`.** None exists: C# has no `5.` literal (auditor, finding 1).
- **A slice pattern's `..` beside a range.** Cannot occur (`13-spec-author.md`); `SpreadAndSlicePatternKeepTheirGap` covers the slice pattern.
- **Second pass and CRLF.** `AssertRuleResult` runs each case under LF and CRLF with a second pass and the per-phase parse-back check.
- **Code fix, Fix All, naming, unsupported shapes.** The repair narrows one rule's condition; no code fix, rename, or refusal is involved. Other failure classes unchanged from `05-test-implementer.md`.

## thoenissen/Reihitsu#2153

No change.

## Whole run

### Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~RangeOperatorSpacingTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~ArgumentListSpacingTests|FullyQualifiedName~HorizontalSpacingRequirementTests|FullyQualifiedName~MemberAccessSymbolSpacingTests|FullyQualifiedName~WithElementSpacingTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --project architecture
```

Results on f99786e7 with the new tests:
- `RangeOperatorSpacingTests`: 40 cases, 14 failed (the 11 rows, the spec example, the comment case, the line-break case, each for the reason above), 26 passed.
- Finding-2 pinning filter: 86 of 86 passed.
- Architecture: 311 of 311 passed.

`scripts/format.sh` changed nothing in the test file.

### Follow-up candidates
_None._
