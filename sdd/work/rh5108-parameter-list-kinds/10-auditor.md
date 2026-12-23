Role: auditor
Commit: ca35f1a02b0e1c5806c872f1daaf0e0f73a9b969
Verdict: pass

Both issues pass. The prompt and the handovers carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#1158

### Scope

Full audit. Head ca35f1a02b0e1c5806c872f1daaf0e0f73a9b969, base dedcf3135b256798707d15ddecea0a54cc586388 (`git ls-remote origin refs/heads/main`, merged into the head). The diff is what the handovers describe: one analyzer, two test files, the RH5108 spec, the rule page, one change doc, and the run's folder.

"Done when" of the issue: the change doc records the extension; RH5108-001 names the four kinds (and the interface); each input is reported and fixed in one application; each has regression tests. The issue comment's two shapes (a lambda and an anonymous method with both parameters on the line behind `(`) are `f` and `g` of the RH5108-003 example and its test.

### Findings

_N/A — none._

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which lists are checked | every `SyntaxKind.ParameterList` with at least one parameter | the same registration in RH5107 and RH5109; `ParameterListParentPolicy.IsClosingParenthesisCovered` (RH5106) names every owner; the formatter lays out all of them (FMT-BREAK-011, FMT-BREAK-012); the code fix takes the nearest `ParameterListSyntax` of the reported token and reads no owner | yes. The first token of a first parameter never lies in a nested parameter list, so analyzer and fix mean the same list | ok |
| The first parameter holds no token (new guard) | `Parameters[0].GetFirstToken()` is `SyntaxKind.None` | the location of the diagnostic is that same token | yes. A parameter with any token (`int`, `ref`, `[A]`) is still judged | ok |
| The gap a join crosses (unchanged) | trailing trivia of `(`, leading trivia of the first token | fix: `LeadingAndInteriorContainsCommentOrDirective` over the whole list, the leading trivia of `(` included; formatter: the same gap | the fix guards more than the analyzer, as RH5108-004 states | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which parameter lists a rule covers (`rg "SyntaxKind.ParameterList\b\|ParameterListParentPolicy" src`) | RH5108 now has none of its own; `ParameterListParentPolicy` serves RH5105 and RH5106 only | ok; the change removes an owner list |
| Trivia that keeps a gap unreported | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` | ok |
| Parts and guard of the list fix | `ConstructPartsCodeFixUtilities.GetParameterParts`, `MayLayOutParameterList` | ok, unchanged |

### Assertion adequacy

`A` is the analyzer test class, `F` the formatter test class of RH5108.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| A `SpecExampleLists...AreReported`, `SpecExampleListOfAnInterfaceIsReportedAndFixed` | each new kind is reported on its first token | a kind is missing or located elsewhere | exact diagnostics, LF and CRLF | ok |
| A `SpecExampleListsWithTheFirstParameterOnTheOpeningLine...`, `ListsWithoutAParameterInParentheses...` | the boundary: same line, no parameter, no parentheses, brackets | any diagnostic | exact (none) | ok |
| A `SpecExampleCommentOrDirective...EveryKindOfList`, `BlockCommentDirectiveOrDisabledText...` | SHARED-JOIN-001 for the new kinds | any diagnostic | exact (none) | ok |
| A `ListWithAnEmptyFirstParameter...`, `ListWithASkippedToken...`, `IncompleteFirstParameterWithAToken...` | both sides of the new guard for 17 owners | a diagnostic without a location; a missing diagnostic for a parameter with a token | exact; the first also asserts that 17 lists parse with an empty first parameter | ok |
| A `SpecExampleFixLaysOut...`, the six `FixLaysOut...` tests, `FixKeepsTheOpeningParenthesis...` | RH5108-003: exact layout, code outside the list kept | any other text, a line-ending drift, a further needed pass | `VerifyEachCodeFixWithEndOfLine` (exact text, line endings after each fix) | ok |
| A `CommentOrDirectiveInFrontOfTheOpeningParenthesis...`, `CommentOrDirectiveInTheListOf...`, `NoFixIsOffered...SyntaxError` | reported, no fix | a registered action | `VerifyNoCodeFixIsOffered` | ok |
| A `FixAllLaysOutTheListsOfNestedLambdas...`, `FixAllLaysOutALambdaParameterListOnALine...` | one Fix All equals the single fixes in document order | a second iteration or stale columns | `VerifyFixAllInOneIterationWithEndOfLine` | ok |
| F `VerifyFormatterFixesTheListOfALambda...`, `VerifyFormatterFixesThePrimaryConstructorList...` | formatter output is not reported (FC-013) and is stable | a remaining diagnostic, other text, a second pass that changes something | `VerifyFormatter`, LF and CRLF | ok |

Every changed expected value is decided: the new reports and fix results by the maintainer's answers in the change doc's `Decisions` and by RH5108-003; the withheld fixes by RH5108-004 and RH5108-005, unchanged; the empty first parameter by SHARED-DIAG-007 with RH5108-002, unchanged (`00-lead.md`, decision 5); the formatter texts by unchanged FMT requirements (decision 4). The rule page equals change 5 word for word.

### Failure classes dismissed

Checked by a run or a trace, and holding:

- FC-001, FC-002, FC-003, FC-005, FC-019, FC-020, FC-021 — table *Guard scope*; the runs in *Whole run* cover `//`, `/* */`, `/** */`, `///`, `#region`, `#pragma`, and `#if` in and next to the list, and a blank line in the gap.
- FC-004 — no fix was offered where the list holds a comment or directive; comments outside it kept their place.
- FC-007 — inside the list, none; RH5201 and RH5203 behind it are recorded in change 2.
- FC-008, FC-026 — `DocumentOrderFixAllProvider` finds each diagnostic again on the changed document; two lists on one line and nested lists converge.
- FC-013, FC-014 — the formatter joins every list; the wrap by width breaks a parameter list behind its commas only (`WidthConstruct`), so it never writes a reported shape. Checked with over-long class, struct, lambda, and anonymous-method lists.
- FC-010 — a second formatting pass of the fixtures changed nothing.
- FC-015, FC-030 — table *Policy ownership*; the fix writes the list only.
- FC-016, FC-027 — all owners and the parents of a lambda, top-level statements, `for` and `catch ... when` headers, and a switch arm included.
- FC-022 — interpolated, verbatim, and raw strings around and behind a lambda's list keep their text.
- FC-046 — constant work per list. One fix in 150 nested lambdas took as long as the RH5106 fix in the same nesting (4.5 s and 4.8 s for the whole command, both line endings).
- FC-017, FC-033, FC-034, FC-035 — table *Assertion adequacy*; the expected texts come from the spec, not from the patched analyzer (`04-test-implementer.md`).
- FC-031 — the summary and the comments of `OnParameterList` and the comment in `GetFixAllScenario` describe the new code.

