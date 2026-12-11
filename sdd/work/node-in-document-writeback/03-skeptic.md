Role: skeptic
Commit: 5cce85150c883a46bfeb118e43fc31de5778253f
Verdict: output question

Checked against the spec diff of 37ded60 (FMT-PIPE-036, FMT-PIPE-017, FMT-PIPE-023, FMT-PIPE-024, RH5403-003) and the change doc `sdd/changes/2026-12/else-if-target-under-else.md`, on the maintainer's answers 1A and 2A in `00-lead.md`, which override the issue text. My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

The core change is real, reached, and worth making. The verdict is `output question` for one reason: for an `else if` whose `else` keyword does **not** start its line (`} else if (y) { … }`), the spec as written puts the braces under the `else` keyword. RH5204 then reports both brace lines. The maintainer's reason ("as whole-document formatting places them") gives a different column. Decision 5(b) in `00-lead.md` records this case as an answered pattern; I contest that below. Two reaching paths also give visible output changes that the change doc does not list yet.

Fixtures are outside the repository under `/tmp/sk1521/` (`in`, `in2`, `in3`, `cuddle`, `doc`, `r5204`, `r5204b`, `kr`, `qkr`, `cm`). Every fixture compiled (`scripts/compile-fixture.sh`, 10 + 3 + 4 + 3 compiled, 0 with errors). Every `apply-fix.sh` run covered LF and CRLF and ended with 0 invalid-result and 0 line-ending-drift.

## Premise

**Real and reached, and wider than the issue says.** The one caller is the RH5403 code fix. It formats `block.Parent?.FirstAncestorOrSelf<StatementSyntax>()` through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` → `ReihitsuFormatter.FormatNodeInDocumentAsync`. When the reported block belongs to the `if` of an `else if`, that `if` is the target. `rg "FormatNodeInDocument(WithContext)?Async\("` over `src` shows that no other fix passes a statement: the rest pass members, lambdas, expressions, lists, chains, and declarations. The callers listed in `01-spec-author.md` agree with this.

The target is reached in three ways, and only the first is in the change doc:

1. The `else if`'s own block is the reported one (change-doc items 1–5).
2. **The reported block is the trailing `else`'s block of an `else if`.** `{ a++; }` in `else { a++; }` has an `ElseClauseSyntax` parent, so `FirstAncestorOrSelf<StatementSyntax>` gives the inner `if`. On `main`, the fix then moves the `else if`'s braces to column 13 even though they were already laid out correctly in column 8:
   `scripts/apply-fix.sh RH5403 /tmp/sk1521/in` (`h_trailing_else.cs`), LF diff:
   ```
            else if (a > 0)
   -        {
   -            a--;
   -        }
   -        else { a++; }
   +             {
   +                 a--;
   +             }
   +             else
   +             {
   +                 a++;
   +             }
   ```
3. **A chain of one-line `else if`s, each on its own line.** The first fix lays out the whole remaining chain (`GetOwnBlocks` recurses along `else if`). On `main` it moves the next `else if`, which already started its line in column 8, to column 13 (`/tmp/sk1521/in3/v_two_elseif.cs`):
   ```
   -        else if (y) { M(y, x, z); }
   -        else if (z) { M(z, x, y); }
   +        else if (y)
   +             {
   +                 M(y, x, z);
   +             }
   +             else if (z)
   +             {
   +                 M(z, x, y);
   +             }
   ```

On `main`, the fix also leaves RH5204 diagnostics on its own output for the basic case. `scripts/apply-fix.sh --diagnostics-only RH5204 /tmp/sk1521/r5204` reports `elseif_main.cs(10,14)` and `(12,14)` ("Indentation must use 4 spaces per scope level") on today's column-13 braces. FMT-PIPE-036's output for `a_elseif`, `b_chain`, `d_anchor`, and `f_comment` gets no diagnostic.

**The issue's member-body example is reached by no caller** (`sdd/policy.md`, *Supported inputs*). No fix passes a member body. RH5403 reports only blocks of control-flow statements (`VerifyBlocksOutsideControlFlowStatementsAreNotChecked`) and passes their owning statement. The maintainer's answers make the example moot anyway.

**The issue's `else if (y) // note` input is unbraced**, so RH5403 does not reach it as written. The braced form is FMT-PIPE-023's example.

**Severity.** The issue understates it. The fix rewrites code that is already well formatted (paths 2 and 3), and its result fails RH5204. Formatting the document repairs it afterwards, so nothing is lost; this is a layout defect of a code-fix result, not a safety-rail case.

## Mechanism and candidates

