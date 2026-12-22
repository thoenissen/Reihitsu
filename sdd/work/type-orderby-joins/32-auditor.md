Role: auditor
Commit: 44d49cbc91c64673c6857aa7471825bcf0f79c0a
Verdict: pass

## Scope

Repair delta of the final round against `b7f261e6`. Head `44d49cbc`; base `origin/main` `c4d9a26b`, which `git ls-remote` confirms and which is merged. `0c035e9`, committed during the audit, adds only `31-spec-checker.md`. The repair is two production files (one `VisitInterpolation` override each), three test files, `pipeline.md`, and the change doc. `scripts/lane-check.sh behavior-change` confirms the lane. The scope did not grow beyond decision 16. The prompt carried no intended fix or hoped-for verdict.

The repair concerns thoenissen/Reihitsu#2105 and the lists that share its judgment. thoenissen/Reihitsu#2106: nothing of it changed; the evidence of the earlier audits stands.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 to 5 | closed | As in `24-auditor.md`; the repair changes none of their places. The refusal of #4 still holds outside the withheld interpolation (runs below) |
| 6 | closed | Every member it listed as failing holds now: the clause as written on one line, behind the comma, and in front of it; lambda and anonymous method; the argument list and the index list. No member it listed as holding changed |

The hint of `24-auditor.md` (no test for the index list with an attributed local function) is resolved by `VerifyFixKeepsAnIndexListInTheHeaderWithAnAttributedLocalFunctionInAnElement`.

Trace: `RunKeepingSingleLineInterpolations` puts each outermost withheld interpolation back behind every rewriter, so the overrides cannot change the code inside one; they change only what is decided around it. The visit is top-down, so the interpolation still has its interpolated string as parent when the predicate asks. The block, initializer, and chain rewriters write no uncounted line break into the judgment: the first two are put back before the list rewriter runs, and the chain layout wraps no chain written on one line.

Runs, with Release builds of the head and of `origin/main` in worktrees and fixtures outside the repository:

- `reihitsu-format --lang-version 10`, 5571 inputs that all compile as C# 10: 20 expressions in the interpolation (13 with an attributed local function, alone or in a list, an index list, an inner `orderby` clause, a conditional, a chain, an initializer, a switch expression), nine string forms (`$"`, `$"` around `$@"`, `$@"` around `$"`, with a format clause, two interpolations, in parentheses, in a call, in a lambda, as a chain receiver), and 31 places around them (the clause in six written layouts, argument lists, index lists, nested lists, lambdas, `join` and `group`, constructor initializer, `new`, conditional, initializers, tuple, switch, chain). Oracle: the layout outside the interpolation equals the layout with `{1}` in its place, and the interpolation keeps its line. The head differs in 36 inputs, all in one place that `main` lays out the same (first follow-up candidate); `main` differs in 1675, those 36 included. A second pass changes nothing.
- The same inputs with `--lang-version 11`: head and `main` differ only where an `orderby` clause stands in the input.
- `scripts/apply-fix.sh`, C# 10 and C# 11, LF and CRLF: RH5403 on 600 headers, all fixed. Each clause and index list is joined in C# 10 for the string forms that start or stand inside `$"`, and kept as written with an attributed local function in a plain `$@"` or in C# 11, as FMT-PIPE-035 states. RH3202 on 300 members, all fixed. RH5307 on 100 index lists: every one is fixed in C# 10 except the plain `$@"` with an attributed local function; see the second follow-up candidate.

