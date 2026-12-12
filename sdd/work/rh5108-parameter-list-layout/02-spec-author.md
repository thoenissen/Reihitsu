Role: spec author
Commit: df6fdda (statements derived from it; spec diff committed on top)
Verdict: spec written

The full draft is written on the maintainer's answers under `Maintainer answers` in `00-lead.md`: 1A, 2A, and 3C. They are recorded in the change doc's `Decisions` section. In the lead's record of 3C, the "after" shows `int b` at 7 spaces. The formatter, and the spec, put it at 11, under `int a`, as in 1A. I took that to be a typo in the record.

Files:
- `sdd/changes/2026-12/parameter-list-fixes-lay-out-list.md` (new, `Status: Draft`)
- `sdd/specs/analyzer/RH5105.md`, `RH5106.md`, `RH5108.md`
- `sdd/specs/requirement-ids.txt`
- `documentation/rules/RH5105.md`, `RH5106.md`, `RH5108.md` (*How to fix it* only)

## Changed requirements

- RH5108-003 — The fix lays out the parameter list — changed (was: joins the first parameter to the opening parenthesis)
- RH5108-004 — A comment that does not end its line, or a directive, keeps the fix to the first parameter — added. It defines "a comment that ends its line in a gap of the list" by trivia position, which is the 3C boundary.
- RH5108-005 — No fix in a document with a syntax error — added (SHARED-FIX-011; RH5108 has no SHARED-JOIN-002)
- RH5105-003 — The fix joins the parenthesis to the declaration and lays out the parameter list — changed. It no longer cites SHARED-WS-003, whose "MUST NOT change any other text" no longer holds on this path.
- RH5105-004 — A comment that does not end its line, or a directive, keeps the fix to the parenthesis — added
- RH5106-003 — The fix lays out the parameter list — changed
- RH5106-004 — A comment that does not end its line, or a directive, keeps the fix to the parenthesis — added
- Header `Uses`, intro sentence, and non-goals of the three specs updated.
- `scripts/test.sh --project architecture`: only `RequirementCoverageTests` fails. The four new IDs (RH5105-004, RH5106-004, RH5108-004, RH5108-005) have no covering test yet, which is the test implementer's job. Spec-structure, `Uses`, ledger, and rule-page convention tests pass.

## Examples for the tests

RH5108-003 (three examples), RH5108-004, RH5108-005, RH5105-003, RH5105-004, RH5106-003, RH5106-004. Section 6 of the change doc lists the withholdings to test: SHARED-FIX-010 with the FMT-UNSUP-009 shape `void M(⏎int a // first⏎, int b)`, the SHARED-FIX-013 tab, and the RH5108 syntax error.

## Examples checked

