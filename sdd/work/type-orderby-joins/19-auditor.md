Role: auditor
Commit: 0ab0ddbcc55b15b7e55d58bd7a1828af0516835c
Verdict: findings

## Scope

Repair delta (round 2) against `b868647b`. Head `0ab0ddbc`; base `origin/main` `c4d9a26b`, which `git ls-remote` confirms and which is merged. The merge `48dffc5` touches no production file of the run. The repair is `640e91c` (specs, change doc), `ea1679a` (tests), and `2484503` (a remark); no compiled production code changes. `scripts/lane-check.sh behavior-change` confirms the lane. The prompt carried no intended fix or hoped-for verdict.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Answer 10 decides option A. The change doc, FMT-PIPE-035, FMT-BREAK-073, and RH5403-003 state it. Every ordering the finding named joins (tests, and the run below). A member it did not name is #4 |
| 2 | closed | The remark is limited to a comma on a later line and says that a gap on the ordering's line can hold a comment and is left as it is, which is what the code does |
| 3 | closed | The `?` and the `*` are in backticks |

Run besides the static trace, with fixtures outside the repository, LF and CRLF:

- `scripts/apply-fix.sh`: 63 kinds of ordering, each as the first and as a middle ordering, through RH5403 and RH5102 (252 files), and 62 of them as an index-list element in an RH5403 header. One application corrects every file, apart from the RH5102 files whose argument holds a comment, for which no fix is offered.
- Three orderings (a one-line lambda block, the same block with an attributed local function, a block over several lines) through RH3005, RH5101, RH5303, RH5304, RH5305, and RH5308. This closes the open point of `15-test-implementer.md`, that the other fixes use the same path: all six give the same result as RH5403, except where RH5303 lays out a part that cannot keep its lines. RH5417 offered no fix on the fixture, so it is not shown.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | high | `LineBreakListRewriter.SpansLinesAfterThisPass`, read by `VisitOrderByClause`; FMT-PIPE-035 (*Joins inside a part*, last paragraph), FMT-BREAK-073, RH5403-003 | FC-027, FC-044 | #1 | same requirement | An ordering on one line that holds a local function with an attribute list keeps the clause wrapped in a part. The clarified specs require the join. See *Finding 4* | Refuse the class: FMT-PIPE-035 states that an element holding an attribute list of a local function keeps the line breaks of its list, and one test pins it. Owner: the lead decides (repeat); then spec author and test implementer |
| 5 | medium | FMT-PIPE-035, *Joins inside a part*, last paragraph: `this[xs.Count(z => { return true; }),⏎2]` | FC-017 | – | PR-introduced | The repair states a new MUST with its own example for an index list inside a part, and answer 10 rests on that behavior ("as it does for an index list"). No test pins it: no test tagged FMT-PIPE-035 or SHARED-FIX-013 holds a wrapped index list in a part with an element that only the formatter would split. `15-test-implementer.md` leaves it out because the run does not change index lists. The output is right at the head | Add the index list, both sides, to the RH5403 header tests. Owner: test implementer |

Finding 4 is high because a stated requirement does not hold. No code is lost, the result compiles, the fix converges, and the output is that of `main`.

### Finding 4

Input, RH5403 (it compiles):

```csharp
foreach (var x in from y in xs orderby y, xs.Count(z => { [Obsolete] bool F() => true; return F(); }),
    -y select y) { M(xs); }
foreach (var x in from y in xs orderby y, xs.Count(z => { bool F() => true; return F(); }),
    -y select y) { M(xs); }
```

The fix keeps the line break behind the comma in the first header and joins the second one. Both lambdas stay on one line. FMT-PIPE-035 says that a line break "the phase would only write does not" count, and answer 10 names the one-line lambda block and the anonymous method block without an exception.

Cause: `SpansLinesAfterThisPass` lays out the attribute lists of the element before it reads its lines (`_attributeFormatter.Visit`). That writes the line break behind the local function's `]`, and the ordering then counts as one over several lines. The part never gets that line break. Every other line break of the formatter in a one-line ordering is written by another rewriter, whose result `KeptParts` has already put back.

The class is every line break the phase would only write into an ordering on one line in a part:

| Axis | Fails (line break kept) | Holds (joined) |
|---|---|---|
| What the formatter would split | an attribute list of a local function, one list or several, in a lambda block and in an anonymous method block | a block with an `if`, or with a local function without an attribute; a constraint on a local function; an attribute on a lambda, its return value, its parameter, or a type or value parameter of a local function; nested conditional; switch expression; object, collection, array, multi-dimensional array, and anonymous-object initializer; `with`; property and list pattern; nested query |
| Line break | behind the comma; in front of it | – |
| Depth | also in an `orderby` of a query nested in an ordering, where both clauses stay wrapped | every nested case without the attribute |
| Construct | `orderby` clause; index list (byte-identical code, so the same on `main`) | – |
| Fix | RH5403, RH5102, RH3005, RH5101, RH5304, RH5305, RH5308 | – |

