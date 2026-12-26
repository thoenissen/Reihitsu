Role: spec author
Commit: bc56bd2 (statements derived from `src/` as on `main` at f1eb98c)
Verdict: change doc written

The change doc is `sdd/changes/2026-12/code-behind-comment-closing-line.md`, the new requirement FMT-UNSUP-026. Two output questions are open (below). They do not block the tests of FMT-UNSUP-026; the tests of FMT-STRUCT-012, FMT-STRUCT-015, and FMT-USING-007 need the answers. The specs state the recommended outputs.

I got no intended fix, suspected cause, or hoped-for verdict in the prompt. A background note copied into my session said "declare the shape unsupported in this work"; that is answer 1A as `00-lead.md` records it, and I worked from `00-lead.md`.

## Changed requirements

- FMT-UNSUP-026 — Code behind the closing line of a comment that spans several lines is unsupported — added
- SHARED-COMMENT-012 — A comment that spans several lines belongs to the line it starts on — changed: the formatter's rule and its exceptions are replaced by the refusal; the analyzers' rule is unchanged
- SHARED-CHAIN-005, SHARED-CHAIN-007 — changed: the formatter's break behind such a comment goes; what RH5201 reports is unchanged
- FMT-BREAK-002, FMT-BREAK-006, FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035, FMT-BREAK-073, FMT-BREAK-074, FMT-BREAK-103, FMT-BREAK-037, FMT-BREAK-055, FMT-BREAK-065, FMT-BREAK-012, FMT-BREAK-019, FMT-BREAK-075 — changed: the clauses and examples about such a comment go
- FMT-BLANK-018, FMT-BLANK-020, FMT-BLANK-021, FMT-SPACE-001, FMT-SPACE-042, FMT-SPACE-045, FMT-PIPE-025 (Why), FMT-PIPE-029 — changed: the same
- FMT-PIPE-007 — clarified: the example's comment moves behind the code, since the old input is refused
- FMT-INDENT-030, FMT-USING-005, FMT-USING-013 — clarified: which inputs still hold such a line
- FMT-STRUCT-012, FMT-STRUCT-015, FMT-STRUCT-026 — changed: output question 1
- FMT-USING-007 — changed: output question 2
- RH3202-002, RH5417-003 — changed: one example each, whose fix is now withheld

`sdd/formatter-architecture.md` (the `PrecheckPhase` row) names the nineteenth shape. `sdd/specs/README.md` needs no change: no code owner changes. No rule page changes: a withheld fix for a refused shape is no normal case.

## Examples for the tests