_N/A_ as a bug: the lane is behavior-change. For orientation, today's mechanism is this: the node-in-document entry point shifts every line placed by the depth by the target's first-token offset (`LayoutComputer.ShiftToRootFirstTokenColumn`). The depth of an `else if`'s `if` is the owning `if`'s level (`SyntaxIndentationUtilities.GetEmbeddedStatement`: `ElseClauseSyntax { Statement: IfStatementSyntax } => null`). So the shift is the distance between `else` and `if`.

The candidate set for the target comes from `RH5403…CodeFixProvider.ApplyCodeFixAsync` and `GetOwnBlocks`: the reported block's parent is the `if` (its body), its `ElseClauseSyntax` (the trailing `else`), or a recursion along `else if`.

## Breaking inputs

Failure classes that reach the change:

| Class | Why it applies |
|---|---|
| FC-003 | Both conditions of FMT-PIPE-036 have two sides |
| FC-007 | Another RH diagnostic in the edited span: RH5204 |
| FC-017 | LF and CRLF, plus a second application |
| FC-021 | A comment between `else` and `if`, on one line or several |
| FC-020 | A directive between `else` and `if` puts the `if` on its own line, so the "other side" holds |
| FC-026 | `else if` chains and nested reported blocks |
| FC-027 | Parents of the chain: a block, a lambda body aligned to an anchor, the embedded statement of a loop |
| FC-028 | `FormatNode` already gives column 8; the change brings `FormatNodeInDocumentAsync` into line with it |
| FC-008 | Fix All over a chain |

Tab width matrix, cell "a node-level target with the tab in the whitespace in front of it": tabs in front of the `else`.

Candidate inputs (all fixtures under `/tmp/sk1521` or `/tmp/sa1521b/in`). "Today" is `main`'s RH5403 result. "Spec" is FMT-PIPE-036 as written. The existing-test search covered `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineAnalyzerTests.cs` (no `else if` at all, no statement behind another statement on its line) and `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterDetachedRootTests.cs`.

| # | Input | Today | Spec | Existing test |
|---|---|---|---|---|
| 1 | `a_elseif`: `else if (y) { M(y, x); }` | 13 | 8 | none in RH5403. `ElseIfTargetKeepsTheLineCommentBehindItsCondition` and `…BlockCommentBehindItsCondition` pin 13 at the formatter level and must be updated |
| 2 | `b_chain`: `else if (…) { a--; } else { a++; }` | 13 | 8 | none |
| 3 | `h_trailing_else`: trailing `else { a++; }` reported, `else if` block already laid out | moves 8 → 13 | stays 8 | none |
| 4 | `v_two_elseif`: two one-line `else if`s on their own lines | second `else if` moves to 13 | stays 8 | none |
| 5 | `l_nested_elseif`: third link of a chain | 13 | 8 | none |
| 6 | `f_comment`: `else /* c */ if (y) { … }` | 21 | 8 | none |
| 7 | `m_mlcomment`: `else /* a` ⏎ `b */ if (y) { … }` (fails the "one line" condition; boundary) | 21 | **21 (kept)** | none |
| 8 | `e_ownline`: `else // c` ⏎ `    if (y) { … }` (other side) | 12, under `if` | 12, unchanged | none |
| 9 | `d_anchor`: wrapped condition aligned to `1` | `2))` stays under `1`; braces 13 | braces 8 | none |
| 10 | Other side: `a++; if`, `while (b) if`, `L: if` | 13 / 18 / 11 | unchanged | none found |
| 10 | Other side, `j_else_while`: `else while (y) { M(y, x); }` | 13, under `while` | unchanged | none found |
| 11 | `o_tabs`: two tabs in front of `else` | 7 spaces, under `if` counted one column per tab | 2 spaces; body 6 | `VerifyFixOfAStatementIndentedWithTabsKeepsTheTabsAndCountsEachAsOneColumn` pins only the non-`else if` case |
| 12 | `s_lambda`: chain inside a lambda body aligned at column 12 | 21 | 16, the `else` | none |
| 12 | `u_while_embedded`: chain as the unbraced body of `while` | 17 | 12 | none |
| 12 | `t_nested`: `else if (y) { if (x) { … } }` | needs 2 iterations; outer braces 13 | 8, inner `if` at 12 | none |
| 13 | Output question below: `r_cuddle` `} else if (y) { … }` and `c_sameline` `if (x) { } else if (y) { … }` | 15 / 24 | 10 / 19 | none |
| 14 | Context entry point: `ElseIfTargetWithContextKeepsTheLineCommentBehindItsCondition` | 8 | 8 | pinned; must stay |
| 14 | `FormatNode` on the `else if` (`ReihitsuFormatterDetachedRootTests` line 432) | 8 | 8 | pinned; must stay |
| 15 | Fix All: `k_fixall_chain` (outer `if` is the target, starts its line) | correct | unchanged | `GetFixAllScenario` covers the nested form, not a chain |