## Findings

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `LineBreakListRewriter.VisitInterpolation` and `AttributeTargetFormattingRewriter.VisitInterpolation` do not lay out the interpolation | an interpolation that is, or stands inside, one of a `$"` string before C# 11 | `SingleLineInterpolationUtilities.Annotate`, which marks the outermost of the same interpolations | same predicate, `IsInsideSingleLineInterpolation`; the nested ones are inside a marked one | ok |
| An element spans lines (`SpansLinesAfterThisPass`) | the element, withheld interpolations as written | what the phase leaves | agree for all inputs above, also with an attributed local function outside the interpolation | ok |
| FMT-PIPE-035, the exception's last sentence | the same condition | the two overrides | agree in C# 10 and C# 11 | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which interpolation cannot hold a line break | `StringInterpolationUtilities.IsInsideSingleLineInterpolation`; both overrides and `SingleLineInterpolationUtilities` call it | one owner |
| The withheld line break does not count | FMT-BREAK-044 withholds it; FMT-PIPE-035 names FMT-BREAK-044; the change doc records the decision | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `InterpolatedAttributeListLayoutTests`, the three tests of a one-line or joined construct in C# 10 | clause, argument list, and index list are laid out as one-line elements | a kept or written line break outside, any line break inside | `AssertRuleResult`: exact text, LF, CRLF, second pass | as strong |
| `LocalFunctionOutsideTheInterpolationWrapsTheListInCSharp10` | a local function outside still counts, the one inside keeps its line | a join, or a line break in the interpolation | as above | as strong |
| `ElementWhoseInterpolationHoldsLineBreaksWrapsTheList` | the other side: C# 11, and `$@"` in C# 10 | a join | as above | as strong |
| `RemovedAttributeLineBreakOutsideTheInterpolationDoesNotCountInCSharp10` | FMT-BREAK-062 still holds next to the interpolation | a wrap | as above | as strong |
| The four tests of `30` and the index-list test of `25` | the fix joins in C# 10, keeps in C# 11, and keeps the index list outside an interpolation | the other layout | exact text, LF, CRLF; the four of `30` set the language version | as strong |

`27` and `30` show each override pinned: with either changed, tests fail.

Visible output: the changed argument-list and index-list values follow from the unchanged FMT-BREAK-044, FMT-BREAK-012 to FMT-BREAK-014, and FMT-BREAK-063; the `orderby` values from answers 2 and 5; the values in a kept part from answer 10. No rule page changes.

## Failure classes dismissed

- FC-001 to FC-003, FC-015, FC-016 — *Guard scope*, *Policy ownership*; both sides of the version and the string condition are tested.
- FC-004, FC-005, FC-019 to FC-021 — the overrides edit no gap; the gaps they let the lists join keep their unchanged guards. A comment that ends a line cannot stand in such an interpolation.
- FC-006, FC-022, FC-023 — only line breaks outside the string change; every fix result compiles; a raw string needs C# 11.
- FC-007 to FC-009 — every fix run converges, apart from RH5307 as on `main`.
- FC-010 to FC-012 — no change on a second pass; no loop is added.
- FC-013, FC-014 — RH5307 no longer reports formatter output for these lists before C# 11.
- FC-017, FC-033 to FC-035 — *Assertion adequacy*; the input of #6 is tested as reported, and the values follow from the specs.
- FC-018, FC-024 to FC-026, FC-029, FC-036, FC-045 — no naming, member kind, token resolution, key/value pair, or type is touched.
- FC-027, FC-028, FC-030 — nested forms and enclosing places are in the runs; document and kept-part formatting agree with their requirements.
- FC-031 — the changed summary and both remarks describe the new code.
- FC-032 — builds and focused tests ran behind the production commit; the validator runs next.
- FC-037 — nothing is claimed text-only.
- FC-038 to FC-043 — no unsupported shape or precheck is touched.
- FC-044 — the check asks the owner of the withholding instead of modelling its result.
- FC-046 — the overrides skip work; from C# 11 on the predicate returns at once, and before it walks the ancestors once per interpolation, as `Annotate` does.

## Architecture findings

_None new._ The structure of decision 15 stays, as decided. The first follow-up candidate shows the interpolation part of it in one more rewriter, unrelated to the run.

## Hints

_None._

## Follow-up candidates

Both are on `main` in the same form, neither damages code, and neither has a corpus hit (`src/`, `thoenissen/Scruffy` ff4b126).

- Before C# 11, a complex element initializer is split into one element per line when an element holds an object initializer, a collection initializer, or a switch expression inside a `$"..."` interpolation, although the interpolation stays on one line: `new Dictionary<int, int> { { 1, $"{N(new D { X = 1, Y = 2 }.X, 1)}".Length }, { 2, 3 } }`. FMT-BREAK-044 withholds the line break, so by FMT-BREAK-022 `{ 1, ... }` would stay on one line. Structural cause: `LineBreakInitializerRewriter` judges the element with the line breaks it wrote before `RunKeepingSingleLineInterpolations` takes them back.
- RH5307 reports a wrapped index list whose one-line element holds an attributed local function, `this[xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }),⏎1]`, and offers a fix that changes nothing (`no-progress`), in every language version. RH5307-004 says the fix joins the list. Structural cause: the one of decision 15; the analyzer reads the element as written, `SpansLinesAfterThisPass` with the attribute line break.
