Role: spec author
Commit: 78720c3
Verdict: #2250: spec written; #2232: spec written

I wrote the draft on the answers recorded in `00-lead.md`: Q2 A, Q3 A, Q5 C, Q6 yes, and Q7 C (Q1 and Q4 were superseded). My prompt carried no intended fix or suspected cause. One case the answers leave open is an output question below (Q8). It does not block the run, because the lead asks it in the batch before the test implementer starts.

Change doc (both issues share one cause, the line placement and layout of a statement next to its owner's or label's header): `sdd/changes/2026-12/embedded-statement-lines.md`, `Status: Draft`. It has seven visible output changes and records the answers under `Decisions`.

## thoenissen/Reihitsu#2250

### Changed requirements

- FMT-BREAK-070 — The unbraced embedded statement of a loop, `using`, `lock`, or `fixed` starts its own line — added (`formatter/line-breaks-statements.md`)
- FMT-BREAK-071 — The `while` of a `do` whose body is not a block starts its own line — added (same spec)
- Non-goal of `formatter/line-breaks-statements.md`, "Unbraced embedded statements keep the line breaks the author wrote" — narrowed to the bodies of `if` and `else` that FMT-STRUCT-001 leaves unbraced. A second non-goal is added: the line break between a label's colon and its statement is kept as written (Q5 C).
- FMT-INDENT-004 — Unbraced embedded statements get one level — clarified. An example is added: a nested `using` indented, the `while` of a `do` at the `do`'s level, and an owner behind a label. The normative sentence is unchanged, and today's formatter already gives this output once the lines are split.
- `line-breaks-statements.md` `Uses` gains FMT-INDENT-004 and FMT-STRUCT-001.

The requirements state their cause in syntax terms. The embedded statement of the seven named owners is not a block, and the gap between the token that ends the header (the `)`, or `do`) and the statement's first token holds no line break, outside a comment or inside one. The `while` is handled the same way: the gap between the embedded statement's last token and the `while` holds no line break. The statement kind is not listed; every non-block statement is covered. The owner list is complete: the only other constructs that hold an embedded statement are `if`, `else`, and a label.

Code owners are not changed. Whichever type implements FMT-BREAK-070 and FMT-BREAK-071 must be a code owner of `line-breaks-statements.md` or `line-breaks.md`. If the implementer adds a type, they add it there and in `sdd/specs/README.md`.

### Examples for the tests

FMT-BREAK-070 (four examples), FMT-BREAK-071 (two examples), FMT-INDENT-004 (the new example). Change-doc items 1 to 4 repeat these examples. Item 6 shows the changed results of code fixes (RH3004, RH5205, RH5111). The test implementer can derive a regression test for one of these fixes from the RH5205 example there, tagged with the formatter requirement.

### Examples checked

All with `scripts/format.sh` on copies under `/tmp/esl2/`, run twice. The input blocks were compared with today's output. Each output block was formatted again: it was stable and unchanged, so every part outside the new line breaks agrees with today's requirements.
- FMT-BREAK-070, example 1 (= change doc 1): today's output equals the change doc's "before". The output block is stable. It parses, but compiles only with `/unsafe` (CS9401 on `unsafe void M`, needed for `fixed`). Nothing else fails.
- FMT-BREAK-070, example 2 (= change doc 2): today's output equals "before". The output is stable and compiles.
- FMT-BREAK-070, label example (= part of change doc 4): today's output differs only by `W: while (a) a = false;` staying on one line. The output is stable and compiles.
- FMT-BREAK-070, other side: today's output differs only by `&& b) a--;` staying on one line. The output is stable, including `q */ a--;` behind the multi-line comment, and it compiles.
- FMT-BREAK-071, example 1: today's output differs only by the three `do` lines staying whole. The output is stable. In a check, I removed the blank line between the two `do` statements, and the formatter wrote it back. I also checked that no blank line is added in front of `D: do` (a labeled statement), so the example shows none. It compiles.
- FMT-BREAK-071, other side: today's output differs only by `do a++;` staying on one line. The output is stable and compiles.
- FMT-INDENT-004, new example: today's output equals the output block (`format.sh`), which is stable and compiles.
- Change doc 6 (RH5205): `scripts/apply-fix.sh RH5205` gives the "before" block. RH3004 (`delegate() { while (a) a = false; }`) and RH5111 (`Action f =` ⏎ `() => { while (a) a = false; };`) also lay out the lambda block's statements today, with the `while` kept on one line, so their results change too. RH5403, RH5404, and RH5417 keep the loop as written, because the statements are parts that keep their code (checked with `apply-fix.sh RH5417` and `RH5404`). RH5405 is withheld for `L: if (a) M(a, b);` and `while (b) if (a) M(a, b);` (`no-fix-offered`, unchanged).

