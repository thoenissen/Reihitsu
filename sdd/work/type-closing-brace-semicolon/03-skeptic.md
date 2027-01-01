Role: skeptic
Commit: 550a315
Verdict: output question

Proceed once the question below is answered. The rule, its boundary, and every other requirement hold. One finding (F1, below) needs a decision of the lead before the test implementer starts.

## Premise

Real. The semicolon is the declaration's own token, compiles, and no rule reports it, so an analyzer-only user never hears of it: on `class A⏎{⏎    int _x;⏎}⏎; class B⏎{…}` and eleven sibling fixtures, `scripts/apply-fix.sh --diagnostics-only` with every RH3, RH5, RH6, and RH7 rule reports nothing on a semicolon. The caller is every analyzer host. Formatting removes it (FMT-STRUCT-031, `DeclarationClosingBraceSemicolonRemovalTransform`). By P11 it is a different construct from RH3102 and RH5113, so a rule of its own is right, and the formatter owns the concern, so FC-014 does not apply.

- The declaration list of RH3108-001 is complete: in the Roslyn version used, only `BaseTypeDeclarationSyntax` and the namespace declaration own both a closing brace and an optional semicolon behind it. A second semicolon (`};;`) does not compile (CS8803, CS1022, CS1519), nor does one behind a method body (CS1597).
- SHARED-DIAG-008 allows the silence of RH3108-003: a directive inside the declaration or in the gap is present in every build that compiles the semicolon. SHARED-DIAG-010 does not cover the rule (no layout subject), and nothing the formatter writes is reported.
- RH5404 and RH5110: no conflict. The RH5404 fix drops the semicolon itself, and after the RH3108 fix `class C { int _x; }` stays RH5404's.
- The fix raises no new diagnostic in the results compared (`} class B`, `} int _y;`, `}⏎    int _y;`, `} }`, `}class B`, `}}`): every RH5 and RH6 diagnostic there was also on the input.

## Mechanism and candidates

_N/A_ (new rule).

## Breaking inputs

Classes that reach the change: FC-003, FC-004, FC-005, FC-007, FC-008, FC-015, FC-019, FC-020, FC-021, FC-026, FC-027, FC-046. Matrices: *Both sides of a removed token*, *Trivia in a gap*, *Parents of the handled node*, *Cost on the analyzer path*.

No existing test pins an RH3108 diagnostic or fix, so "existing test" below is "none found" for every row. The formatter's side of the same shapes is pinned by `DeclarationClosingBraceSemicolonRemovalTests`, `…AnotherBuildTests`, and `…DirectiveInsideTests`; RH3108-003 should use the same inputs, so that both surfaces are tested at one boundary.

| Cell | Expected |
|---|---|
| Kind: class, struct, interface, record, record struct, union, enum, extension block, namespace; each on the brace's line and on a later line | reported, fixed |
| Parent and nesting: file, block namespace, file-scoped namespace, type; a type in a type, both with semicolon (`};⏎};` and `}; };`); Fix All corrects both (FC-008, FC-026) | reported, fixed |
| Two parts of a `partial` type, each with a semicolon | one diagnostic per part |
| Missing closing brace with a semicolon behind it (syntax error) | not reported |
| Gap: whitespace; blank lines; whitespace at the end of the brace's line | offered |
| Gap: `/* */`, `/** */`, `//`, `///`, `#pragma`, `#region`, `#if !X` group of one branch; on the brace's line, on a line of its own, on the semicolon's line in front of it | reported, no fix (RH3108-007) |
| The same gap cells behind a **namespace** and an **enum**, not only a class: the shared check `HasMeaningfulTriviaInFrontOfSemicolon` takes no namespace | reported, no fix |
| Gap holds a closed `#if !X`/`#endif` group without disabled text | reported, no fix |
| Behind the semicolon on its line: `// c`, `/* c */`, a `/* */` that spans lines, each with and without a declaration behind it | no fix (SHARED-FIX-017) |
| Behind the semicolon on its line: `/// …` or `/** … */` that documents the next declaration (RH5104 does not report it, observed) | offered; the comment stays and still documents the next declaration, in every documentation mode |
| `/* c */ }⏎;` — a comment in front of the brace, semicolon on a later line | offered; the comment's line is unchanged |
| Below the semicolon: comment, `#region`, `#if`, `#endif`, blank lines, end of file with and without a line break | offered, unchanged |
| RH5412 and RH3108 on one empty class: RH3108's fix first, then RH5412's, and the reverse | both end in `class D;` |
| `X` defined and not defined for the groups of RH3108-003 | not reported in either build |
| Cost: many sibling types, and deeply nested types, each with a semicolon and a conditional directive inside | `KeepsSemicolonBehindClosingBrace` walks the trivia of the whole declaration per semicolon, so nesting is the quadratic axis; the helper is new on the analyzer path |

**F1 — extension block behind an open expression of another build.** The boundary RH3108-003 takes from FMT-STRUCT-031 rests on "a type declaration parses only as a type declaration". That is false for an extension block, whose `extension (…) {…}` is also the tail of an object creation. Input (`a`):

```csharp
class @extension
{
    public @extension(object c) { }
}
class C { }
static class S
{
#if X
    static object C = null;
    static object _o = new
#endif
    extension(C)
    {
    };
}
```

`scripts/compile-fixture.sh`: `a` compiles without `X` and, with `#define X` as first line, compiles too; with the semicolon removed, the `X` build gives CS1002 (`; expected`). `scripts/format.sh --dry-run` removes the semicolon today, and the RH3108 fix as specified would remove it as well.