Notes on the rows:

- **Row 7.** `main` gives braces in column 21, under `if`, not the "offset zero" that `02-spec-author.md` (*Internal choices*) expects. In the detached root the comment is trailing trivia of `else`, so the `if`'s line is placed and the offset is kept. Whole-document formatting gives column 8. The spec as written keeps 21. The shape is rare (a comment in an unusual gap), and no rule reports it (RH5036, RH5039, and RH5037 give no-diagnostic). Pin the boundary as it is and leave it unchanged.
- **Row 8.** The input already violates RH5204 (the indented `if` line is reported), so it is rare by definition.
- **Row 10.** Whole-document formatting wraps `else while` in an `else` block (`/tmp/sk1521/doc/j_else_while.cs`), but answer 1A keeps the braces under the statement's keyword for every statement except the `if` of an `else if`.
- **Row 11.** This follows FMT-PIPE-036's "a tab included" sentence.
- **Row 15.** A Fix All cell over row 4 should equal sequential application.

Every row in CRLF too, and after a second application of the fix (no RH5403 diagnostic left; FC-017).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `ReihitsuFormatter.FormatNodeInDocumentAsync` + `FormattingContext` + indentation phase (`LayoutComputer` shift) | Must change |
| `FormatNodeInDocumentWithContextAsync` | Must stay (row 14) |
| `FormatNode`, `FormatDocumentAsync`, `FormatSyntaxTree`, CLI | Must stay |
| RH5403 code fix provider (`GetOwnBlocks`, guards) | Must stay; its results change through the formatter |
| RH5403 analyzer | Not involved |
| RH5403 Fix All (`DocumentOrderFixAllProvider`) | Must stay; results change |
| Other fixes calling `FormatNodeInDocumentAsync` | Must stay; none passes an `if` |
| `Reihitsu.Core` (`SyntaxIndentationUtilities`) | Not involved; it already gives the `else if`'s `if` the owning `if`'s level |
| RH5204 | Not involved; its diagnostics are evidence for the output question |
| Rule page `documentation/rules/RH5403.md` | Not involved |
| Tests | `ReihitsuFormatterDetachedRootTests` (two `else if` expectations at lines 99 and 115); new RH5403 and formatter tests per *Breaking inputs* |

## Refuse option

- **Leave the construct as written / keep today's output (option C).** The maintainer rejected this in answer 1A.
- **Withhold the RH5403 fix for the `if` of an `else if`.** This is a cheap check, but it would withhold a fix for code people commonly write (`else if (y) { M(); }`, and the trailing-`else` path 2). It is not covered by *Special cases do not grow the source*, and it contradicts answer 1A.
- **Declare a shape unsupported.** Not an option: the shape is ordinary code, and no special case would be deleted.
- **Cost of the requested change.** One integer fact computed by the entry point and one changed source for the shift of lines placed by the depth; a few dozen production lines and no new type, well under escalation 9. Under option B of the output question it is smaller still (see *Internal choices*).

## Output questions

**1 · RH5403 · Statement must not be on a single line — an `else if` whose `else` stands behind other code** (`shape`)

Input:
```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        } else if (y) { M(y, x); }
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        } else if (y)
               {
                   M(y, x);
               }
    }
}
```

After, A — the braces under the `else` keyword (the spec as written):
```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        } else if (y)
          {
              M(y, x);
          }
    }
}
```

After, B (recommended) — the braces where the line itself starts, the column formatting the document gives them:
```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        } else if (y)
        {
            M(y, x);
        }
    }
}
```

After, C: unchanged, as *Before*.

Why B: the braces stand where formatting the document puts them, and the result is clean for the indentation rule (RH5204). RH5204 reports both brace lines of A and of C.

Both sides of the boundary, to show with the question:

- `if (x) { } else if (y) { M(y, x); }` on one line (`/tmp/sa1521b/in/c_sameline.cs`): `main` puts the braces in column 24, A in column 19 (under `else`; RH5204 reports both brace lines), B in column 8 (RH5204-clean).
- An `else` that starts its line, `        else if (y) { M(y, x); }`: A and B both put the braces in column 8, as answered in 1A.

Evidence:

- `scripts/apply-fix.sh RH5403 /tmp/sk1521/cuddle` gives *Before*.
- `scripts/apply-fix.sh --diagnostics-only RH5204 /tmp/sk1521/r5204` gives:
  - A: `kr_new.cs(9,11)`, `(11,11)`
  - `c_sameline` under A: `(6,20)`, `(8,20)`
  - C: `kr_main.cs(9,16)`, `(11,16)`
  - B: `kr_doc.cs` no-diagnostic
