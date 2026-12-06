Role: test implementer
Commit: 11bc4a28
Verdict: #1291: tests written; #2099: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to set aside. Lane: tests (specs and tests for existing behavior). Every new test passes on the unchanged production code. All new tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/LineBreakRequirementTests.cs` and use `AssertRuleResult(input, expected)`, which checks the exact first-pass output, the second pass (idempotency), and the phase-stability check, under LF and CRLF. Expected values come from the spec's `Example:` output blocks. For the three tests that are not spec examples, they come from the requirements' normative sentences and inline cases. I confirmed every fixture compiles (`scripts/compile-fixture.sh`) and that `scripts/format.sh` gives the expected text.

## thoenissen/Reihitsu#1291

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleConditionalWithBranchLaidOutOverSeveralLinesGetsOneBranchPerLine` | FMT-BREAK-018 | `AssertRuleResult` | pass |
| `ConditionalWithListPatternBranchWrappedAtJoinedGapGetsOneBranchPerLine` | FMT-BREAK-018 | `AssertRuleResult` | pass |
| `SpecExampleInitializersAssignedInsideAnObjectInitializerAreLaidOutOverSeveralLines` | FMT-BREAK-021 | `AssertRuleResult` | pass |

- The first test is FMT-BREAK-018's new example, covering both sides:
  - inserted line breaks count: `t` with an initializer branch, `f` with a lambda-block branch;
  - a removed line break does not count: `g`, `b ? x⏎=> x : null`.
- The second test covers the inline claim in FMT-BREAK-018's first bullet: a branch that is a pattern FMT-BREAK-022 wraps (`b ? o is [not⏎null] : false`) spreads the conditional.
- The third test is FMT-BREAK-021's example from round 01: `L = { 1, 2 }` and `Inner = { X = 1 }` inside a multi-line `new C { … }`.

### Not covered, and why
- **FMT-BREAK-018 `Why:` P11 sentence (RH5308 does not report the spread case).** It is analyzer behavior, not a requirement of this spec's phase. The spec author checked it with `apply-fix.sh RH5308` (03-spec-author). RH5308's own spec is outside the run, and its RH5308-001 wording is already a follow-up candidate.
- **Inserted-side siblings with an anonymous method** (`k > 0 ? delegate { return 1; } : null`, `[delegate { return 1; }, null]`). Already pinned at exact output by `AnonymousMethodAlignmentTests` (`tests/Reihitsu.Formatter.Test/Regression/Indentation/AnonymousMethodAlignmentTests.cs`, fixture lines 114 and 121). That test is not tagged FMT-BREAK-018 or FMT-BREAK-022. I left it as it is because it covers them only incidentally.
- **`Inner = { X = 1 }` written on one line inside a one-line `new C { … }`.** Pinned by `AssignedInitializerBraceJoinTests` (around line 118). `L = { 1, 2 }`, a plain collection initializer with literal elements inside a multi-line object initializer, was not pinned, so the spec example test was written.
- **Nested conditional on one line inside a collection expression, an argument list, or a complex element initializer.** Not tested, per lead decision 9: it fails FMT-PIPE-004 on today's code and is a follow-up bug.
- **Failure classes.** The run changes no production code, so no failure class can reach changed code. The catalog matrices apply only to a change, which this run does not make.
  - The tests do cover FC-017 (two passes, LF and CRLF, through the helper) and FC-003 (both sides of each condition in the clarified sentences).
  - FC-019 (a comment or directive in a join gap): the formatter refuses those gaps under FMT-UNSUP-008 and FMT-UNSUP-014, and existing tests cover that. This run states nothing new about it.

### Follow-up candidates
_None_ beyond those already in `00-lead.md`.

## thoenissen/Reihitsu#2099

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleCollectionWrappedOnlyAtAJoinedGapKeepsOneElementPerLine` | FMT-BREAK-022 | `AssertRuleResult` | pass |
| `CollectionWrappedOnlyAtFurtherJoinedGapsKeepsOneElementPerLine` | FMT-BREAK-022 | `AssertRuleResult` | pass |
| `SpecExampleElementLaidOutOverSeveralLinesWrapsItsCollection` | FMT-BREAK-022 | `AssertRuleResult` | pass |
| `ListAndConditionalAroundJoinedDeclarationExpressionAreJudgedAsTheLineTheyBecome` | FMT-BREAK-056 | `AssertRuleResult` | pass |