Cannot reach the change: FC-006, FC-018, FC-023, FC-024, FC-025, FC-036, FC-045 (no rename, type lookup, or token change); FC-009 and FC-028 (the fix is unchanged); FC-011, FC-012, FC-029, FC-032 (no formatter code changed); FC-037 (not a comment-only change); FC-038 to FC-043 (no unsupported shape or precheck changed); FC-044 (no result is modelled).

### Architecture findings

_None._

### Hints

- The RH5108 spec does not name the case of an empty first parameter (`void M(⏎, int b)`); it follows from SHARED-DIAG-007 and RH5108-002 only when both are read together, and the code comment names the first. No requirement is violated.

### Follow-up candidates

_None_ beyond the cleanup of `ParameterListParentPolicy.IsClosingParenthesisCovered` that `00-lead.md` already holds.

## thoenissen/Reihitsu#1843

### Scope

As for thoenissen/Reihitsu#1158. The issue asks for option A for a class and a struct; the maintainer chose it, and both are reported and fixed.

### Findings

_N/A — none._

### Guard scope

_N/A — the same guards as for thoenissen/Reihitsu#1158._

### Policy ownership

_N/A — the same policies as for thoenissen/Reihitsu#1158._

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| A `FixLaysOutThePrimaryConstructorListOfAClassAndAStruct` | RH5108-003 for a generic partial, a nested, and a body-less class, a parameter over two lines, a `readonly ref struct`; the base list and the constraint stay | any other text | `VerifyEachCodeFixWithEndOfLine` | ok |

The shared tests above also hold `class P` and `struct S`.

### Failure classes dismissed

As for thoenissen/Reihitsu#1158. FC-024: `partial` and `file` types were part of the runs.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

Fixtures were kept outside the repository. LF and CRLF gave the same results.

| Check | Result |
|---|---|
| `scripts/apply-fix.sh RH5108 --max-iterations 40` on two files that take 12 fixes each: a list nested in a parameter, raw, verbatim, and interpolated strings, `for`, `catch ... when`, a switch arm, a cast, a class whose `(` starts a line, an interface, a struct | `4 fixed`; each result is the layout RH5108-003 states. The default limit of 10 iterations is too low for 12 fixes |
| the same on top-level statements | `fixed` |
| the same on a file of lists with comments and directives | fixed or `no-fix-offered`, as RH5108-004 states |
| `scripts/format.sh` twice, then `--diagnostics-only RH5108` | the second pass changed nothing; no diagnostic in a formatted file. One file was refused for a `#region` inside a parameter list (FMT-UNSUP-023) and stays reported |
| `scripts/lane-check.sh behavior-change` | `LANE CHECK: confirmed` |

No tracker number, `TODO`, or commented-out code in the changed C# files. No edit lies outside the run's scope. No test was run again: no finding turned on one.
