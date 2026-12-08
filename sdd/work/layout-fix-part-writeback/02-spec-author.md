Role: spec author
Commit: a3f0b1de
Verdict: change doc written

Written on the maintainer's answers 1A and 2A and on decisions 1 and 2 in `00-lead.md`. The prompt carried no intended fix or hoped-for verdict, so there was nothing to set aside.

## Changed requirements

- SHARED-FIX-013 — The parts of a construct a fix lays out keep their own code — added (`sdd/specs/shared/code-fixes.md`, before SHARED-FIX-008; ledger updated; `Uses` gains FMT-BREAK-012 and FMT-BREAK-013).
- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — clarified: the normative sentence and the *Moved code* bullet point to SHARED-FIX-013 for parts; nothing else changes.
- RH5101-003 — The fix lays out the argument list — changed: the parts are the arguments; new example `F(⏎out⏎var v, 1)`.
- RH5102-003 — The fix lays out the argument list — changed: the parts are the arguments; the list is judged on the arguments as kept, so `M(x⏎+= 1, y, y)` and `M(e⏎.B, y, y)` now become one argument per line; new examples.
- RH5303-005, RH5304-004 — changed: the parts are the creation's head (RH5303) or the assignment's target (RH5304), the elements that are not complex element initializers, and the expressions of complex element initializers; `1+2` example updated (RH5303) or added (RH5304).
- RH5305-004, RH5306-004, RH5307-004 — changed: the parts are the elements, the inner patterns plus the designation, and the index arguments; one example each.
- RH5308-004 — changed: the construct includes the branches that are conditional expressions; the parts are the condition and every other branch, a parenthesized conditional included; `b+1` example updated; parenthesized-branch example added.
- RH5403-003 — changed: the parts are the outermost statements that stand directly in a block; a non-goal added that the header stays as the formatter lays it out.
- RH5404-003 — changed: the parts are the members of the body; blank lines between members stay; the `K` example rewritten; a new example with `C`, `D` (a member that spans lines), and the nested `A`/`B`; a non-goal added for the header.
- RH5417-003 — changed: the parts are the statements of the bodies the fix lays out; new example.
- Change doc: `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md` (Status: Draft), with 10 visible output changes.

No rule page changed. The pages for these rules state what the fix lays out, not the code inside a part. RH5303's "will reformat the initializer" and RH5308's "reformats the expression" are still true of the layout. In doubt, I left them alone.

## Examples for the tests

SHARED-FIX-013 (RH5101: `1+2`, the `a+b⏎+ c` and lambda arguments, the verbatim string; RH5403: statements, nested block in two steps), RH5101-003, RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5306-004, RH5307-004, RH5308-004, RH5404-003, RH5417-003. The withholding bullet of SHARED-FIX-013 has its seeds in change 10 of the change doc: `M(1, a⏎+ b)` for RH5102, and a tab in front of a later line of a part.

## Examples checked

- Every C# block of SHARED-FIX-013, RH5101-003, RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5306-004, RH5307-004, RH5308-004, RH5403-003, RH5404-003, and RH5417-003 was extracted with its markup stripped. `scripts/compile-fixture.sh /tmp/f1774/ex`: 95 files, all compile.
- I ran each input through `scripts/apply-fix.sh <rule>` on `main` and compared the result (LF arm, patched) with the example's output. Status is `fixed` for every input under LF and CRLF.
  - Unchanged examples: all match `main`.
  - Changed or new examples: they differ from `main` only inside the parts, as the change doc lists. Examples: `1+2` against `1 + 2`; `int  y`; the blank line `main` inserts between statements; the expression bodies and attribute lists of RH5404; `>  1`/`var  rest`; the parenthesized conditional; the RH5404 `K` blank lines; the kept line breaks of RH5101/RH5102 change 4; the inner block of the nested RH5403 input, which `main` also lays out.
- The "before" blocks of the change doc are from those runs and from the fixtures of handover 01. Change 5 combines five fixtures and adapts their variable names.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: "SHARED-FIX-013: no test covers it". This is expected until the test implementer tags a test with SHARED-FIX-013. Every structure and consistency test passes.

## Output questions

**1 · RH5102 · Arguments should either all be on one line or each on its own line — a line break inside an argument that formatting would join (the same for RH5101)**

This is the one case the answers do not name directly. My draft decides it by answer 1A's reason (the part keeps its lines, with no line mapping), recorded in the change doc under *Cases decided by an answered pattern*. The lead may record it so or ask it.

Input:
```csharp
        M(x
            += 1, y, y);
        F(
            out
            var v, 1);
```

Before (`main`, measured):
```csharp
        M(x += 1, y, y);
        F(out var v, 1);
```

After, A (recommended; as drafted): the argument keeps its line break, so the list puts each argument on a line of its own.
```csharp
        M(x
            += 1,
          y,
          y);
        F(out
          var v,
          1);
```

After, B: the fix joins the line breaks the formatter joins inside an argument, and keeps the rest of the argument's code.
```csharp
        M(x += 1, y, y);
        F(out var v, 1);
```

Why A: the argument moves as one piece, as answer 1A chose; B changes the argument's lines, which brings back the line mapping that answer ruled out.

If B is chosen: RH5102-003's normative sentence and its last example, RH5101-003's `F(out …)` example, change 4 of the change doc, and the *construct's shape* condition in SHARED-FIX-013 revert to `main`'s outputs.

## Internal choices

- One shared requirement, SHARED-FIX-013, holds the write-back rules, and each rule spec names only its construct and parts. Alternative: restating the rules in eleven specs.
- A part is its first through last token with the trivia between them. The trivia in front of and behind a part belongs to the gaps and is laid out as on `main`. Alternative: the part's own leading comment lines travel with it, which would change outputs no answer covers.
- The subtrees a rule checks belong to the construct, not to the parts. These are the complex element initializers of RH5303 and RH5304, and the unparenthesized conditional branches of RH5308. Keeping them as parts would leave the diagnostic uncorrected after the fix (SHARED-FIX-001).
- Blank lines between two parts stay as written. This is a pattern decision from the earlier answer and SHARED-FIX-006 (*Blank lines*), listed in the change doc; it is visible only where blank lines already stand between parts (RH5404 `K`).
- A tab in front of a line of a part that spans lines withholds the fix (rare class, RH5601). Alternative: counting a tab as one column, as member moves do.
- Line breaks a part keeps get the detected line ending through SHARED-FIX-008's first paragraph, unchanged. Alternative: withholding for mixed line endings.
- Directive lines and comment lines in column 0 inside a part follow SHARED-FIX-007's moved-code classification, which stays unchanged.
- The header of RH5403/RH5404 and the signature of an RH5417 member stay as the formatter lays them out. This is written as a non-goal in RH5403 and RH5404, tracked on thoenissen/Reihitsu#1140.
- `shared/code-fixes.md` keeps `Code owners: —`. The new write-back type does not exist yet; whether it becomes a code owner of that spec once built is the implementer's and the spec checker's call (`sdd/README.md`, a type that implements shared behavior belongs to its shared spec).

## Follow-up candidates

- The leading comments and documentation comments of a part — for example a `/// <summary>x</summary>` above a member of a body RH5404 reports — are still laid out by the formatter: a one-line summary spreads over three lines (measured on `main`: `class K⏎{⏎    /// <summary>x</summary>⏎    int _a; }` becomes `/// <summary>⏎/// x⏎/// </summary>`). Whether a part's leading comment lines should keep their code too is an output question for a change of its own, filed as a follow-up and not asked in this run.