- **First test: FMT-BREAK-022 example (a), removed line breaks** (decision 6, the covering test the issue asks for). It contains:
  - `[x⏎=> x]`;
  - the one-line control `[x => x]`;
  - `o is [not⏎null]`;
  - the three thoenissen/Reihitsu#2061 inputs `[x⏎+= 1, y]`, `[Ov(out⏎var z), y]`, `[e.⏎B, y]`, which pin answer 3A.
- **Second test: joins that FMT-BREAK-022's first bullet names but that no test pinned with the enclosing layout.** I found no test for these with `rg '\[(new|static|-|\(\w+\)|>|\w+ is)\s*$'` over the formatter and analyzer test projects. Each case has at least two elements:
  - cast: `[(object)⏎x, y]`;
  - `is`: `[p is⏎string, b]`;
  - `new`: `[new⏎D(), null]`;
  - prefix operator, FMT-BREAK-050: `[-⏎x, y]`;
  - lambda modifier: `[static⏎v => v, null]`;
  - relational pattern, FMT-BREAK-049: `q is [>⏎1, 2]`.
- **Third test: FMT-BREAK-022 example (b), inserted line breaks (1A).** It contains:
  - `[new D { X = 1 }]`;
  - `[() => { return 1; }]`;
  - a dictionary's complex element initializer `{ "a", new D { X = 1 } }`.
- **Fourth test: the side of FMT-BREAK-056's new sentence that today's code meets.** `N(Ov(out int⏎z), 2)` and `b ? Ov(out int⏎w) : 0` each end on one line. The only existing FMT-BREAK-056 list case (`DeclarationTypeNameJoinTests.DeclarationExpressionsInAnArgumentAndATupleJoinTheirDesignation`) has a single argument, so it cannot tell "judged as the line it becomes" from "judged as written".

### Not covered, and why
- **The FMT-BREAK-056 case of FMT-BREAK-022's first bullet** (`[Ov(out int⏎z), 2]`, `q is [var⏎y, 2]`). It fails on today's code (one line), and per lead decision 9 and 03-spec-author it is a follow-up bug whose reproduction tags FMT-BREAK-022. No test was written.
- **The nested-conditional member of the inserted bullet** (`[b ? 1 : c ? 2 : 3, 4]`, `{ 1, b ? 1 : c ? 2 : 3 }`). It is not idempotent today (FMT-PIPE-004) and is a follow-up bug (decision 9).
- **Joins already pinned with the enclosing collection layout, so no new test** (`coverage-first.md`):
  - `=>` in a collection: `LambdaArrowJoinTests.ArrowJoinsTheParameterListInEveryForm`, row "Element of a collection expression";
  - assignment operator: `AssignmentInsideArgumentListTests` (`M([x⏎+= 1, y], y)`);
  - argument list: `ArgumentListLineStartTests.CollectionExpressionInListElementIsJudgedAsWrittenAroundJoinedArgumentList`;
  - element access: `AttachedPartLineStartTests` (FMT-BREAK-040);
  - postfix operator: `PostfixOperatorJoinTests` (FMT-BREAK-053).
  
  These are the skeptic's matrix rows. Example (a) repeats `=>` and `+=` only because it is the spec example.
- **FMT-BREAK-041's closing-sentence contrast** `N(x⏎=> x, 1)`, which becomes one line, is pinned by `LambdaArrowJoinTests`, row "Argument".
- **FMT-BREAK-039, -040, -041, -053.** Wording only, no new examples. Their existing tagged tests are unchanged.
- **Tests that assert an output the spec diff changes.** None: the run changes no output. I did not update any existing test.
- **Failure classes.** Same as for #1291: no production change. Nesting (FC-027) is stated in no changed sentence beyond what the skeptic ran (`[[x⏎=> x]]`). No test was added for it.

### Follow-up candidates
_None_ beyond those already in `00-lead.md`: the FMT-BREAK-056 collection bug, the FMT-PIPE-004 nested-conditional bug, and recording 3A on thoenissen/Reihitsu#2061.

## Whole run

### Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.LineBreakRequirementTests"
scripts/test.sh --project architecture
```
- Formatter filter: Passed 28, Failed 0 (21 existing tests and 7 new).
- Architecture: Passed 282, Failed 0.
- `scripts/format.sh` on the test file: 0 of 1 files changed.

Changed file: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/LineBreakRequirementTests.cs` (7 new test methods, no existing test changed).
