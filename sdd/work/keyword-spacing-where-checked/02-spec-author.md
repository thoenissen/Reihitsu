Role: spec author
Commit: eafc645
Verdict: #2115: spec written; #2119: spec written

The draft follows the maintainer's answers to batch 1 as `00-lead.md` records them (Q1: option A, Q2: option A). The prompt carried no intended fix or suspected cause.

## thoenissen/Reihitsu#2115

### Changed requirements

- FMT-SPACE-031 — One space between a keyword and an identifier written with `@` behind it — added.
- FMT-SPACE-002 — Whitespace no rule covers is only collapsed — changed: the rule order gains FMT-SPACE-031 (and FMT-SPACE-032) at its end.
- Non-goals of `sdd/specs/formatter/horizontal-spacing.md`: "the space after `when`" now excludes the identifier written with `@` (FMT-SPACE-031).
- FMT-SPACE-024 — clarified, text only: a declaration modifier in front of an identifier written with `@` (`public@T G;`) is FMT-SPACE-031's.
- Change doc: `sdd/changes/2026-12/keyword-spacing-where-checked.md` (`Status: Draft`), covering both issues (same cause: no spacing rule decided either pair, which a join leaves empty). It lists the visible output changes, the RH5110 code-fix result included.

### Examples for the tests

FMT-SPACE-031 (three examples: the keyword list, the joined `where⏎@T`, the unchanged `typeof(@T)` / `default(@T)` / `checked(@x + 1)`).

Code fixes whose results change (step 7), checked with `scripts/apply-fix.sh RH5110` at eafc645: `class C<@T> where@T : class { T _x; }` gives `class C<@T>⏎    where@T : class` today and gives `where @T : class` after the change. Every other fix that formats a node holding such a pair writes the space the same way.

### Examples checked

All at eafc645, fixtures under `/tmp/sa2/ex` and `/tmp/sa2/p4`.

- FMT-SPACE-031, example 1: `scripts/compile-fixture.sh`: input and output compile. `scripts/format.sh` on a copy, run twice: the only change is `return@x` → `return @x`, so every other gap the example changes is new behavior. The output stays the same when formatted again (fixed point).
- FMT-SPACE-031, example 2 (joined): both blocks compile. Today the input gives `where@T : class`, and the output stays as it is (fixed point) on both passes.
- FMT-SPACE-031, example 3 (left unchanged): compiles. `scripts/format.sh` leaves it unchanged.
- FMT-SPACE-031, claims in the text: `await@t` → `await @t` and `select@x` → `select @x` today (earlier rules). `public@T G;` and `when@b` stay tight today. No spaced keyword/`@identifier` pair goes tight today (probe of `extern alias`, `using static`, `namespace`, `class`, `interface`, `struct`, `enum`, `record`, `record struct`, `where`, `case`, `when`, `goto`, `goto case`, `else`, `do`, `is`, `and`, `return`, `yield return`, all written spaced: none lost its space). The claim "No earlier rule puts no space between a keyword and an identifier" was checked by reading every `return 0` of the rules under `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/`: NoSpace, AttributeTargetColon (right token is a colon), NameColon (right token is a colon), Keyword (`;`, `(`, `[`), With (a collection element's `with`, always followed by its argument list).
- RH5110 fix: `scripts/apply-fix.sh RH5110 /tmp/sa2/fix/rh5110`: fixed, LF and CRLF, gives the result quoted above. The fixture compiles.

### Output questions

_None._

### Internal choices

- FMT-SPACE-031 is stated by token kinds (a keyword token, reserved or contextual, and an identifier token starting with `@`), not by a list of keywords, as the answer asks for a rule. The alternative was to state it for every identifier, `@` or not. No output differs between the two, because a keyword and an identifier without `@` always have whitespace between them, which FMT-SPACE-002 collapses to one space.
- The new rules come at the end of FMT-SPACE-002's order. No earlier rule decides either pair differently (see *Examples checked*), so where they stand changes no output.
- The spec's `Code owners` are unchanged: whether the implementer adds rule types or extends `KeywordSpacingRule` is the implementer's choice. A new type has to be added to `Code owners` and to `sdd/specs/README.md`.

### Follow-up candidates

**Formatter · a keyword directly in front of a string or character literal** (outside the run: the answer covers identifiers written with `@`, and a literal is another token kind)

Input:
```csharp
class C
{
    int M(string s, char c)
    {
        switch (s)
        {
            case"x":
                return 1;
            case@"y":
                return 2;
        }

        switch (c)
        {
            case'c':
                return 3;
        }

        return 0;
    }
}
```

Today's output (eafc645, `scripts/format.sh`): unchanged (`case"x":`, `case@"y":`, `case'c':`). By contrast, `is"z"` becomes `is "z"` and `not"x"` becomes `not "x"` (FMT-SPACE-024).

A: one space between `case` and a literal behind it (`case "x":`, `case @"y":`, `case 'c':`). B: keep as written. Recommendation: A, for the same reason as FMT-SPACE-031: the `case` keyword is spaced in front of every other operand. Requirement IDs touched: FMT-SPACE-002 (and FMT-SPACE-012 if `case` joins its list). Reachability: whole-document formatting and the CLI, of code written this way. No join produces it.

## thoenissen/Reihitsu#2119

### Changed requirements

- FMT-SPACE-032 — One space behind the `checked` of an operator head — added.
- FMT-SPACE-002 — changed (rule order, see #2115).
- FMT-SPACE-024 — clarified, text only: the `checked` of an operator head is FMT-SPACE-032's.
- `Uses` of `horizontal-spacing.md` gains FMT-BREAK-057.
- Change doc: the shared one above.

### Examples for the tests

FMT-SPACE-032 (two examples: the four operator heads with the unchanged `checked(a + 1)`, and the joined `checked⏎+`).

Code fixes whose results change, checked with `scripts/apply-fix.sh` at eafc645:
- RH3205: `public static C operator checked+(C a, C b) => a;` gives `public static C operator checked+(C a, C b)` with a block body today. After the change it gives `checked +`.
- RH3206: `public static explicit operator checked(int, int)(C c) => default;` gives `public static explicit operator checked(int, int)(C c)` with a block body today. After the change it gives `checked (int, int)`.

### Examples checked

- FMT-SPACE-032, example 1: input and output compile (`scripts/compile-fixture.sh`, the C# 14 instance `operator checked+=` included). `scripts/format.sh` twice: the input is unchanged today, and so is the output (fixed point).
- FMT-SPACE-032, example 2 (joined): both blocks compile. Today the input gives `operator checked+(C a, C b)`, and the output stays as it is (fixed point).
- Probe (`/tmp/sa2/p3`): the instance `operator checked++()` compiles and stays tight today, so FMT-SPACE-032's "whatever follows" covers it. The normative sentence does not name it.
- RH3205 and RH3206: `scripts/apply-fix.sh`: fixed, LF and CRLF, with the results quoted above. Both fixtures compile.

### Output questions

_None._

### Internal choices

- No requirement is written for a `checked` inside a documentation comment's `cref` (`<see cref="operator checked+(C, C)"/>`), which formatting leaves tight today. Documentation-comment text is not this phase's. The alternative was to say so in the spec. I left it out because a statement about it would specify an output nobody has decided.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture` at the draft: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, which reports that FMT-SPACE-031 and FMT-SPACE-032 have no covering test yet. The test implementer's tests resolve this. The structure, `Uses`, and ledger checks pass.
- No rule page changes: no analyzer reports either gap, and rule pages do not describe the formatter.
- Files: `sdd/changes/2026-12/keyword-spacing-where-checked.md`, `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/requirement-ids.txt`, this handover.
