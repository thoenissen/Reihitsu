Role: spec author
Commit: c55eb359
Verdict: spec written

Written on the maintainer's batch-2 answers as `00-lead.md` records them (Q1 M, Q2 B, Q3 A), on decisions 4–9, and on the skeptic's defects 1 and 2, its stale RH5404-004, and the change-doc gaps it lists under *Surfaces*. The prompt carried no intended fix or hoped-for verdict, so there was nothing to set aside.

**Status stays `Draft`.** The prompt asked for `Accepted`. Two new output questions (below) concern changes the doc now lists, so not every listed change has an answer yet (`sdd/README.md`, *Change docs*). Once both are answered, or recorded as following Q2 B, set `Status: Accepted` and replace the change doc's *Open in this run* section with the answer. Nothing else in the doc has to change if the recommendations are taken.

## Changed requirements

- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — **added** (`formatter/pipeline.md`, placed after FMT-PIPE-018; ledger updated; `Uses` gains FMT-BREAK-002, -013, -015, -017, -018, -031, FMT-INDENT-023, SHARED-CHAIN-003, SHARED-FIX-013). This carries out Q3 A. The mode belongs to `FormatNodeInDocumentAsync`, which all eleven fixes reach; RH5404 and RH5417 reach it through `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`. The requirement owns these rules:
  - a part's code;
  - the joins inside a part (Q2 B);
  - the shape decided on the parts as written (defect 1, now including FMT-BREAK-014 and FMT-BREAK-018);
  - where a part starts and the anchored columns behind a part (defect 2, decision 6);
  - the later-line shift;
  - the fallback for a part whose lines would land left of its construct's line (Q1 M);
  - blank lines between parts (decision 7).
- SHARED-FIX-013 — **rewritten**. The fix lays out the construct through FMT-PIPE-035. What stays here: the tab withholding (decision 9), line endings, and nested constructs. The withholding for "a later line that cannot move far enough to the left" is gone: such a line always lands left of column 0, so Q1 M covers it. `Uses` drops FMT-BREAK-012/013 and gains FMT-PIPE-035.
- SHARED-FIX-007 — clarified: the pointer now names SHARED-FIX-013 and FMT-PIPE-035.
- RH5101-003 — changed:
  - each argument keeps its code apart from the joins, and the list is judged on the arguments as written;
  - examples: join `F(⏎out⏎var v, 1+2)`, one-line lambda `Q(⏎x => { return x; }, 1)`, and nested `M(⏎P(⏎1, 2), 3)`;
  - the `F(out⏎var v,⏎1)` example of 02 is removed;
  - `Uses` gains FMT-BREAK-013.
- RH5102-003 — changed back to `main`'s judgement sentence (`M(x⏎+= 1, y, y)` becomes `M(x += 1, y, y)`), plus the parts. Examples:
  - join `M(x⏎+= 1+2, y, y)`;
  - Q1 M fallback `GetOrAdd(key, k =>⏎{…})`;
  - the boundary pair: `c` in column 11 is kept; in column 10 it is laid out as `main`.
  - `Uses` gains FMT-PIPE-035.
