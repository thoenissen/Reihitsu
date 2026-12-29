Role: auditor
Commit: 1f29c7f650d9e28e9505cebfefc93cec30f8bb66
Verdict: pass

## Scope

Repair delta against `1a6cd7a1085fea81826d6c1e118f90fb8496db7c`: commits 8dbce0e and 63cc508 (52498db is the cleaner's handover), 11 files outside `sdd/work`. Evidence of `10-auditor.md` is reused for everything the repair leaves byte-identical. The repair touches no spec, no change doc, and no rule page, so its scope did not grow.

State, all as in the prompt:

- Checkout 1f29c7f6, clean. `git ls-remote origin refs/heads/main` gives 41a21e61 before and after the audit, and it is the merge base.
- The two merges since the repair carry no hand edit (empty combined diff), and the lines this branch adds and removes against `main` are the same before them (against 2c9067ff) and after (against 41a21e61).
- `scripts/lane-check.sh behavior-change`: confirmed.
- The diff is what `11-implementer.md` and `12-test-implementer.md` describe. No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `rg` finds one owner of "inside an interpolated string", `StringInterpolationUtilities.IsInsideInterpolation`; the ancestor walk is gone. |
| 2 | closed | The RH5102 fixture now holds a query of which only some clauses share a line, as its summary says; the RH5307 summary claims only the one-line query its fixture holds. |

### Executed, on the Release or script build of the head

- `scripts/format.sh` twice over a fixture with queries in tuples, in strings, in a string in a tuple, in a string in a clause, next to an alignment and a format clause, and in the blocks of a lambda and of anonymous methods in and outside a string: one clause per line outside strings, the gaps kept in them, the second pass changes nothing.
- `scripts/apply-fix.sh --diagnostics-only` for RH5102, RH5103, RH5204, RH5207, and RH5302 on that output, LF and CRLF: no diagnostic.
- `scripts/apply-fix.sh RH5207` on the unformatted fixture, LF and CRLF: fixed in one iteration. RH5207 came with the merge and is a new caller of the root's fact: the clauses of a query in an anonymous method in a string keep their gaps.

No test was run again; no finding turned on one.

## Findings

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Node inside an interpolated string (`LiesInInterpolatedString`) | The root's fact, or an `InterpolationSyntax` above the node | The former walk to an `InterpolatedStringExpressionSyntax` above the node | A string's contents are text parts and interpolations only, so the two agree for every node but these contents themselves; an alignment and a format clause lie inside the interpolation | ok |
| The fact read for every node, not only for the root (`HasFlag` instead of `IsRootIn`) | The formatting root | The former walk always ended at the root without a parent and asked `IsRootIn` there | Same condition | ok |
| The fact's capture (`CaptureRootConstruct`) | The target or the context in its document, both callers in `ReihitsuFormatter` | `LiesInInterpolatedString` with no facts | Same answer. The nodes the code fixes pass are expressions, statements, members, lists, declarators, and patterns, RH5207's anonymous method included; none passes an `InterpolationSyntax` | ok |
| Descent of `QueryClauseLineBreakRewriter.Visit` | Stops at `InterpolatedStringExpressionSyntax` | `IsInsideInterpolation` | A query stands in a string only through an interpolation, so both exclude the same queries | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Node inside an interpolated string | `StringInterpolationUtilities.IsInsideInterpolation`; `LiesInInterpolatedString` adds only the root's fact, as `WidthConstructSurroundings.OfRoot` reads its facts. `IsInsideSingleLineInterpolation` is another decision (non-verbatim, before C# 11) | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5102 `VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument` | A kept part gets no line break between clauses, whether all or some share a line | A break in front of the `select` of either query | `VerifyCodeFixWithEndOfLine`, exact text, LF and CRLF | ok |
| RH5307, same name | The same for a query on one line | A break between the two clauses | same | ok, summary matches the fixture |
| `ClausesOfAQueryInATupleStartTheirOwnLines`, row "Pragma directive below a blank line" | A gap with a directive keeps its blank line in a tuple | The blank line removed, or the `where` moved | `AssertRuleResult`, exact text | ok; decided by the gap bullet of FMT-BREAK-104 (FMT-BREAK-001), the other side of decision 8A |
| `KeywordStartingAClauseBehindPunctuationGetsOneSpace`, row "join behind a closing parenthesis" | Each kind of clause gets its space | `)join` left, or a line break written | same | ok; decided by FMT-SPACE-030 |
| Narrowed or wrapped summaries (`QueryClausePositionTests`, `QueryContinuationIntoTests`, `QueryInInterpolatedStringTests`, `QueryKeywordSpacingTests`, `ReihitsuFormatterNodeJoinedConstructTests`) | – | Compared with every row of each test | – | each states what its rows hold |

The expected values the repair adds are decided by unchanged or accepted requirements, so there is no output question.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-028 — traced under *Guard scope*; document, target, and context entry points give the former answers.
- FC-015, FC-016 — one owner left; no other private copy found by `rg` over `src`.
- FC-017, FC-031 — see *Assertion adequacy*; the summary of `LiesInInterpolatedString` and the architecture row describe the new code.
- FC-013 — run on the merged head, see *Executed*. FC-032 — the scripts rebuilt on this head.
- FC-033, FC-034, FC-035 — the new rows hold the shape their summary names, and their values follow from the named requirements.
- FC-046 — the walk visits the same ancestors as before, and none when the fact holds.
- FC-037 — the repair changes compiled code; nobody claims text only.
- All others (FC-004 to FC-012, FC-014, FC-018 to FC-027, FC-029, FC-030, FC-036, FC-038 to FC-045) — the repair only moves one predicate without changing an answer; it edits no trivia or token rule, code fix, analyzer, spacing rule, or unsupported shape. The dismissals of `10-auditor.md` stand.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