Each example's input and output were extracted from the spec into `/tmp/sa5108/specex` and run on 34c07ff, whose code equals `main`.
- All examples, inputs and outputs: `scripts/compile-fixture.sh` compiles all of them except RH5108-005's input, whose CS1002 at (11,18) is the intended syntax error.
- Diagnostics (`apply-fix.sh --diagnostics-only`): each input reports exactly the marked spans. RH5108-003 reports 4, 1, and 3 spans in its three examples; RH5108-004 reports 6; RH5105-003 3; RH5105-004 1; RH5106-003 5; RH5106-004 1.
- RH5108-004, RH5105-004, RH5106-004: `apply-fix.sh` output equals the example's output, which is today's behavior and stays.
- RH5108-003 examples 1 and 3, RH5105-003, RH5106-003: the output equals `scripts/format.sh` on the input, run twice, and is idempotent.
- RH5108-003 example 2: differs from `format.sh` only inside parameters (`int  b`, and `1 +⏎2` against the formatter's `1⏎+ 2`), as the parts keep their code (FMT-PIPE-035). The output was derived by hand from the shift: `int c` moves 3 columns, so `2` goes from column 16 to 19. It compiles.
- RH5108-005: `apply-fix.sh` stops with parse-error. That the analyzer still reports there was read from `RH5108ParameterListMustFollowDeclarationAnalyzer`, which has no syntax-error check.
- Change doc 6, before: `apply-fix.sh RH5108` fixes both the FMT-UNSUP-009 shape and the tab shape today.

## Output questions

These are for the batch before the tests. The spec is written on the recommendation for each, and each changes only one clause if answered otherwise.

**1 · RH5108 · Parameter list must follow declaration — comment at the end of a line inside a parameter**

Input:
```csharp
class C
{
    void R(
        int // type
            a,
        int b)
    {
    }
}
```

Before (`main`):
```csharp
class C
{
    void R(int // type
            a,
        int b)
    {
    }
}
```

After, A: the whole list is laid out, and the parameter moves as one piece with its comment.
```csharp
class C
{
    void R(int // type
               a,
           int b)
    {
    }
}
```

After, B (recommended): unchanged from *Before*. Only the first parameter moves.

Why B: the formatter lays this list out differently again (it puts `a` under `int`), so A would not reach a stable layout in one application. A comment inside a parameter is also what the RH5107 and RH5109 fixes refuse to lay out. The confirmed 3C wording, "a comment at the end of a parameter's line", reaches this shape, but the reason given, "the comment only trails", does not settle it. The shape `int a = 1 + // c⏎2` is refused by the formatter (FMT-UNSUP-011), so under A the fix would be withheld there.

**2 · RH5108 · Parameter list must follow declaration — a `/* */` comment that spans lines at the end of a line**

Input:
```csharp
class C
{
    void M(
        int a, /* first
                  second */
        int b)
    {
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(int a, /* first
                  second */
        int b)
    {
    }
}
```

After, A: the whole list is laid out, as the formatter does.
```csharp
class C
{
    void M(int a, /* first
                  second */
           int b)
    {
    }
}
```

After, B (recommended): unchanged from *Before*.

Why B: the comment starts on a parameter's line but ends on another line. It is rare, and a one-line comment is a cheap check. A is what formatting gives, though, so A is a reasonable choice too. This applies the same way to RH5105 and RH5106.

**3 · RH5105, RH5106, RH5108 · rule pages, *How to fix it***

The new sentences are in change doc 7, with the old text next to them; they are modelled on the RH5101 page. The alternative is to leave the pages as they are ("The code fix applies this change automatically"). I recommend the new text, because the fix result changes in the normal case of a multi-line list.

**For the lead to confirm as covered by the answered pattern (not asked):** `void Q( // all⏎int a,⏎int b⏎)` for RH5106, and its RH5105 equivalent. The comment ends the line of the opening parenthesis, not a parameter's line. I wrote it on the layout side: comment in place, every parameter aligned at column 11 (`Q` in change doc 4), which is the formatter's output. The answer's reason, "the comment only trails", gives that one output. If you judge it open, it is a fourth question. The clause to change is the "a first parameter behind a comment that ends the line of the opening parenthesis…" sentence in RH5105-003 and RH5106-003.

## Internal choices

- RH5108-003 and RH5108-004 state the layout and the comment boundary once. RH5105 and RH5106 refer to them. The alternative is a new shared requirement covering all five parameter-list fixes (RH5105–RH5109); I rejected it because it would rewrite the accepted RH5107-003 and RH5109-003.
- The boundary is stated by trivia position:
  - A comment gets the layout when it is in the trailing trivia of the `(`, a comma, or a parameter's last token, and only whitespace stands between it and the line break that ends that trivia.
  - Everything else falls back to today's result, including documentation comments, which are leading trivia in Parse/Diagnose.
  - The list's trivia runs from the `(` leading trivia through the `)` leading trivia, as RH5107-004 counts it.
  - The alternative is a list of comment positions; I rejected it under role rule 6.
- RH5108-005 withholds the fix in a syntax-error document also on the fallback path, so the fix needs one condition. The alternative is to offer the single-gap edit there; that is a visible difference only in a rare class.
- In RH5108-003, the SHARED-FIX-010 withholding is stated with the FMT-UNSUP-009 example, rather than falling back to today's result for refused lists. The shape is rare, and RH5107 reports it.
- The SHARED-WS-003 example (RH5105, one parameter) and the token-gap-fixes non-goal still hold unchanged: the RH5105 fix still uses SHARED-WS-003 on its fallback path, and a one-parameter list gives the same result.

## Follow-up candidates

_None._

## Notes for the implementer and the skeptic

- No current caller passes the layout-only mode (FMT-PIPE-035) a target that has comments in the gaps between its parts: RH5101-004, RH5107-004, and RH5109-004 all withhold for those. The 3C outputs are confirmed only with whole-document `format.sh`. FMT-PIPE-035 says gap trivia is laid out by the phases, so the layout-only result should match, but nothing has run it yet.
- RH5105 moves the `(` and lays out the list. `FormatNodeInDocumentAsync` writes back the target's leading trivia as in the document, so the gap in front of `(` has to be removed by the fix itself.
