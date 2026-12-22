Role: auditor
Commit: b7f261e6ae38e810a81cdb87ad7acc064ae388b3
Verdict: findings

## Scope

Repair delta (round 3) against `0ab0ddbc`. Head `b7f261e6`; base `origin/main` `c4d9a26b`, which `git ls-remote` confirms and which is merged. `c4661a5`, committed during the audit, adds only `23-spec-checker.md`. The repair is `e2120fb` (specs, change doc) and `097389a` (tests); no file under `src/` changes. `scripts/lane-check.sh behavior-change` confirms the lane. The prompt carried no intended fix or hoped-for verdict.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 to 3 | closed | As in `19-auditor.md`; the repair changes none of their places |
| 4 | closed | FMT-PIPE-035 (*Joins inside a part*) states the refusal by its cause, and FMT-BREAK-014, FMT-BREAK-073, RH5403-003, and the change doc point to it. Every member the finding named behaves as stated (run below), and a test pins it. A member in a document, which it did not name, is #6 |
| 5 | closed | Two tests pin the index list in the RH5403 header, both sides, LF and CRLF |

Finding 1 of `18-spec-checker.md` is closed too: a comparison of every requirement with `main` gives exactly the IDs of the *Affected requirements* row. The hint of `19-auditor.md` on FMT-BREAK-014 is resolved.

Run besides the static trace, with fixtures outside the repository:

- `scripts/apply-fix.sh RH5403`: 18 kinds of element, each behind a comma, in front of it, and in the middle of three, in an `orderby` clause and in an index list (108 files, all compile), LF and CRLF, C# latest and C# 10. Every file is corrected by one application. The nine kinds that hold a local function with an attribute list keep their line break (`[A]`, two lists, `[A, B]`, `[return: A]`, `[param: A]`; in a lambda, an anonymous method, a nested local function, a nested query, and an interpolation). The nine others join, among them a list on a lambda, on its return value, on its parameter, and on a parameter or type parameter of a local function. This is the boundary FMT-PIPE-035 states.
- `scripts/format.sh` over the same 108 files: nothing changes on a second pass.
- `scripts/format.sh --lang-version 10`, head and a build of `origin/main`: #6.
- `scripts/test.sh --project architecture`: 331 passed, 0 failed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 6 | high | `LineBreakListRewriter.SpansLinesAfterThisPass`, read by `VisitOrderByClause`; FMT-BREAK-073, FMT-BREAK-044 | FC-027, FC-044 | #4 | PR-introduced | Before C# 11, formatting a document splits an `orderby` clause whose orderings all stand on one line, when an ordering holds a local function with an attribute list inside an interpolation of a non-verbatim string. `main` leaves that clause on one line. See *Finding 6* | The lead decides (repeat). See *Finding 6*, *Ways to refuse* |

The finding is high because a stated requirement does not hold and the run introduces it. The input is very rare. No code is lost, the result compiles, and the second pass changes nothing.

### Finding 6