Members of the class: a directive in the leading trivia of the declaration's first token, in front of a declaration whose first tokens also parse as an expression. Class, struct, interface, enum, record struct, and namespace hold a reserved keyword; for a record and a union I found no expression that ends with their form (by the grammar, not run). That leaves the extension block. It needs a type named `@extension` (CS9306 forbids the plain name) and is as rare as a shape can be; no corpus hit.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH3108 | must change (new) |
| Code fix and Fix All RH3108 | must change (new); does not format through the formatter, so SHARED-FIX-010 and SHARED-FIX-011 do not reach it |
| Formatter output | must stay, apart from F1 if the lead has it repaired |
| `Reihitsu.Core` | the decisions exist in `EmptyTypeDeclarationSemicolonAnalysisUtilities` (`IsSemicolonBehindClosingBrace`, `KeepsSemicolonBehindClosingBrace`, `HasMeaningfulTriviaInFrontOfSemicolon`); a second copy would be FC-015 |
| RH3102, RH5113, RH5404, RH5110, RH5412 to RH5416, RH5418, RH6003 | must stay; RH6003 also reports the space in `} ;` |
| Rule page, package README, resources | must change (new) |
| CLI, Playground | not involved |

## Refuse option

- **No rule** — refused by answer 1A.
- **No code fix** — saves the provider. Not recommended: the fix covers the common form (`};`) fully, and the refusals of RH3108-003 and RH3108-007 already drop the rare shapes at the cost of existing checks.
- **For the open question: no fix where the semicolon starts a line with code behind it** — costs one condition, as option B does, and gives the user less. The shape is rare.
- **F1** — keep the semicolon of an extension block when a conditional directive stands in front of its first token: one more condition in the helper that owns the boundary, serving both surfaces.
- **Declaring a shape unsupported** — not an option worth asking: a semicolon behind a closing brace is a common C++ habit, and refusing whole files for it deletes only the one transform.

## Output questions

**1 · RH3108 (new) · Declarations must not have a semicolon behind their closing brace — the semicolon starts its line, and something stands behind it on that line**

Input:
```csharp
class A
{
    int _x;
}
; class B
{
    int _x;
}
; /// <summary>C</summary>
class C
{
    struct S
    {
        int _x;
    }
    ; int _y;
}
```

Before (`main`): not reported. Formatting the document removes the semicolons and gives `class B`, the documentation comment, and `int _y;` lines of their own.

After, A: the line break in front of the semicolon goes, and what follows joins the closing brace's line:
```csharp
class A
{
    int _x;
} class B
{
    int _x;
} /// <summary>C</summary>
class C
{
    struct S
    {
        int _x;
    } int _y;
}
```

After, B (recommended): what follows stays on its line, in the semicolon's column:
```csharp
class A
{
    int _x;
}
class B
{
    int _x;
}
/// <summary>C</summary>
class C
{
    struct S
    {
        int _x;
    }
    int _y;
}
```

The list of what can follow is complete: another declaration or member, a documentation comment of the next declaration, or the closing brace of the declaration around it. Every other comment there withholds the fix. The neighbours are the same in both options: a semicolon alone on its line goes with its line, and a declaration behind `};` on the brace's line stays on that line, as already answered.

Why B: `class B` did not share the closing brace's line before, so the fix does not put it there; A turns two lines into one that formatting the document splits again.

Background for the lead, not for the message: I agree that answers 1A, 4A, and 5A do not decide it. 5A's reason, that `class B` shared the line before, is not true here. An unchanged text points to B: SHARED-FIX-007 (*The fixes it applies to*) says that under every other fix the members on the changed member's lines and the closing brace behind it stay where they are, unless the rule states its own handling. B changes the second example of RH3108-006, the sentence of RH3108-005 about the line breaks, and the change doc's entry and decision *One removal for every position of the semicolon*.

The other extension of an answer in RH3108-006, the enclosing closing brace on the same line (`}; }` gives `} }`), follows 5A's reason and the same sentence of SHARED-FIX-007; record it as covered.

## Internal choices

- **F1.** Either add the condition to FMT-STRUCT-031 (*Another build*) and its helper in this run, or file it separately. Recommended: in this run. RH3108 refers to that boundary, so without it the new fix ships with a case that breaks another build; it is one cheap check in the owner, and the formatter then leaves a rare construct as written, which is no output question. Withholding only the new fix would state the boundary twice. The `Why:` sentence of FMT-STRUCT-031 about type declarations has to change with it.
- **RH3108-002 speaks only of empty declarations** when it says another rule's report does not silence RH3108. `class C { int _x; };`, which RH5404 reports, is decided by RH3108-001 alone. Recommended: leave the requirement, and add one test for it.

Question 12: no requirement states its boundary as a list. RH3108-001's list is the dispatch type and is complete, RH3108-003 refers to the owner, and RH3108-007 states the cause.

## Issue goals

- "The fix result equals whole-document formatting": changed by answers 2A, 4A, and 5A. The PR has to say so.
- "A decision on how it interacts with RH5110 and RH5404": met without a requirement (*Premise*).
- Every other goal stands.

## Architecture findings

_None._ The boundary has one owner; RH3108-003 refers to it.

## Follow-up candidates

Only if the lead does not take F1 into the run: FMT-STRUCT-031 removes the semicolon of an extension block that another build reads as the end of `new extension(C) { }`. It damages user code (the other build gets CS1002); no corpus hit.
