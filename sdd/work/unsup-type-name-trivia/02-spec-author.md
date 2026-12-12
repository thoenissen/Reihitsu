Role: spec author
Commit: cf8d452
Verdict: spec written

The full draft follows the maintainer's batch-1 answers (1A, 2A, 3B, 4B in the maintainer's numbering) and the lead's decisions 1 and 2 in `00-lead.md`. My prompt carried the answers and no intended fix or verdict. Three cases the answers do not name had to be decided for the draft. They are under *Output questions*, and the draft follows each recommendation. Production code on the branch is `main` dc12bb4. Every *before* was measured on it.

## Changed requirements

- FMT-UNSUP-017 — Comments and directives in a gap the line-break phase joins are unsupported — changed: three table rows added (a declaration's type and its name; a declaration head's keyword; an indexer's `this`–`[`). The intro, the *These gaps only* bullet (other-side cases), the precedence paragraph (FMT-UNSUP-004 cases), and *Why* are updated. Three examples added: two refused, one other side with its output. `Uses` gains FMT-BREAK-011, FMT-BREAK-056, FMT-BREAK-057.
- FMT-UNSUP-024 — Comments and directives inside a declaration's type are unsupported — added (ledger updated). It has two examples: refused, and the other side.
- FMT-BREAK-056 — changed: a comment, directive, or disabled text in the gap now refuses (FMT-UNSUP-017), and the inside of the type refuses (FMT-UNSUP-024). The *Why* is updated, and the example "a comment in the gap keeps the line break" is removed. `line-breaks-joins.md` `Uses` gains FMT-UNSUP-024.
- FMT-BREAK-057 — changed: the same for the keyword gap. *Why* updated.
- FMT-BREAK-011 — clarified: trivia between `this` and `[` refuses (FMT-UNSUP-017).
- FMT-BREAK-058 — clarified: a comment in front of the `[` is refused, no longer "does not keep the list from being joined". The `this /* c */ [ulong …` case is removed from its example (input and output).
- FMT-BREAK-024 — example only: the two `public int // c` properties are removed. The qualifier is kept, because it also serves indexers and multi-line literals.
- FMT-INDENT-015 — example only: the vehicle is now an object creation's type argument list.
- FMT-INDENT-034 — clarified: FMT-BREAK-056 and FMT-BREAK-057 are added to the joins that leave no continuation line. Its example's vehicle is now an object creation. `indentation.md` `Uses` gains FMT-BREAK-056, FMT-BREAK-057.
- RH5419-003 — example only: the `this /* c */ [sbyte …` indexer is removed.
- RH5419-004 — changed: a comment, directive, or disabled text inside the type, between the type and `this`, or between `this` and `[` withholds through SHARED-FIX-010. Before, these were "a line break kept in front of the `[`", and `this /* c */ [` on one line did not withhold. The *Why* is updated. The not-withheld example loses the `this /* c */` case, and the withheld example gains `int this /* note */ [nuint a,⏎nuint b] => 1;`. `Uses` gains FMT-UNSUP-024.
- RH5110-006 — example only: `void /* d */ M<U>()` becomes `void M<U>() /* d */ where`, in the text and in both blocks.
- SHARED-FIX-010 — example text only: the RH2001 sentence now says `/* note */` is refused in the property too (FMT-UNSUP-017). `Uses` gains FMT-UNSUP-017.
- `sdd/formatter-architecture.md` — the `PrecheckPhase` row names the three new gaps and FMT-UNSUP-024. The `LineBreakPhase` row loses "which a comment, a directive, or disabled text keeps apart instead of refusing the input".
- Change doc `sdd/changes/2026-12/unsupported-declaration-head-trivia.md`, `Status: Draft`, with *Special cases* (Deleted / Checked and kept).

No rule page changes: the rules lose their fix only for the refused shape.

## Examples for the tests

FMT-UNSUP-017 (the three new examples, plus the new table rows), FMT-UNSUP-024 (both examples), RH5419-004 (the added `nuint` indexer), FMT-BREAK-056 and FMT-BREAK-057 (refusal replaces kept line).

The change doc's *Visible output changes* lists the code-fix inputs that move from "fixed" to "no fix offered": RH5111, RH5419, RH3202, RH5110, RH7101, RH2001.

## Examples checked

Fixtures are under `/tmp/sa2/`, outside the repository.

- FMT-UNSUP-017, refused examples (declaration head; every declaration kind): `scripts/compile-fixture.sh` compiles both. `scripts/format.sh` on `main` formats them, which is the change. The locations were counted by hand: (5,16) and (6,16). Not built yet.
- FMT-UNSUP-017, other side: compiles. `scripts/format.sh`, run twice and extracted from the spec, matches the output block.
- FMT-UNSUP-024, refused: compiles. Location (5,21) counted by hand. Not built yet.
- FMT-UNSUP-024, other side: compiles. `scripts/format.sh` leaves it unchanged, which matches.
- FMT-BREAK-058, FMT-BREAK-024, FMT-INDENT-015, FMT-INDENT-034 edited examples: each extracted from the spec and run through `scripts/format.sh` twice. Each matches its output block.
- RH5419-003 example and the RH5419-004 "do not withhold" example: `scripts/apply-fix.sh RH5419`, LF and CRLF, gives fixed, and the patched result matches the output block.
- RH5419-004 "no code fix" example with the added `nuint` indexer: compiles. `--diagnostics-only` reports 16 diagnostics per ending, one per marker. Code-fix mode gives no-fix-offered. The added indexer alone is fixed on `main`, measured in a separate fixture; that is the visible change.
- RH5110-006 example: `scripts/apply-fix.sh RH5110` gives fixed, and the result matches the output block.
- Change-doc befores: `scripts/format.sh` for inputs 1–4. `scripts/apply-fix.sh` for RH5111, RH5419, RH3202, RH5110, RH7101, RH2001: each was fixed on `main`, results as quoted. The CLI line form was measured on an FMT-UNSUP-004 input: `Error: <path>(5,13): unsupported syntax: … The file was left unchanged.`
- `scripts/test.sh --project architecture`: 294 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, "FMT-UNSUP-024: no test covers it", which is expected until the test implementer adds one. The `Uses`, ledger, ownership-map, and work-folder checks pass.
- Spec-wide scan: I wrote a Roslyn scan (`/tmp/scan/scan.cs`) over every `csharp` block in `sdd/specs` and `documentation`. It looks for trivia in the four new places.
  - Every variable-declaration hit is a comment, which FMT-UNSUP-004 already refuses, so nothing changes.
  - Every non-variable hit was handled above, or is an analyzer-only example whose rule ships no formatter-based fix: RH5035 (`this // …⏎[`), RH5046 (a comment inside a tuple return type), RH8303 (a doc comment inside a return type), and RH6005 (the fix inserts a space without the formatter). These are left as they are.
  - RH2001-007's example keeps its outcome (no fix).

## Output questions

**1 · Formatter, CLI — a directive or disabled text inside a declaration's type, or between an indexer's `this` and its `[`**

The maintainer's answer 3B named a comment in these places. Answer 1A named directives only for the type–name gap.

Input:
```csharp
using System.Collections.Generic;

class C
{
    public List<
#if X
        long
#else
        int
#endif
        > T { get; set; }

    int this
#if X
#endif
        [byte a] => a;
}
```

Before (`main`): formatted. The output is identical to the input.

After, A (recommended): the input unchanged, and the CLI reports `Error: <path>(6,1): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.` The indexer alone gives `… a comment or directive between this and the [ of an indexer …`. Code fixes that format such a declaration are no longer offered there; RH2001 on `private List<⏎#if X⏎#endif⏎int> Value { get; set; }` is measured fixed on `main`. Declared in this change.

After, B: formatted as today. Only comments are refused in these two places.

Why A: it is the same place as the comment the maintainer declared, and every other declared place refuses directives with comments, except in front of a statement's `;`.
Special cases: none either way. A deletes nothing beyond what 3B already declares.

**2 · Formatter, CLI — which types' inside counts: only the declarations of the type–name list, or also parameter, lambda-return, and conversion-operator types**

Input:
```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(List<int // c
        > a)
    {
        Func<List<int>> f = List<int // c
            > () => null;
    }

    public static implicit operator List<int // c
        >(C c) => null;
}
```

Before (`main`):
```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(List<int // c
                > a)
    {
        Func<List<int>> f = List<int // c
                                 > () => null;
    }

    public static implicit operator List<int // c
                                         >(C c)
    {
        return null;
    }
}
```

After, A (recommended): formatted as today. Only the types of the declarations in the complete list of answer 2A count: property, indexer, event with accessors, method, local function, delegate, operator, variable declaration, `foreach` variable, `catch` variable, `out`/deconstruction declaration, type pattern with a name, and typed `from`/`join` variable. That list is complete. A type inside an expression (`new List<int /* c */>()`, a cast, `typeof`) is formatted either way.

After, B: the input unchanged, and the CLI reports `Error: <path>(6,21): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.` A parameter's type, a lambda's return type, and a conversion operator's type count too. Declared in this change.

Why A: answer 2A drew the declaration list as complete and left parameters out, and the same list keeps both places of the type alike.
Special cases B would delete: none. The list guards serve expressions too.

**3 · Formatter, CLI — a comment between a member's name and its parameter list (the neighbour of `this` / `[`)**

Input:
```csharp
class C
{
    C /* c */ (int a)
    {
    }

    int Get // c
        (int a) => a;

    void M()
    {
        int Local /* c */ (int b) => b;
    }
}

delegate int D /* c */ (int a);
```

Before (`main`):
```csharp
class C
{
    C /* c */ (int a)
    {
    }

    int Get // c
        (int a)
    {
        return a;
    }

    void M()
    {
        int Local /* c */ (int b)
        {
            return b;
        }
    }
}

delegate int D /* c */ (int a);
```

After, A (recommended): formatted as today. Not declared in this change. A follow-up issue proposes declaring it in a change of its own.

After, B: the input unchanged, and the CLI reports `Error: <path>(3,7): unsupported syntax: a comment or directive in front of the ( of a parameter list. The file was left unchanged.` RH3202 and other fixes that format such a member are no longer offered there. Declared in this change, together with `this` / `[`.

Why A: the issue is about the declaration's type and name, and this place covers constructors, methods, local functions, delegates, operators, records, and lambdas with a return type. RH5035 already reports a comment there.
Special cases B would delete: the line-break phase's refusal to join a parameter list's opening parenthesis or bracket onto the declaration's line across a comment, a directive, or disabled text, if every owner of that join is declared. Under A, that refusal stays, so declaring `this` / `[` alone deletes nothing.

## Internal choices

- The type–name gap, the head-keyword gap, and `this`/`[` are rows of FMT-UNSUP-017, per lead decision 2. The inside of a declaration's type is a new requirement, FMT-UNSUP-024, because it is not a gap the line-break phase joins. The alternative was one requirement for all four places.
- Reason texts, which are visible and listed in the change doc for the lead to ask:
  - `a comment or directive between a declaration's type and its name`
  - `a comment or directive behind delegate, event, implicit, explicit, operator, or checked in a declaration`
  - `a comment or directive between this and the [ of an indexer`
  - `a comment or directive inside a declaration's type`
- Precedence: FMT-UNSUP-004 and FMT-UNSUP-010 keep their reasons where they refuse the same trivia, as the existing FMT-UNSUP-017 paragraph states. For FMT-UNSUP-024, FMT-UNSUP-004, FMT-UNSUP-009, FMT-UNSUP-010, and FMT-UNSUP-017 (name separator, rank specifier) win.
- Policy conflict, flagged for the lead: `sdd/policy.md` says "A shape that deletes nothing is not declared". FMT-UNSUP-024 and the `this`/`[` row delete nothing. The maintainer chose 3B after being told no special case had been found. The change doc records this under *Decisions* and *Why*.
- FMT-BREAK-024's qualifier is kept, against the issue's proposal; the change doc lists this under *Alternatives*. Only its example changed.
- Examples whose vehicle was a now-refused place were moved to an equivalent supported vehicle, so each keeps its point. These are FMT-INDENT-015, FMT-INDENT-034, and RH5110-006. They were not deleted.
- RH2001-007's text is left unchanged: its outcome and stated reasons remain true.

## Follow-up candidates

- If question 3 is answered A: declare a comment, directive, or disabled text in front of a parameter list's opening parenthesis or bracket, for every owner. That deletes the refusal in `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine` / `CollapseOpenParenToDeclarationLine`. This is escalation 10; it is asked above as question 3.