- RH5303-005 — join exception added; examples for the head plus join, and for the Q1 M fallback of an element on the brace line; `Uses` gains FMT-PIPE-035.
- RH5304-004 — join exception added; example of the indexer target `[1+2] =` with the brace columns following the kept target (defect 2); `Uses` gains FMT-PIPE-035.
- RH5305-004, RH5306-004 — join exception added; RH5305 gets a join example.
- RH5308-004 — the parts are "the condition of each conditional expression in the construct" (decision 5), and the shape is judged after the joins (defect 1). Examples: `b==c` and `a ? s⏎.Length : 1+2`.
- RH5403-003 — the parts are the statements of the statement's own blocks: its body, the `else`/`catch`/`finally` bodies, and the `else if` chain (decision 8). A statement in a header block is no part. Blank lines between parts stay. New example: a multi-line statement in the `else` block. The non-goal now names lambdas in the header.
- RH5404-003 — members keep their code apart from the joins: the multi-declarator field stays one declaration, and a nested type keeps its semicolon. New example: the field, plus the Q1 M fallback for a member on the brace line.
- RH5404-004 — text and last example updated (decision 4): the nested `I { … } /* c */;` is kept, stays reported, and its fix is withheld.
- RH5417-003 — the parts are the statements of the member's own bodies; a statement in a block of the signature is no part (decision 8). Non-goal added for the signature. New example: a multi-line statement in the other accessor.
- Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md` — rewritten:
  - *What*, *Why*, and *Decisions* (batch-2 answers, the pattern cases, and an *Open in this run* section) are updated;
  - *Alternatives* are updated;
  - there are now twelve entries. New: 4 (joins), 5 (one-line argument keeps the list on one line), 11 (Q1 M, before = after, with the other side), and 12 (tab only).
  - The skeptic's missing entries are added: the multi-declarator field (8), the RH5404-004 nested semicolon (10), multi-line statements in RH5403/RH5417 (9), the RH5303 head (4) and the RH5304 target (6), the RH5404-005 and RH5303 brace-line instances (11), and the RH5308 shape (4). The "RH5403/RH5417 meet no multi-line part" framing is gone.

No rule page changed, for the same reason as handover 02. `sdd/formatter-architecture.md` (*Code fixes, the CLI, and the formatter*) describes the code-fix route to `FormatNodeInDocumentAsync`. It should name the layout-only mode once the mode is built; that is the implementer's or the cleaner's edit.

## Examples for the tests

- FMT-PIPE-035: six direct-call examples. These are the formatter tests of the mode, and each states the target and the parts.
- SHARED-FIX-013 (unchanged examples).
- RH5101-003, RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5306-004, RH5307-004, RH5308-004, RH5403-003, RH5404-003, RH5404-004, and RH5417-003.
- Tests that assert `main`'s old output must change: the three RH5404 tests the skeptic names for RH5404-004, and the RH5102 tests that pinned 02's one-argument-per-line reading, if any exist yet (none were written).
- Seeds without a spec example: change 4's second block (RH5304, RH5403, and RH5404 joins; open question 2), and change 12 (tab).

## Examples checked

- All 140 C# blocks of FMT-PIPE-035, SHARED-FIX-013, RH5101-003, RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5306-004, RH5307-004, RH5308-004, RH5403-003, RH5404-003, RH5404-004, and RH5417-003 were extracted with the markup stripped (`/tmp/s04/v`). `scripts/compile-fixture.sh /tmp/s04/v`: 140 compiled, 0 with errors.
- Each input was run through `scripts/apply-fix.sh <rule>` on this commit (same as `main` f487f27d) and compared with its output (LF arm patched; CRLF status identical everywhere).
  - Unchanged examples, including the Q1 M fallbacks (RH5102 `GetOrAdd`, RH5303 `N(1,⏎2)`, RH5404 `E`, FMT-PIPE-035 examples 4 and 6) and the nested `M(P(1, 2), 3)`, match `main`.
  - Every changed example differs from `main` only inside parts: spacing such as `1+2`, `int  _x`, and `b==c`; the head `new  List<int>( 1 )`; the target `[1+2]` and the brace columns that follow it; kept relative columns such as `2);` and `+ c`; kept one-line bodies, expression bodies, attribute lists, and the multi-declarator field; and kept blank lines.
  - RH5404-004's negative inputs give `no-fix-offered`, as before. The nested `class {|RH5404:I|} { int _x; } /* c */;` in the new result block gives `no-fix-offered`.
- `scripts/apply-fix.sh --diagnostics-only <rule>` was run on every block. Only the marked inputs and the FMT-PIPE-035 inputs are reported. The two exceptions are intended: RH5404-003's nested `class B { int  _x; }` in the result, and RH5404-004's nested `I`. Every derived output gives `no-diagnostic` for its rule.
- The "before" blocks of the change doc are measured, LF and CRLF alike, from fixtures in `/tmp/s04/{r5101,…}`, `/tmp/s04/q2`, `/tmp/s04/m2`, and `/tmp/s04/tab`. The tab case and `M(1, a⏎+ b)` both give `M(1,⏎  a⏎  + b)` on `main`.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-PIPE-035 and SHARED-FIX-013, which no test covers yet. This is expected until the test implementer tags tests. Every structure and consistency test passes.

## Output questions

**1 · RH5101 · The first argument should be on the same line as the opening parenthesis — a nested argument list that is reported too, inside an argument (the same for RH5102)**

The answers say two different things here: B (join as `main`) and the earlier pattern "a nested construct keeps its code and stays reported" (decision 1). The lead may record it as following B's words, "a line break inside a part that formatting would join is joined", because the line break lies inside a part.

Input:
```csharp
        M(
            P(
                1, 2), 3);