### Output questions

_None._ The answers to Q3 and Q6 decide every case of this issue. The cases I decided by cause, which do not change what an answer gave:
- An embedded statement or a `while` behind the closing `*/` of a multi-line comment that starts on the header's line stays behind the `*/`. This is a rare class left as written, for FMT-BREAK-006's reason, which the maintainer accepted earlier. It is not an output question (`squad/maintainer.md`).
- A header that spans lines ends at its `)`, so the statement behind it moves. This follows Q6's rule as stated ("shares its owner's line", which is the line of the header's end).

### Internal choices

- Two requirements (070, 071), not one: the `while` line has its own reason. Alternative: one requirement with two sentences.
- The empty statement is stated inside FMT-BREAK-070's "Not a block" condition, with the line that FMT-BREAK-006's empty-statement exception covers only statements of a block or a section. Alternative: an exception sentence in FMT-BREAK-006.

### Follow-up candidates

_None_ beyond F1 in `00-lead.md` (braces for loop and resource bodies, from Q7 C), which the change doc records as a separate change.

## thoenissen/Reihitsu#2232

### Changed requirements

- FMT-PIPE-041 — A statement behind a label is laid out from the start of its line — added (`formatter/pipeline.md`, placed after FMT-PIPE-036). The cause: the target of `FormatNodeInDocumentAsync` is the statement of a labeled statement, and the label's colon stands on the line of the target's first token. The lines placed by the depth (braces, block statements, `else`, `catch`, `finally`, the `while` of a `do`) are then laid out from the line-start column. Its only caller is RH5403. RH3208 already does this through the context entry point (RH3208-003).
- FMT-PIPE-017 — changed: "the one exception" (FMT-PIPE-036) becomes two exceptions, FMT-PIPE-036 and FMT-PIPE-041.
- FMT-PIPE-024 — changed: the fact row "Else-if line" is now "Line-start layout" and also covers a labeled statement's statement on its label's line. The indentation bullet, the "No fact describes…" sentence, and the `Why:` follow.
- FMT-PIPE-036 — changed: the bullet no longer says that an `if` behind a label keeps its braces under `if`, and points to FMT-PIPE-041. The `Why:` names the exception.
- RH5403-003 — changed: the closing paragraph drops `L: if (a) { … }` from the "under the `if` keyword" list. A new example shows `L: if … else`, `D: do … while`, and `A: B: if`, with everything in the label's column.
- RH5204-007 — A line of a statement that does not start its line is also accepted under the statement's first token — added (`analyzer/RH5204.md`, placed after RH5204-004). The fix moves a reported line to the depth column, which is today's target (RH5204-006 is unchanged).
- `Uses`: `pipeline.md` gains FMT-SPACE-042; `RH5403.md` gains FMT-PIPE-041; `RH5204.md` gains FMT-BREAK-006, FMT-BREAK-070, FMT-PIPE-017, SHARED-DIAG-010.
- Ledger: FMT-BREAK-070, FMT-BREAK-071, FMT-PIPE-041, RH5204-007, inserted in sort order (`LC_ALL=C sort -c` passes).

Rule pages: unchanged. RH5204 now reports less, but only for a statement that does not start its line, which is a corner case. The RH5403 fix result changes only behind a label, which is also a corner case (role file, job step 4).

### Examples for the tests

FMT-PIPE-041 (two examples: the RH5403 fix behind labels, and a comment between the colon and the statement), RH5403-003 (the new label example), RH5204-007 (one block that is not reported, and one other-side block with the fix result).

### Examples checked

