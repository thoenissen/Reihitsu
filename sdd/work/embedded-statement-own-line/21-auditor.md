Role: auditor
Commit: ece80523bf29049ffca02cc4ccd1e6e465d96218
Verdict: pass, text cleanup

## Scope

Repair delta against `ec696968`: what the run changed since then, without what the merges `67a06a28` and `ece80523` brought in, plus how `main`'s new rules and changed spacing rules work with the run's change. Head `ece80523bf29049ffca02cc4ccd1e6e465d96218`, base `origin/main` `542eeb39cc6fa8ae30e22fa2024ba90159199f45` (`git ls-remote` gives the same; it is the merge base). `git show --remerge-diff`: `ece80523` resolved nothing by hand, `67a06a28` one row of `sdd/formatter-architecture.md`. Apart from that row, the run's patch is the same before and after the merges, plus batch 6. `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix, cause, or hoped-for verdict.

The repair stayed in the surface of finding 1; its new spec text (RH5120-009) is answered by batches 5 and 6, so the audit stays on the delta.

Run on the merged tree, which no role had tested yet: `scripts/build.sh`, 0 warnings; architecture 375 passed; analyzer RH5120, RH5121, RH540x, RH5204, RH5309, RH5417, RH602x, and the rule orders 3041 passed; formatter layout-only mode, in-document formatting, and indentation 1178 passed.

Fixtures under `/tmp/aud2`, each under LF and CRLF, both with the same result:

- `apply-fix.sh RH5120` on about 100 statements in 11 files: joins and moved operators, K&R braces, nested owners, chains, initializers, comments and directives, `#if` with disabled text, raw and verbatim strings and their holes, headers over several lines, labels, switch sections, `try` on one line. No diagnostic that got a fix stayed, and no result gained a compile error.
- `format.sh` twice over the inputs and the results: the second pass changes nothing, and an input and its fixed form give the same text. RH5120, RH5121, RH5403, RH5309, RH6009, RH6026, and RH6027 report nothing on the output, apart from RH5120 in the three files the formatter refuses as unsupported.
- RH5403, RH5120, RH5121, and RH5204 together with RH5309, RH6001, RH6006, RH6009, RH6026, and RH6027 in three orders, on glued and spread braces, `switch`, `when`, ranges, and wrapped `or` patterns: the same text in every order, with nothing left to report.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member the table of `12-auditor.md` lists as failing is laid out now, and every member it lists as holding keeps its result. The member it stated wrongly, `for(;;)` with braces one level deeper, follows batch 5 (decision 10) |
| 2 | closed | Both summaries name the uses by RH5120 and RH5121 |
| 3 | closed | The row names both types, also after the merge |
| 4 | closed | `ReportedSingleLineCodeUtilities` in `Core/`, moved unchanged; no provider calls another one |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | low | `sdd/specs/analyzer/RH5120.md`, RH5120-004, second paragraph: "The owner's column is the column of its first token, wherever on its line the owner stands (FMT-PIPE-017)" | FC-031 | – | PR-introduced | The sentence does not hold where a comment starts the owner's line. Only code in an interpolation of a string over several lines reaches it, because SHARED-FIX-017 withholds the fix on ordinary lines. There the statement stands one level deeper than the comment, and the `while` of a `do` under the comment. The code is right: FMT-PIPE-017 measures the offset from the column the phase gives the first token behind that comment, whole-document formatting writes the same columns, the RH5403 fix does the same for its braces, and RH5204 reports nothing. Example and members below | State the exception: behind a comment that starts the owner's line, the column is the comment's. No code change |
| 6 | low | `src/Reihitsu.Formatter/ReihitsuFormatter.KeptParts.cs`, summary of `FormatAroundPartsAsync` | FC-031 | – | PR-introduced | The changed sentence lost its noun: "A part that cannot keep its code, such as one of whose later lines would start left of the target's line, is laid out ..." | "such as one with a later line that would start left of the target's line" |

Both are confined to a spec sentence and a documentation comment, so neither reaches compiled behavior, a diagnostic, or rule metadata.

### Finding 5 — input and output

Inside a lambda in a hole of an `$"""` string, LF and CRLF:

```csharp
// input
/* x */ do c--; while (a);
/* x */ while (a) c--;
c++; /* x */ while (a) c--;
```

```csharp
// output
/* x */ do
    c--;
while (a);
/* x */ while (a)
    c--;
c++; /* x */ while (a)
                 c--;
```

| Member | Result |
|---|---|
| A comment that starts the owner's line, in front of `do`, `while`, `lock`, or a nested `do`; body on one line, kept, or laid out | differs from the sentence; the columns are the comment's. The other owners take the same path (read, not run) |
| A comment behind other code on the line (`c++; /* x */ while`, `{ /* x */ while`) | holds |
| The last line of a comment over several lines in front of the owner | no fix is offered |
| A label with a comment in front of it | no fix is offered (RH5120-006) |