```

Before (`main`, measured):
```csharp
        M(P(1, 2), 3);
```

After, A (recommended; the spec is written on it):
```csharp
        M(P(1, 2), 3);
```

After, B: the inner list keeps its line break and stays reported. A Fix All then gives `M(P(1, 2),⏎  3);`, which is stuck in the wrapped form.
```csharp
        M(P(
              1, 2),
          3);
```

Why A: one application corrects both lists, and a Fix All reaches `main`'s result instead of a wrapped list that no rule reports any more.

**2 · RH5404 · Element must not be on a single line — a line break formatting would join inside a member (the same inside an element of RH5304 and a statement of RH5403 and RH5417)**

Answer Q2 B named RH5101, RH5102, RH5303, RH5305, and RH5308 as a complete list. These four rules reach the case too: their parts can span lines.

Input (each from its own fixture, measured):
```csharp
class C { int _x
        = 1+2; }
                    L =
                    {
                        s
                            .Length,
                        1+2
                    }
        if (a > 0) { a++; } else {
            a = s
                .Length+1;
        }
```

Before (`main`):
```csharp
class C
{
    int _x = 1 + 2;
}
                    L = {
                            s.Length,
                            1 + 2
                        }
        if (a > 0)
        {
            a++;
        }
        else
        {
            a = s.Length + 1;
        }
```

After, A (recommended; the spec is written on it): joined as in the five rules, and the rest kept.
```csharp
class C
{
    int _x = 1+2;
}
                    L = {
                            s.Length,
                            1+2
                        }
        if (a > 0)
        {
            a++;
        }
        else
        {
            a = s.Length+1;
        }
```

After, B: the line break kept, and the part moved as one piece.
```csharp
class C
{
    int _x
  = 1+2;
}
                    L = {
                            s
                                .Length,
                            1+2
                        }
        if (a > 0)
        {
            a++;
        }
        else
        {
            a = s
                .Length+1;
        }
```

Why A: one rule for every part of every layout fix, as the formatter's layout-only mode applies it, with no exception by rule. B also leaves `int _x⏎  = 1+2;` left of its member.

## Internal choices

- **Where the rules live.** The mechanics of keeping a part (code, joins, shape, placement, shift, Q1 M fallback, blank lines) move from SHARED-FIX-013 into FMT-PIPE-035, the requirement of the entry point that owns them. SHARED-FIX-013 keeps only what the fix decides. Alternative: state them in both, which restates one rule twice.
- **Join versus move.** A join is a line break the line-break phase removes. A line break it moves into another gap of the part stays where it is written. This covers an operator moved to the next line's start (FMT-BREAK-017), which keeps change 2's `b +⏎a` as answered under 1A, and a comma moved behind its element. FMT-BREAK-031 counts the gap an operator leaves as a join, and FMT-PIPE-035 says so explicitly. Alternative: treat the move as a join, which would turn `b +⏎a` into `b⏎+ a`, against the change-2 output shown with answer 1A.
- **Line breaks the phase would write into a part are not written.** For example, a one-line lambda block is not expanded, so the shape follows (change 5, recorded as an answered-pattern case). Alternative: count them, as FMT-BREAK-018 does in whole-document formatting, which formats the part.
- **Q1 M's measure.** "The indentation of the line the construct starts on" is the column of the first token or comment on the line of the target's first token. Only lines that move count; a line that keeps its column and a blank line do not. A line landing exactly in that column is kept, as the boundary example shows.
- **The line-too-short withholding is dropped.** A line too short for its shift always lands left of column 0, so Q1 M lays it out as `main` instead of withholding the fix. Change 12 keeps only the tab.
- **FMT-PIPE-017 holds in the mode.** The part's shifted columns are the indentation phase's, and no step after it moves a line. The spec states that this holds, not how it is built.
- **Tabs.** A tab between two tokens of a part is part code and is kept. The fix withholds only for a tab in front of a line of a part that spans lines. FMT-PIPE-035 leaves that input undecided, because no caller passes it.
- **RH5307** gets no join exception: a reported list has no argument that spans lines (RH5307-002).

## Follow-up candidates

_None new._ The three in `00-lead.md` stand. The change doc's *What stays* now states the SHARED-FIX-010 one explicitly: a part holding an unsupported shape still withholds the fix.