- FMT-PIPE-041 / RH5403-003, label example: `scripts/apply-fix.sh RH5403` on the input converges today (`fixed`, LF and CRLF). Today the braces, `else`, and `while` stand under the keyword (columns 11 and 14). Every line other than these columns matches the example. Whole-document formatting of the output block gives the same columns and adds one blank line in front of `D:`, which the fix does not write (SHARED-FIX-006). Input and output compile (`scripts/compile-fixture.sh`).
- FMT-PIPE-041, comment example: today the fix puts the braces at 19, under `if`. Whole-document formatting puts them at 8 (checked), which is the example's column. Compiles.
- FMT-PIPE-041, the other side (`L: /* a` ⏎ `b */ if (a) { c++; }`, stated in text only): today the fix puts the braces at 13, under `if`, and the requirement keeps that. Whole-document formatting puts them at 8. RH5204-007 accepts both.
- RH5204-007, the not-reported block: `scripts/apply-fix.sh --diagnostics-only RH5204` reports 10 diagnostics today, on the braces of `K: if`, the braces and `else` of `c++; if`, `return` in that block (column 17), and the braces of `else while`. The requirement reports none. Compiles.
- RH5204-007, other side: `scripts/apply-fix.sh RH5204` today reports both braces at 10 and moves them to 8, which equals the example's fix result. It stays the same after the change, because 10 is neither 8 nor 11. Compiles once the markup is stripped.
- Change doc 5 and 7: same inputs as above (5 = the RH5403 label example; 7 gives 6 diagnostics today, which equals the change doc's "before").
- `scripts/test.sh --project architecture`: 330 passed, and 1 failed (`EveryRequirementOfAnEnforcedSpecIsCovered`) on the four new IDs, which have no covering test yet. The test implementer fixes that. Spec consistency, structure, `Uses`, ledger, and work-folder pointers all pass.

### Output questions

**8 · RH5204 · Indentation must use 4 spaces per scope level — a statement whose lines mix the two accepted columns**

The answer to Q2 (A) accepts both columns for a statement that does not start its line. It does not say whether one statement may use both columns at once. I drafted RH5204-007 on reading A ("each line is judged on its own").

Input:
```csharp
class C
{
    void M(bool a, int c)
    {
        K: if (a)
        {
            c++;
           }

        L: if (a)
           {
            return;
           }
    }
}
```

Before (`main`): reported are the `}` of `K: if` (line 8) and both braces of `L: if` (lines 11 and 13). The `return` is not reported.

After, A (recommended): nothing is reported. Each line stands in one of its two columns.

After, B: each statement uses one column, the one its opening brace stands in. Reported are the `}` of `K: if`, which the fix moves to 8, and the `return` of `L: if`, which the fix moves to 15:
```csharp
class C
{
    void M(bool a, int c)
    {
        K: if (a)
        {
            c++;
        }

        L: if (a)
           {
               return;
           }
    }
}
```

Why A: it is the answer as stated ("accepts both columns"). No Reihitsu tool writes a mixed statement, so only hand-edited code reaches the difference.

Requirement IDs it touches: RH5204-007 (including the sentence on nested offsets, which follows from the reading) and RH5204-006. If B is chosen, I rewrite RH5204-007's "Each line is judged on its own" sentence, the nested-offset sentence, and the fix target.

### Internal choices

- A new FMT-PIPE-041 instead of widening FMT-PIPE-036. The two are different decisions, each with its own `Why:`, and they share one fact (FMT-PIPE-024). Alternative: one requirement for "a target whose line starts with a token of the same depth".
- The FMT-PIPE-024 fact is renamed to "Line-start layout" and covers both cases. Alternative: a second fact row. The code currently calls the flag `RootElseIfLine`; renaming it is the implementer's choice.
- RH5204-007's offset is measured from where the statement's line would stand when its first token is at its expected column, not from the line as written. A misindented label line therefore does not shift the accepted columns of its braces. Alternative: measure from the line as written, which can make the fix take two passes.
- The RH5204 fix target for a line in neither column is the depth column (today's target, the column formatting the document writes). Alternative: the first-token column.

### Follow-up candidates

_None._

## Whole run

- Files written: `sdd/changes/2026-12/embedded-statement-lines.md`; `sdd/specs/formatter/line-breaks-statements.md`, `formatter/indentation.md`, `formatter/pipeline.md`, `analyzer/RH5204.md`, `analyzer/RH5403.md`; `sdd/specs/requirement-ids.txt`.
- No documentation page changes (see above). No change to `sdd/specs/README.md`, because no code owner changed.
- Timing log: one `scripts/test.sh --project architecture` run under `SQUAD_ROLE=spec-author`.