Input, `scripts/format.sh --lang-version 10` (it compiles as C# 10):

```csharp
var a = from y in xs orderby $"{xs.Count(z => { [A] bool F() => true; return F(); })}".Length, -y select y;
```

Output at the head; `main` keeps the clause on one line:

```csharp
var a = from y in xs orderby $"{xs.Count(z => { [A] bool F() {return true; } return F(); })}".Length,
                             -y select y;
```

FMT-BREAK-073 wraps a clause only when an ordering spans several lines "as this phase leaves the ordering" or a comment or directive keeps a line break; "in every other clause" the orderings stand on one line. Here the phase leaves the ordering on one line, because FMT-BREAK-044 withholds every line break in such an interpolation. For the same reason, `orderby $"...",⏎-y` is not joined.

Cause: the one of #4 with another component that takes the line break back. `SpansLinesAfterThisPass` lays out the attribute lists of the element and so writes the line break behind `]`; `SingleLineInterpolationUtilities.RunKeepingSingleLineInterpolations` puts the interpolation back as written behind each rewriter. The prediction does not know this.

The class is every attribute line break the prediction writes and another component takes back:

| Axis | Fails | Holds |
|---|---|---|
| What takes the line break back | the interpolation before C# 11, in a document | a kept part: decided by FMT-PIPE-035, also for an interpolation inside a part in C# 10 |
| String | `$"..."` | `$@"..."`, where the line break is really written; C# 11 and later |
| Element | attributed local function in a lambda block, in an anonymous method block | the same block without the attribute; an attribute on the lambda |
| Clause as written | on one line (split); behind a comma (not joined) or in front of one (the comma is joined, the break moves behind it) | – |
| Construct | `orderby` clause | an argument list (split) and an index list (not joined) fail alike, but give the same output on `main`: pre-existing, not part of the finding |

**Ways to refuse.** Stating the exception in FMT-BREAK-073, as decision 14 did, needs no code, but it does not leave the construct as written: it splits a one-line clause that `main` keeps, which no answer decides, so it would be an undecided output. The refusal that keeps `main`'s output for a one-line clause is a cheap check on the cause: `SpansLinesAfterThisPass` does not lay out attribute lists for which `StringInterpolationUtilities.IsInsideSingleLineInterpolation` holds. It models nothing further, but the same method also decides argument lists and index lists, whose C# 10 output then changes to what FMT-BREAK-044 and FMT-BREAK-013 or FMT-BREAK-014 state; asking it only for the clause leaves them alone. Owner: implementer, then test implementer (one test under C# 10).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An element in a kept part spans lines | the element with its attribute lists placed | the exception in FMT-PIPE-035 | agree for all 18 kinds of element | ok |
| An ordering in a document spans lines | the same | `RunKeepingSingleLineInterpolations` before C# 11 | differ for an attributed local function in an interpolation | #6 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which line breaks count for an element in a kept part | FMT-PIPE-035 states it; FMT-BREAK-014, FMT-BREAK-073, RH5403-003, and the change doc point to it | one owner |
| Where an attribute list of a local function stands | FMT-BREAK-027; the exception names it, and *Uses* of `pipeline.md` lists it | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyFixKeepsAnOrderByClauseInTheHeaderWithAnAttributedLocalFunctionInAnOrdering` | the clause keeps its line break and the ordering its line | a join, a line break behind `]`, a changed column | `VerifyCodeFixWithEndOfLine`, LF and CRLF | as strong |
| `VerifyFixJoinsAnIndexListInTheHeaderWithAOneLineElementThatFormattingWouldBreak` | the list joins and the lambda keeps its line | a kept line break, a split lambda | as above | as strong |
| `VerifyFixKeepsAnIndexListInTheHeaderWithAnElementWrittenOverSeveralLines` | the list keeps every line | a join, a shift | as above | as strong |

Visible output: the first expected value is the output of `main` and follows from decision 14 (withheld for a rare class); the two index lists give the output of `main`, which FMT-PIPE-035 states and answer 10 names. No rule page changes.

## Failure classes dismissed

- FC-001 to FC-003, FC-015, FC-016 — no predicate changes; *Guard scope*, #6.
- FC-004 to FC-006, FC-018 to FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-043, FC-045, FC-046 — no compiled production code changes; the evidence of `13-auditor.md` and `19-auditor.md` stands.
- FC-007 to FC-012 — the fixture runs converge under LF and CRLF.
- FC-013, FC-014 — no analyzer judges orderings.
- FC-017 — *Assertion adequacy*.
- FC-031 — no comment of production code changes; the summaries of the new tests describe them.
- FC-032 — the cleaner's build and focused tests ran behind the last test commit.
- FC-033 to FC-035 — the reported shape of #4 is the test input, and the expected values follow from the specs.
- FC-037 — nothing is claimed text-only.

## Architecture findings

`SpansLinesAfterThisPass` replays `AttributeTargetFormattingRewriter` to predict the line break behind a local function's attribute list, and two components take that line break back without the prediction knowing it: `KeptParts` (#4, refused in the spec) and `RunKeepingSingleLineInterpolations` (#6). The structure is older than the run; the `orderby` requirement newly depends on it. #6 repeats #4, so it is decided here and not in another repair round. These two are the only steps that put code back between the rewriters of the phase, so the class has no further member of this kind.

## Hints

- FMT-PIPE-035 names an index list with an attributed local function next to the `orderby` clause, and no test pins it. The output is right (run above), and the clause and the list ask the same method; the three new tests pin that method from both constructs. A test for #6 could take this input along.

## Follow-up candidates

- An argument list and an index list with such an ordering's element before C# 11, `Math.Max($"{...[A] bool F()...}".Length, 2)`: split, or not joined, on `main` too. Structural cause: the one under *Architecture findings*. No damage; no corpus hit. Not needed when the repair of #6 covers every list.
- Before C# 11, a block the formatter writes inside a non-verbatim interpolation gets no space behind its opening brace: `$"{xs.Count(z => { bool F() => true; return F(); })}"` becomes `... bool F() {return true; } ...`, on `main` too. No damage; no corpus hit.