- The same run on `/tmp/sk1521/r5204b` gives B for `c_sameline` (`c_line.cs`): no-diagnostic.
- A, B, and C compile (`scripts/compile-fixture.sh /tmp/sk1521/qkr`, 3 compiled).
- Whole-document formatting gives column 8 for both inputs (`/tmp/sk1521/doc/r_cuddle.cs`).
- No Reihitsu rule I tried reports the cuddled input (RH5402, RH5204, RH5026: no-diagnostic). The fully K&R form (`if (x) {`) is reported by RH5402 and is rare by definition; the cuddled `} else` with Allman braces is not.

Why this is in question despite decision 5(b): answer 1A gives two reasons that agree only when the `else` starts its line. "Under the `else`" gives A. "Exactly as whole-document formatting already places them" gives B. The maintainer was shown no `else` behind other code (maintainer.md, *answered pattern*: a case the reason leaves open between two outputs stays in question).

Requirement IDs: FMT-PIPE-036, FMT-PIPE-024 (the else column), the `c_sameline` example of FMT-PIPE-036 and change-doc item 3.

I also concur with the open question in `02-spec-author.md` (`else // c` ⏎ `if (y) { … }`): recommend A, unchanged. The input already violates RH5204, so it is rare by definition and A costs nothing.

## Internal choices

- **Under B, no new fact.** For an `else` that starts its line, the existing *Line-start column* of FMT-PIPE-024 equals the `else`'s column. Under B, the lines placed by the depth would read the line-start column instead of a new *Else column*. That needs no new FMT-PIPE-024 row and no "No fact describes the code in front of the root…" exception. The anchored line of `d_anchor` is unaffected either way, because only the source of the depth shift changes. Recommend this if the maintainer picks B; under A the spec stands.
- **The change doc's *Visible output changes* misses two reaching paths, both decided by the answered pattern.** Path 2 (`h_trailing_else`: the fix no longer moves an already laid-out `else if` and its trailing `else` from column 8 to 13) and path 3 (`v_two_elseif`: the next `else if` on its own line stays in column 8). Recommend listing both, and adding path 2 as an FMT-PIPE-036 or RH5403-003 example: it is the reaching path that today rewrites correct code.
- **FMT-PIPE-036's first "other side" bullet** names "behind another statement, as the embedded statement of a loop, or behind a label". It does not name a non-`if` statement embedded in an `else` on its line (`else while (y) { … }`, row 10). The first condition already excludes it. Recommend naming it in the bullet so the boundary is visible; this is spec text only.
- **Correct the claim in `02-spec-author.md` about `else /* a⏎ b */ if`**: it keeps column 21 (offset kept), not offset zero (row 7). No spec text depends on it.

## Issue goals

thoenissen/Reihitsu#1521 is `agent-filed`. Answers 1A and 2A already supersede most goals; I confirm each drop on the evidence:

- **"Write back what the phases decided in front of the target's first token" and "remove the trailing whitespace of the token before it".** Drop. They would change every target that does not start its line, which answer 1A keeps. No visible output of a reached case needs them.
- **"For a member body, the brace gets the column of its owner's line".** Drop. No caller passes a member body (*Premise*), so no visible output is in question.
- **"FMT-PIPE-010 states this".** Drop. FMT-PIPE-010 stays unchanged.
- **"For an `else if` target, the braces get the columns document formatting gives them and the comment stays".** Keep, narrowed to answer 1A. The comment is already kept today (FMT-PIPE-023 tests). The "columns document formatting gives them" half is exactly what output question 1 asks for the `else` behind code.
- **"Decide whether the context entry point does the same".** Answered: left undecided, because no caller passes it such a target or context. Nothing visible.
- **"Retire the `else if` input fact".** Drop. `rg -i "elseif|else if" src/Reihitsu.Formatter` finds no such fact; there is nothing to retire.

## Architecture findings

_None._ The new fact is a document column, not a prediction of a phase decision (question 10). The indentation phase still owns every column. The RH5204 disagreement is FC-007 on a code-fix result, not two components owning one decision.

## Follow-up candidates

- **Amend the existing candidate (answer 2A: whole-document braces under the `if` for `while (b) if (a) { … }` and `L: if (a) { … }`).** RH5204 reports braces placed under a keyword that does not start its line: `while_if.cs(6,19)`, `(8,19)` and `label_if.cs(6,12)`, `(8,12)` (`scripts/apply-fix.sh --diagnostics-only RH5204 /tmp/sk1521/r5204b`). The RH5403 fix's kept output for `a++; if` is reported too (`stmt_main.cs(6,14)`, `(8,14)`). If whole-document formatting writes those columns, the formatter's own output becomes RH5204-flagged, which is the SHARED-DIAG-010 / FC-013 class. The follow-up therefore has to decide RH5204 for that shape together with the formatter change. Source: 03-skeptic (Follow-up candidates).