The chain layout, which the same method also applies, fails nowhere: a wrapped chain in which it removes one line break and writes another lays out the whole part (*Joins inside a part*, case 3), and it splits no chain on one line.

The class is rare, so the refusal is the suggested change. The change doc's *Code fixes* bullet and its sentence "The same holds for every ordering that is written on one line and that only the formatter would split" need the same limit. It leaves the construct as written, as on `main`, so it opens no output question.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An ordering or an index element in a part spans lines | the element after its attribute lists and chains are laid out | what `KeptParts.KeepAfterLineBreakRewriter` leaves of the element | they differ for a local function's attribute list | #4 |

The repair changes no predicate; the other rows of `13-auditor.md` stand.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| How an element in a kept part is judged | spec: FMT-PIPE-035; FMT-BREAK-073 and RH5403-003 point to it. Code: `SpansLinesAfterThisPass` | one owner; #4 |
| "apart from the line breaks a join removes inside it" | SHARED-FIX-013 and the 13 rule specs the repair edits; `rg` finds no normative sentence with the old words. The remaining "formatting would join" stand in example captions of joins that formatting makes too | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5403 `VerifyFixJoinsAnOrderByClauseInTheHeaderWithAOneLineOrdering…`, RH5102 `VerifyFixJoinsAnOrderByClauseInAnArgument…` | the clause joins and the ordering keeps its line | a kept line break, a split ordering | `VerifyCodeFixWithEndOfLine`, LF and CRLF | as strong; the member of #4 is missing |
| RH5403 `VerifyFixJoinsEveryLineBreakAroundTheCommas…` | both sides of a comma, a blank line, first, middle, and last ordering | any other text | as above | as strong |
| RH5403 `VerifyFixKeepsAnOrderByClauseInTheHeader…`, RH5102 `VerifyFixKeepsAnOrderByClauseInAnArgument…` | an ordering over several lines keeps the breaks, and none is written | a join, a new line break, a wrong shift | as above | as strong |
| RH5403 `VerifyFixWrapsAnOrderByClauseInAHeaderThatCannotKeepItsLines`, RH3202 `VerifyFixWrapsAnOrderByClause…` | the formatter's layout where the part is laid out or the whole node is formatted | a kept one-line block, a wrong column | as above | as strong |
| `OrderByClauseLayoutTests.OrderingOverSeveralLinesWrapsTheClause`, two new rows | the wrapped layout in a document | any other text, a second pass that changes it | `AssertRuleResult` | as strong |

Visible output: every new expected value is decided by answer 10, or by FMT-BREAK-073, FMT-INDENT-034, FMT-INDENT-041, and SHARED-BODY-003. No rule page changes.

## Failure classes dismissed

- FC-001 to FC-003, FC-015, FC-016 — no predicate changes; *Guard scope*, #4.
- FC-004 to FC-006, FC-018 to FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-043, FC-045, FC-046 — the repair changes no compiled production code; the evidence of `13-auditor.md` stands. Production code that came with the merge was audited in its own runs and shares no file with this one.
- FC-007 to FC-012 — the fixture runs converge under LF and CRLF.
- FC-013, FC-014 — no analyzer judges orderings.
- FC-031 — the changed remark describes the code.
- FC-032 — the cleaner's build and focused tests ran behind the merge and the last test commit.
- FC-033 to FC-035 — the new expected values follow from the specs, and the reported shape itself is the first row.
- FC-037 — the implementer's text-only claim rests on `scripts/verify-text-only.sh`.

## Architecture findings

`LineBreakListRewriter.SpansLinesAfterThisPass` and `AttributeTargetFormattingRewriter` with `KeptParts` share one decision: whether the line break behind a local function's attribute list exists in the element. The list rewriter replays the attribute rewriter to predict it, and in a part `KeptParts` takes that line break back, which the prediction does not know. Finding 4 is the input that shows them disagreeing. The structure is older than the run; the run's requirement newly depends on it, and #4 repeats the class of #1. Refusing the class, as #4 suggests, removes the disagreement between spec and code without changing the structure.

## Hints

- FMT-BREAK-014 still says without a limit that a line break the phase writes counts "also in an element written on one line"; only FMT-PIPE-035 states the exception for a part. FMT-BREAK-073 carries the pointer, FMT-BREAK-014 does not.

## Follow-up candidates

_None._