The output is decided, so it is no output question: FMT-PIPE-017, which is unchanged, demands it, and the maintainer's recorded clarification (`00-lead.md`) is that a fix through the formatter writes what the general mechanism gives.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The statement is not written from itself (`KeptPartLayout.IsWrittenFromOwner`) | The leftmost later line that moves by the part's shift, as written, against the columns of the statement, the owner, and the owner's line | RH5120-009 | Agree on both sides of each boundary: one column left of the statement and its column; four and eight right of the owner and of its line, and one column beside; a whole number of levels right of the statement | holds |
| Which lines count (`CountLaterLine`) | Every line `PlaceLine` and the raw-string walk move by the part's shift; not the lines above the part | FMT-PIPE-035, the lines that move | Agree: a line that keeps its column, a joined line, and a line that hangs from a joined token do not count; a comment line, a raw string line, and a hole line in a raw string count | holds |
| Only the embedded statement is asked | The first token of the part against the target's embedded statement, and only when the run adds no braces | `ReihitsuFormatter.IsEmbeddedStatementAPart` | Agree: the header and the `while` of a `do` are never asked; no other fix passes the statement as a part, none of `main`'s new ones either | holds |
| The same answer when an outer or an inner statement is fixed first | Inner owner on the outer's line: the line-start column is the outer's column | The outer statement's own condition | Agree, also for `do do N(c+1,` with a line two levels right of the outer `do`, which both orders lay out (derived; the outer order was run) | holds |
| `IsInsideCodeReportedForOneLine` | Unchanged, moved | – | Byte-identical body | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether the embedded statement is written from itself | `KeptPartLayout.IsWrittenFromOwner`; the fix holds no condition | One owner |
| Code that waits for another rule's fix | `ReportedSingleLineCodeUtilities` | One owner |
| The statement of the condition | RH5120-009; RH5120-004, RH5120-005, FMT-PIPE-035, and FMT-PIPE-045 point to it; the change doc describes it in its own words and agrees | One owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5120…LaterLinesTests`, `RH5120…LaterLineColumnTests` | RH5120-009, each boundary on both sides | Any other text, or a second iteration; `c+1` and `c  --` tell a kept body from a laid-out one in the same columns | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixWithEndOfLine`, LF and CRLF | adequate; the tests for the laid-out side were seen failing before the change, that of batch 6 with the other expected text |
| `LaterLineLeftOfTheBodyLaysItOutWhereverTheMoveWouldPutIt` (changed) | A line left of the statement lays it out | As above | As above | adequate; its new value follows decision 10 |
| `ResultForADoDoesNotDependOnWhetherTheOuterOrTheInnerBodyIsFixedFirst` | One result in both orders | A different text in one order | `ApplyCodeFixesAtInOrderAsync`, compared with the exact text | adequate |
| `IfWithABlockBehindADoGetsOneLayoutInEveryOrder` | One layout in every order of four rules | An order that ends elsewhere | `VerifyEveryOrderAsync` | adequate for its invariant. It passed before the change too, because RH5204 repairs the difference; `LinesWrittenFromTheDoAreLaidOut` pins the state in between |
| The two layout-only tests | FMT-PIPE-045, both sides | Other text, or a second pass that changes it | `AssertFormats` | adequate |

Visible output (check 10): every added or changed expected value follows batch 5, batch 6, decision 10 (answered pattern), or the unchanged FMT-PIPE-035. No rule page changed in the repair.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015 — see *Guard scope* and *Policy ownership*.
- FC-004, FC-005, FC-019 to FC-022 — the change only decides whether a part keeps its code; the layout that follows is the one of the first audit. Comments, `#pragma`, `#if` with disabled text, and raw, verbatim, and interpolated strings in the body were run; nothing was lost, and no string changed its value.
- FC-006 — whitespace only; no result gained a compile error.
- FC-007, FC-008, FC-009 — one application per diagnostic, in document order; every offered fix changed the document.
- FC-010, FC-012 — the formatter's output is stable; see *Scope*.
- FC-011 — each further run of `FormatAroundPartsAsync` has one part less, and the statement is asked only while it is a part.
- FC-013, FC-014 — the formatter's output is not reported. RH5204 reports results only behind an owner that does not start its line, as RH5120-004 states.
- FC-016, FC-027 — the members of finding 1, and the kinds of body and owner, were run.
- FC-017, FC-033 to FC-035 — see *Assertion adequacy*; the expected values come from the spec.
- FC-018, FC-023 to FC-026, FC-029, FC-036, FC-045 — no rename, identifier, member kind, repeated token, key/value layout, or type decides anything.
- FC-028, FC-030, FC-043 — entry point, target, and parts are unchanged.
- FC-032 — the merge changed compiled code after the roles' runs; the tests were run again on the head (see *Scope*).
- FC-037 — no proof of a comment-only change is claimed.
- FC-038 to FC-042 — no shape is declared.
- FC-044 — the condition reads columns as written, not the ones a later phase writes.
- FC-046 — one comparison per line that is placed anyway; no new walk.
- Matrices: *Trivia in a gap*, *Parents of the handled node*, and *What stands in front of an anchor token* were walked for the later lines and the owner's line; the others do not apply, as in `12-auditor.md`.

Checks 8, 9, 11: no `TODO`, commented-out code, or tracker number; nothing outside the scope; the one condition on columns is the output the maintainer chose in batch 5, and batch 6 chose the variant without a special case.

`main`'s rules: RH5309 reports a wrapped `or` behind an `else` the RH5121 fix moved, and its own fix corrects it (decision 12). RH6009, RH6026, and RH6027 report nothing the run's fixes write, and no order changes the result. RH2011 is about tests that use the system's temporary directory; no test of the run does.

## Architecture findings
_None._

## Hints

- The hint of `12-auditor.md` for the register entry on the RH5403 fix inside a block RH5417 reports still stands; `00-lead.md` already records it.

## Follow-up candidates
_None._