FMT-UNSUP-026 (every condition on both sides, the reason and location, another requirement's reason at the same comment, the node-level example), SHARED-COMMENT-012, FMT-PIPE-007, FMT-PIPE-029, FMT-BREAK-006, FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035, FMT-BREAK-037, FMT-BREAK-073, FMT-BREAK-074, FMT-BREAK-103, FMT-BLANK-018, FMT-SPACE-042, FMT-SPACE-045, RH3202-002, RH5417-003. The fixes withheld: change doc, section 5. After the answers: FMT-STRUCT-012, FMT-USING-007.

Existing tests that hold the shape change too. I measured them with a throwaway copy of the repository outside it whose precheck had one added predicate (a measurement, not a proposed fix; deleted afterwards): 268 formatter tests and 67 analyzer tests failed, all CLI tests passed. By `[Requirement]` tag, with the number of failing formatter tests: FMT-BLANK-004 (5), -011 (8), -017 (2), -018 (40), -020 (1), -021 (3), -023 (1), -025 (1); FMT-BREAK-001 (1), -006 (16), -008 (1), -012 (2), -019 (13), -024 (1), -033 (11), -034 (5), -035 (2), -037 (9), -038 (1), -046 (1), -055 (1), -065 (1), -073 (2), -074 (1), -075 (3), -087 (1), -092 (1), -099 (1), -100 (1), -103 (11); FMT-CLEAN-004 (1), -012 (1); FMT-DOC-001 (1), -003 (1), -014 (3); FMT-EOL-005 (1), -006 (1); FMT-INDENT-006 (4), -012 (3), -023 (2), -028 (36), -029 (10), -030 (68), -031 (30), -032 (3), -034 (1), -041 (2); FMT-PIPE-004 (3), -007 (2), -010 (3), -013 (1), -017 (2), -018 (1), -024 (1), -025 (2), -026 (1), -029 (9), -040 (2); FMT-RAW-001 (2), -007 (65), -010 (1); FMT-SPACE-001 (4), -013 (4), -042 (2), -043 (1), -045 (4), -046 (21); FMT-SWITCH-007 (1), -015 (1); FMT-UNSUP-009 (1); FMT-USING-005 (4), -009 (1), -013 (3); SHARED-BLANK-008 (1), -009 (1); SHARED-CHAIN-005 (4), -007 (1); SHARED-COMMENT-012 (37); SHARED-LIMIT-003 (1); SHARED-TOUCH-001 (1), -002 (2). A test counts under each of its tags. The requirements in this list that the change does not name keep their text: their tests use such a comment only as one input among others and need another input. In the analyzer tests, the affected rules are RH3004, RH3202, RH5110, RH5201, RH5301, RH5303, RH5304, RH5403, RH5404, RH5412, RH5417, RH7101, and RH7304.

## Examples checked

- FMT-UNSUP-026 — `scripts/compile-fixture.sh`: every block compiles. Refusal, reason, and location: run on the throwaway copy, `(5,15)`, `(1,1)`, and `(5,5)` as the spec states; the block that is left unchanged is unchanged on `main` as well. The node-level example is not run.
- 20 of the 25 edited formatter examples — `scripts/compile-fixture.sh` compiles all 25; `scripts/format.sh` twice on `main`: output as the spec shows, the second run changes nothing. The other five differ as expected: FMT-UNSUP-026's first block (refused only after the change), FMT-PIPE-029's two (output of the context entry point, not of the document), and FMT-STRUCT-012 and FMT-USING-007 (output questions).
- FMT-PIPE-007 — run with `\r\n` in the comment and `\n` nowhere else: every written line break is `\r\n`.
- RH3202-002, RH5417-003 — compile; `scripts/apply-fix.sh --diagnostics-only` on `main` reports the marked span; the fix is offered on `main` and not offered on the throwaway copy.
- Every spec example of a rule, a fix, or a shared requirement that holds such a comment (57 pairs of rule and example) — `scripts/apply-fix.sh` on `main` and on the throwaway copy: the result differs only for RH3202-002, RH5417-003, and the example of SHARED-INIT-001 that marks reports only. RH5303-005 and RH5304-004 keep their fix.
- FMT-USING-007 (question 2, option A) — run on the throwaway copy with the line break added: document output and the RH7203 fix as the change doc shows. FMT-STRUCT-012 (question 1, option A) — not run; the expected output is stable under `scripts/format.sh`.
- The change doc's 21 code blocks compile; its *before* outputs were produced on `main`.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed, as expected before the tests exist: `FMT-UNSUP-026: no test covers it`.

## Can a phase or a fix produce the shape?

- **Formatter phases: yes, in two cases**, found by formatting about 85,000 generated fixtures without the shape and searching the output for it: the conversion of an accessor block or a get-only accessor list to an expression body, and the using sort. Both are the output questions below. No other phase wrote it.
- **Code fixes: none found.** I ran the fix of 150 rules of the RH3, RH5, and RH7 ranges — those whose specs show a reported example — on 14 variants each of their own examples with such a comment put into a random gap, the code always on the line below it, LF and CRLF. 2748 runs applied a fix, and none wrote the shape. The other ranges and gaps not drawn are not measured. The fixes that sort using directives share question 2's code; today SHARED-FIX-017 withholds RH7203 on that input.

## Who relies on the changed requirements outside the formatter

- SHARED-COMMENT-012: the analyzers of RH5201, RH5203, and RH5110. Their part of the requirement is unchanged.
- SHARED-CHAIN-005, SHARED-CHAIN-007: the RH5201 analyzer, through `FluentChainAnalysisHelper` and `SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail` (`Reihitsu.Core`), which the chain rewriter shares; the method stays.
- `TokenGapUtilities.HasLineBreakBetween`: `BlankLineCodeFixUtilities` in `Reihitsu.Analyzer.CodeFixes` reads it for SHARED-FIX-007 and SHARED-GETONLY-008 on documents no precheck has seen; it stays as it is.
- FMT-USING-005, FMT-USING-007, FMT-USING-013: the RH7201–RH7207 and RH5114 fixes, through `OrganizeUsingDirectivesInDocumentAsync`, which refuses no input (FMT-UNSUP-002).
- FMT-STRUCT-012, FMT-STRUCT-015: the RH3209 and RH3210 analyzers and fixes, through SHARED-GETONLY-003 and SHARED-GETONLY-007: which blocks are converted does not change, only the line break behind the comment.
- FMT-PIPE-029: the RH7101 fix.
- FMT-INDENT-030, FMT-PIPE-017: the RH5303 and RH5304 fixes, whose target can stand behind such a comment without holding it.
- FMT-BREAK-006, FMT-BREAK-035, FMT-BREAK-037, FMT-BREAK-065, FMT-BREAK-073: RH5110, RH5417, RH5403, RH5103, and RH5404 reference them; none references the removed clauses.

## What the shape settles

| Item | Settled | What remains |
|---|---|---|
| thoenissen/Reihitsu#1572 | completely | Its goal changes with answer 1A: the principle is not "code behind a comment stays on its line" but the refusal. |
| thoenissen/Reihitsu#1864 | completely | Every listed input and the question on FMT-BREAK-037 are refused, and the RH5302 and RH5308 fixes without effect are withheld. The issue's wish that the rules do not report formatter output holds as well: there is no such output. The reports themselves stay. |
| thoenissen/Reihitsu#2074 | partly | The formatter's part is settled: both inputs are refused. The fixes' part is not: which member shares its line across a comment that the token in front owns (`int M() => 1; /* c⏎d */ int _b;`) is still decided by `BlankLineCodeFixUtilities`, with the withheld fix of SHARED-GETONLY-008. The RH3202 and RH3209 fixes are withheld there today for another reason (SHARED-FIX-017). |
| `line-start-token-behind-multi-line-comment-tail.md` | completely | Accessor, brace, and pattern combinator are refused, and so are the brace sightings. |
| `rh5302-rh5308-operator-behind-multiline-comment-tail.md` | completely | Both fixes are withheld (run on the throwaway copy); the reports stay, as the entry says they must. The same holds for RH5110 and RH5206, which are offered without effect on `main`. RH5301 and RH5303 are withheld too. For RH5305 I could not reproduce the survey's offered fix; its formatted node holds the comment in front of its own `]`, so the fix is withheld as well. |
| `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md` | not at all | An analyzer gap: RH5203 does not report the argument (no diagnostic, before and after). |
| `chain-first-link-behind-multiline-comment-tail.md` | partly | The fix without effect is gone, though not through this change: it is withheld on `main` already (SHARED-FIX-017), and the refusal now withholds it as well. The column-based report of the first link stays. |

## Output questions

**1 · Formatter · an accessor block that becomes an expression body, with a comment over several lines behind the statement**

Input:
```csharp
class C
{
    private int _value;

    int Value
    {
        get { return _value; }
        set { _value = value; /* stored
            as given */
        } }

    int Count { get { return _value; /* read
        only */
    } } int Size => 1;
}
```

Before (`main`):
```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value;
        set => _value = value; /* stored
            as given */ }

    int Count => _value; /* read
        only */ int Size => 1;
}
```

After, A (recommended):
```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value;
        set => _value = value; /* stored
            as given */
    }

    int Count => _value; /* read
        only */

    int Size => 1;
}
```

After, B: the block is kept where code stands behind its closing brace on the same line and such a comment trails the statement.
```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value;
        set
        {
            _value = value; /* stored
            as given */
        }
    }

    int Count
    {
        get
        {
            return _value; /* read
        only */
        }
    }

    int Size => 1;
}
```

The other side of the boundary, unchanged under both options: with nothing behind the block's closing brace on its line, as such code is usually written, the block is converted and the comment stays behind the new `;`, with the next code on the line below.

Why A: it is the layout the same code gets today with a `//` comment in that place.

Why it is asked: today's output is code on the closing line of such a comment, which the formatter now refuses, so a second run would refuse the first one's output. Answer 1A shows only inputs that hold the shape. Touches FMT-STRUCT-012, FMT-STRUCT-015, FMT-STRUCT-026, FMT-UNSUP-005. Option B's output is written by hand from the rules for a kept block.

**2 · Formatter and RH7203 · Using directives must be ordered alphabetically by namespace — a directive with a comment over several lines becomes the last one, and code stands on the last directive's line**

Input:
```csharp
using System.Linq; /* queries
                      only */
using System; class C
{
    int x;
}
```

Before (`main`): formatting gives the following; no RH7203 fix is offered.
```csharp
using System;
using System.Linq; /* queries
                      only */ class C
{
    int x;
}
```

After, A (recommended): formatting gives
```csharp
using System;
using System.Linq; /* queries
                      only */

class C
{
    int x;
}
```
and the RH7203 fix is offered and gives
```csharp
using System;
using System.Linq; /* queries
                      only */
 class C
{
    int x;
}
```

After, B: the using block stays unsorted; formatting gives the following, RH7203 stays reported, and no fix is offered.
```csharp
using System.Linq; /* queries
                      only */
using System;

class C
{
    int x;
}
```

The fixes of RH7201 (System using directives must be placed before other using directives), RH7202, and RH7204 to RH7207 sort the block in the same way, so an option holds for them as for RH7203. The list is complete.

The other side of the boundary, unchanged under both options: with `class C` on a line of its own, the block is sorted and the class stays on its line.

Why A: it is what formatting and the fix do today with a `//` comment in that place, the space in front of `class C` in the fix's result included.

Why it is asked: as question 1. Touches FMT-USING-007, FMT-UNSUP-005, SHARED-FIX-017.

## Internal choices

- **The location of two comments.** In `/* a⏎b */ /* c⏎d */ X`, the shape is the second comment, on whose closing line the code stands. Alternative: the first comment.
- **Ties.** A comment another requirement refuses keeps that requirement's reason, so no existing message changes for it. Alternative: the new reason, which hides the more specific one.
- **A token without text** (the end of the file, an omitted array size) is no code; the next token with text decides. Alternative: refuse such an input only where the direct neighbour has text, which would let the shape through in `new int[ /* a⏎b */ ]`.
- **RH5110-006 is unchanged.** Its `Why` still says that formatting may keep a declaration behind comment text; that holds for a comment on one line. Nothing it reports changes.
- **SHARED-FIX-010 gets no new example.** The withheld fixes are examples of the rules' own specs and of the change doc.
- **The two earlier change docs stay as they are.** The new one records under *Decisions* that it replaces their answers for this shape.

## Follow-up candidates

- **Sighting for `chain-first-link-behind-multiline-comment-tail.md`:** the RH5201 fix is no longer offered on the entry's input on `main` (`no-fix-offered`, LF and CRLF); the report of the first link remains.
