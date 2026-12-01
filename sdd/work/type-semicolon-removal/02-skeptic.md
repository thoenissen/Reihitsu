Role: skeptic
Commit: c108330
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue comment it points to is agent text (it carries the footer). I treated it as a proposal, as `00-lead.md` does.

## Premise

**The issue is real.** Today the formatter indents an own-line `;` behind a type's closing brace as a continuation line (FMT-INDENT-034). With a comment between the brace and the `;`, it also inserts a blank line and indents the comment.

Mechanism: `ContinuationLineContributor.FindContinuedConstruct` (`src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/ContinuationLineContributor.cs`) does not treat the `;` as a scope token (`IsScopeToken` lists only braces and `do`'s `while`). The `;` belongs to the declaration, which starts on an earlier line, so the `;` gets that declaration's column + 4.

Three callers reach the case:
- **CLI.** Whole-document formatting.
- **RH5110 fix.** It formats the type declaration through `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` → `ReihitsuFormatter.FormatNodeInDocumentAsync`.
- **RH5404 fix.** Same path. It reaches nested types and, because the analyzer skips only `TypeDeclarationSyntax` with a semicolon, also **enums that carry their own `;`**.

Observed with `scripts/format.sh <dir>` on today's code. Fixture inputs are shown with ⏎ for line breaks:

| Fixture | Input | Output today |
|---|---|---|
| 15-eof | `class C⏎{⏎    int _x;⏎}⏎;` | `}⏎    ;` |
| 05-enum | `enum E⏎{⏎    A,⏎    B,⏎}⏎;` | `    A,⏎    B⏎}⏎    ;` (trailing comma removed, `;` indented) |
| 14 | interface / record own-line `;`; record struct `};` | `    ;` twice; `};` kept |
| 06 | the same with top-level statements in the file | `    ;` |
| m6 | type in a file-scoped namespace | `    ;` |
| m1 | `union U(int, string)⏎{⏎    public int Zero => 0;⏎}⏎;` | `    ;` |
| 08 | `namespace N⏎{ … }⏎} // c⏎;` (comment trails the namespace brace) | `} // c⏎    ;` |
| 10 | `static class X { extension(int i) { … }⏎    // c⏎    ; }` | `    }⏎⏎        // c⏎        ;` |
| 12 | `}⏎#pragma warning disable CS0169⏎;` | `    ;` |
| m3 | `namespace N { class C { int _x; }; enum E { A, B }; }` (one-line bodies) | `    };` after each |
| m5 | nested namespaces and a class, each `};` | all `};` kept |

**Not reachable, so dropped:**
- `class C { int _x; };;` does not compile (CS8803 for the second `;`).
- `void M() { };` inside a class is a parse error (CS1597).
- `}⏎#if DEBUG⏎;⏎#endif` (fixture 11), and every type inside `#if DEBUG` (fixture 13): the formatter parses without symbols, so that `;` is disabled text, not a token, and stays as written.
- `}⏎#region R⏎;⏎#endregion` (fixture 04) is already refused today: `unsupported syntax: a region directive inside a member` (FMT-UNSUP-023). That stays.

**Severity.** The issue is cosmetic and its reach is moderate:
- An own-line `;` behind a type is rare.
- `};` behind a type with members is the form C++-trained authors write. Today the formatter leaves it alone and it looks fine. The proposal changes that common form too, which the issue body never reported (see S1).
- Trivia between `}` and `;` is rare.

**Is the spec wrong instead?** No requirement demands today's output. FMT-INDENT-034 only places lines no other requirement places. FMT-BREAK-009's Why ("a semicolon on a line of its own looks like an empty statement") supports the issue. FMT-BREAK-009 and RH5113 cover fields, events, delegates, and properties with initializers. They do not cover types (`RH5113…Analyzer.Initialize` registers only those four kinds).

**Conflicts (SHARED-DIAG-010 / P11).** No rule reports the type's `;`, so the formatter does more than the analyzers here. That is P11 kind 2, a different construct: a new-rule candidate (see *Follow-up candidates*). I checked the rules that could flag the new outputs:
- RH6003 reports only whitespace in front of a `;` on the same line. `} /* note */;` stays clean.
- RH3102 reports only `EmptyStatementSyntax`.
- RH5030 (blank line after closing brace) checks statement lists only, so `}⏎class H` (Q2/Q3 reading A) is not flagged.
- RH5020 and RH8303 want the blank line that FMT-BLANK-011 keeps.

No conflict.

## Mechanism and candidates

_N/A_ as a bug: this is a behavior change.

The construct set comes from the dispatch types, not from the issue. These are the Roslyn nodes that own a `SemicolonToken` behind a `CloseBraceToken`:
- `BaseTypeDeclarationSyntax`: `TypeDeclarationSyntax` (class, struct, interface, record, record struct, union, `ExtensionBlockDeclarationSyntax`) and `EnumDeclarationSyntax`.
- `NamespaceDeclarationSyntax`.

`DelegateDeclarationSyntax` and `FileScopedNamespaceDeclarationSyntax` have no braces. A `;` behind a local function or a block is an `EmptyStatementSyntax`, a different construct (fixture 07: `void L() { };` gives `}⏎⏎;` today, reported by RH3102). FMT-STRUCT-031's list matches the dispatch set.

## Breaking inputs

**Failure classes that reach the change:**
- FC-002: the qualifier "starts its line" in FMT-INDENT-039 (see S3).
- FC-003 and FC-019 to FC-021: the gap guard of FMT-STRUCT-032.
- FC-004: the semicolon's trailing comment moves onto the brace's line.
- FC-010: CRLF and a second pass.
- FC-012: blank-line phase against the transform.
- FC-015: the gap check of FMT-STRUCT-018 and FMT-STRUCT-032 must have one owner.
- FC-016 and FC-027: every declaration kind and parent.
- FC-028: node-level and document formatting.
- FC-030: RH5404 on an outer type also removes the nested `;`. That is consistent with FMT-STRUCT-016, which already converts nested empty types.
- FC-033: line endings.
- FC-040: `/** */` and `///` in the gap under each documentation mode.

**Applicable matrices:** *Both sides of a removed token*, *Trivia in a gap*, *Parents of the handled node*. *Documentation-comment ownership* does not apply: the change removes the declaration's last token, not its first token, modifiers, or attribute lists. Every cell runs under LF and CRLF, with a second pass for stability.

**Removal side (FMT-STRUCT-031).** The expected output equals formatting the same input without the `;`. I checked that for d1/d2, m2/e4, and e5.

| # | Cell | Pinned by |
|---|---|---|
| R1 | `};` on the brace's line; `}⏎;` own line; `}⏎⏎;` (blank lines go with it, Q3); `}⏎;⏎⏎class C` (blank line behind stays) | none found |
| R2 | Semicolon's trailing trivia: `}; // c`, `}⏎; // c`, `}; /* c */` | none found |
| R3 | `}; /* a */ class D` on one line (m2): today `}; /* a */⏎class D`. Expected `} /* a */⏎class D`, which is today's output for e4 = the same input without `;` | none found |
| R4 | `}; /** c */⏎class D` (d1): today `};⏎⏎/** c */⏎class D`. Expected d2's output `}⏎⏎/** c */⏎class D`. The same with `/// <summary>c</summary>` (d3/d4). Run under DocumentationMode None/Parse/Diagnose (FC-040) | none found |
| R5 | `};` and `};class D` / `}; class D` on one line (03: today `};⏎class D`) | none found |
| R6 | Next token's leading trivia: `};⏎// c⏎class D` (m4: today `};⏎⏎// c⏎class D`); `};⏎#if X⏎#endif⏎class D` | none found |
| R7 | `;` last in the file, with and without a final newline (15, 15b) | none found |
| R8 | `}⏎;⏎⏎}` in front of an enclosing closing brace: the blank line must go. e5 shows that `}⏎⏎}` loses it today | none found |
| R9 | Kinds: class, struct, interface, record, record struct, union (C# 15), extension block (C# 14), enum (with a trailing comma too, 05), block namespace (nested, m5), type inside a file-scoped namespace (m6), file with top-level statements (06) | none found |
| R10 | Parents and form: compilation unit, namespace, nested type, static class holding an extension block. A nested `;` inside an outer type with `;` (both removed). One-line bodies `class C { int _x; };` (m3) | none found |
| R11 | Empty types FMT-STRUCT-017 leaves braced: `enum Empty⏎{⏎};`; body comment `class Inside { // reserved };`; C# 11 `class A⏎{⏎};` | **`EmptyTypeDeclarationTrailingSemicolonTests.EmptyClassFollowedByASemicolonKeepsItsBracesUnderCSharp11` pins today's unchanged output and must be updated** (name, summary, expected `class A⏎{⏎}`) |
| R12 | Empty types FMT-STRUCT-017 converts, as the neighbour on the other side: `class C⏎{⏎}⏎⏎;⏎class D` gives `class C;⏎class D` | `EmptyTypeDeclarationTrailingSemicolonTests.WhitespaceAndBlankLineBetweenClosingBraceAndSemicolonAreRemoved` and the rest of that class. No new test |
| R13 | `}⏎#if DEBUG⏎;⏎#endif`: the `;` is disabled text and must stay untouched | none found |

**Kept side (FMT-STRUCT-032, FMT-INDENT-039).** Outputs today, from `scripts/format.sh`, all inside `namespace N`, brace at column 4:

| # | Cell | Today | Pinned by |
|---|---|---|---|
| K1 | `} // c⏎;` (k7; also at file level, 08) | `    } // c⏎        ;` | token order only: `EmptyTypeDeclarationTrailingSemicolonTests.LineCommentBetweenClosingBraceAndSemicolonKeepsTheBraces` (empty type, whitespace-stripped). Column: none found |
| K2 | `} /* c */;`, `} /** c */;` (k5) | unchanged | `DocumentationCommentBetweenClosingBraceAndSemicolonKeepsTheBraces` (empty type, three doc modes). Type with members: none found |
| K3 | `}⏎// c⏎;` (k8) | `    }⏎⏎        // c⏎        ;` | order only: `CommentOnItsOwnLineBetweenClosingBraceAndSemicolonKeepsTheBraces`. Column: none |
| K4 | `}⏎/* c */⏎;` (k2), `}⏎/** c */⏎;` (k3) | blank line, then both lines at 8 | none found |
| K5 | `}⏎/* c */ ;`: comment and `;` share a line (k1) | `        /* c */ ;` | none found. **See S3** |
| K6 | `}⏎/// <summary>c</summary>⏎;` (k4) | blank line, doc comment expanded to three lines at 8, `;` at 8 | none found |
| K7 | `}⏎#if X⏎#endif⏎;` | `;` at 8 | order only: `DirectiveBetweenClosingBraceAndSemicolonKeepsTheBraces` |
| K8 | `}⏎#if false⏎    int _y;⏎#endif⏎;` (k6) | disabled text kept, `;` at 8 | order only: `DisabledTextBetweenClosingBraceAndSemicolonKeepsTheBraces` |
| K9 | `}⏎#pragma warning disable CS0169⏎;` (12) | `;` at 4 at file level | none found |
| K10 | Extension block in a static class with own-line `// c` and `;` (10) | blank line, both at 8 | none found |
| K11 | The boundary neighbour: a statement's `;` behind a conditional group stays a continuation line | `ContinuationLineIndentationTests.SemicolonBehindAConditionalGroupIsAContinuationLine` | No new test |
| K12 | Empty type `class C⏎{⏎} // c⏎;` (e2) | `} // c⏎    ;` braces kept. See the Q4 addition | order only, as K1 |

**Code-fix cells.** Commands: `scripts/apply-fix.sh RH5404 <dir>` and `scripts/apply-fix.sh RH5110 <dir>`. Every run was fixed in 1 iteration under LF and CRLF.

| # | Cell | Result today | Pinned by |
|---|---|---|---|
| F1 | RH5404 on `enum E { A, B };` (r1) | `enum E⏎{⏎    A, B⏎};` | none found |
| F2 | RH5404 on `class C⏎{⏎    enum E { A }⏎    ;⏎}` (r2) | `    }⏎        ;` | none found |
| F3 | RH5404 on `enum E { A }; // note` (r3) | `}; // note` | none found |
| F4 | RH5110 on `namespace N⏎{⏎    class C<T> where T : class⏎    {⏎        T _x;⏎    }⏎    // c⏎    ;⏎}` (kept class, node-level column, FC-028) | blank line inserted, `        // c⏎        ;` | none found |
| F5 | RH5110 on a nested `class I<T> where T : class { T _x; }⏎;` inside `class O` | `        ;` | none found |
| F6 | The change doc's RH5110 and RH5404 nested-type examples | — | none found |

**FC-028 cells:** FormatNode and FormatNodeInDocumentAsync on a type that owns the `;`, removal and kept alike.

**Coverage outside the tests:** no type declaration in `src/`, `scripts/`, or `samples/` ends in `};` (scanned), so the self-hosting scan is not affected.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `StructuralTransformPhase` | must change: the removal and its guard |
| `IndentationPhase` (FMT-INDENT-039) | must change, unless the refuse option below is taken |
| `BlankLinePhase`, `LineBreakPhase`, `DocumentationCommentFormattingPhase`, `HorizontalSpacingPhase` | must stay. d1/d2, e4, and e5 show today's phases already give the expected output once the `;` is gone |
| `PrecheckPhase` | must stay. The `#region` cell is refused today and stays refused |
| `Reihitsu.Core` (`EmptyTypeDeclarationSemicolonAnalysisUtilities`) | must stay in behavior. Its gap clause may be shared (see *Internal choices*) |
| Analyzers (RH5113, RH3102, RH6003, RH5030, RH5404, RH5412–RH5418) | not involved. RH5404's skip is thoenissen/Reihitsu#1959 |
| Code fixes | code not involved. Results of RH5110 and RH5404 change through the formatter (F1–F6) |
| Fix All | not involved |
| Rule docs | not involved |
| CLI | not involved |
| Change doc | must change: the code-fix results F1–F3 (RH5404 on an enum that owns its `;`) and F4 (RH5110 on the kept class) are visible output changes it does not list today |
| Tests | new formatter and code-fix tests. One existing test must be updated (R11) |

## Refuse option

**Refuse the whole change:** leave the `;` indented as today. Cost: nothing. But the output reads as an empty statement, which FMT-BREAK-009's Why calls wrong for every other declaration. The own-line class is rare, so refusing costs users little either way.

**The requested change (C, remove).** As drafted it needs:
- one new transform type, with handling for eight declaration kinds;
- a gap guard, which should be the existing check (below);
- one indentation condition for the kept class (FMT-INDENT-039).

**Simpler options for the issue as filed:**
- **B: unindent the own-line `;`, keep every `;`.** Only the indentation condition, no new type. It covers own-line and kept `;` alike and leaves `};` alone. It is the issue body's non-recommended option: the line still reads as an empty statement.
- **A: join `};`.** A line-break join in `LineBreakPhase` plus a comment guard. It pulls in P11 kind 1: RH5113 names "declaration semicolon on the declaration line", and its skipping of types would become that rule's own gap, a behavior change of RH5113 with new diagnostics.

Cost order: B < C ≈ A. Only C makes the kept class rare and needs no analyzer change. S1 puts this to the maintainer.

**Refuse the kept class only:** drop FMT-INDENT-039 and leave today's continuation column for a `;` that trivia keeps. Cost: nothing. Trivia between `}` and `;` is rare. The column condition is a cheap syntactic check, not machinery, so this refusal is optional. I recommend keeping FMT-INDENT-039 only while it stays one cheap condition with no new type.

**Declaring the shape unsupported** (escalation 10, for the lead):
- **Span:** a comment, a directive, or disabled text between the closing brace of a type, an enum, an extension block, or a block-scoped namespace and the `;` that follows it. That is the brace's trailing trivia and the semicolon's leading trivia, with no exception.
- **What it would delete:** the formatter-side guard of FMT-STRUCT-032 and all of FMT-INDENT-039. It would likely not delete the gap clause of `HasMeaningfulBodyTrivia`: the empty-type code fixes convert the node themselves before formatting, so their own check stays (FC-043).
- **What it would refuse:** whole files holding `} // end of class⏎;` or `}⏎#if X⏎#endif⏎;`. These are rare, but the refusal is a whole-file one for a token that declares nothing.

Recommendation: do not declare. The local keep is already a cheap check.

**Existing helper:** `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulBodyTrivia` (`src/Reihitsu.Core`). Its last clause makes exactly the FMT-STRUCT-032 decision (brace trailing trivia or semicolon leading trivia holds anything but whitespace and line breaks), but it accepts only `TypeDeclarationSyntax`.

## Output questions

The spec author's Q1–Q4 stand. My view on them:
- **Q1:** A. `ExtensionBlockDeclarationSyntax` is a `TypeDeclarationSyntax`, and RH5404 already lists it with the types.
- **Q2:** A. No rule asks for a blank line between types (RH5030 is statements only).
- **Q3:** A.
- **Q4:** A, with this addition. Under reading B the empty type `class C⏎{⏎} // c⏎;` loses its `;`. Today `class C⏎{⏎} // c` without the `;` formats to `class C; // c` (fixture e1, `scripts/format.sh`). So reading B ends at `class C; // c`, and FMT-STRUCT-018 would have to change too. If the removal ran after the empty-type conversion, that result would only appear on a second pass, an idempotency hazard (FC-010/FC-012). Reading A has no such interaction.

My additional questions:

**S1 · Formatter · a semicolon behind a type's closing brace: remove, join, or unindent** (the proposal against the issue body's options)

Input:
```csharp
class G
{
    int _x;
}
;

class H
{
    int _y;
};
```

Before (`main`):
```csharp
class G
{
    int _x;
}
    ;

class H
{
    int _y;
};
```

After, A (recommended, drafted): both removed.
```csharp
class G
{
    int _x;
}

class H
{
    int _y;
}
```

After, B: joined.
```csharp
class G
{
    int _x;
};

class H
{
    int _y;
};
```

After, C: own line, not indented; `};` unchanged.
```csharp
class G
{
    int _x;
}
;

class H
{
    int _y;
};
```

Why A: the token declares nothing, the formatter already drops it from empty types, and only A also removes it from the `};` form, which the issue never reported. B or C would leave `};` unchanged.

**S2 · Formatter · the blank line above a comment between the brace and a kept semicolon** (the issue body asked for no blank line; the proposal keeps it)

Input:
```csharp
class A
{
    int _x;
}
// c
;
```

Before (`main`):
```csharp
class A
{
    int _x;
}

    // c
    ;
```

After, A (recommended, drafted):
```csharp
class A
{
    int _x;
}

// c
;
```

After, B (issue body):
```csharp
class A
{
    int _x;
}
// c
;
```

Why A: every other comment on its own line gets this blank line, and an exception for this rare position would be a special case of its own.

**S3 · Formatter · a comment in front of a kept semicolon on the same line**

Input:
```csharp
namespace N
{
    class A
    {
        int _x;
    }
    /* c */ ;
}
```

Before (`main`):
```csharp
namespace N
{
    class A
    {
        int _x;
    }
        /* c */ ;
}
```

After, A (recommended): the line takes the brace's column, as `/* c */` on a line of its own above `;` does.
```csharp
namespace N
{
    class A
    {
        int _x;
    }
    /* c */ ;
}
```

After, B (the draft read literally): FMT-INDENT-039 covers only "a semicolon that starts its line", so this line stays a continuation line, as today.

Why A: the line still ends the declaration; only the comment's position differs from the case the draft already unindents.

## Internal choices

- **One owner for the gap check (FC-015).** FMT-STRUCT-018's last clause and FMT-STRUCT-032 read the same gap. Both should call one predicate, not a copy. The existing one is typed to `TypeDeclarationSyntax`; enums and namespaces need it too. Recommendation: one Core predicate over the closing brace and the semicolon tokens, called by both.
- **Who removes an empty type's `;`.** The spec gives it to FMT-STRUCT-017 for types it converts. Under Q4 reading A, I expect both transform orders to give the same output. That is reasoning, not a run: a removal first leaves the brace with the semicolon's trailing trivia, and the conversion then takes the brace's trailing trivia. Under reading B the order decides the output (see Q4 above). Recommendation: keep the spec's split and test R12 next to R11.
- **FMT-STRUCT-031's list of kinds** equals the dispatch set (`BaseTypeDeclarationSyntax` plus `NamespaceDeclarationSyntax`). No change needed.
- **The issue's header names FMT-BREAK-009 as its principle.** Option C does not use that requirement, so the PR should not cite it as the rule applied.

## Issue goals

thoenissen/Reihitsu#1960 is `agent-filed`.
- **Target 1** (the issue body recommended joining, `};`) is replaced by the comment's proposal (remove). This changes visible output → S1.
- **Target 2's "no blank line inserted"** is dropped by the proposal. This changes visible output → S2.
- **Target 2's "comment and `;` keep the type's column"** is kept (FMT-INDENT-039). Its same-line variant is S3.
- **"Done when"** (specified, LF and CRLF tests, second-pass idempotency) serves the purpose and stays.

## Architecture findings

_None._ The shared gap check is a hazard to avoid (above), not a defect found.

## Follow-up candidates

- **New-rule candidate (P11, a different construct).** No rule reports a `;` behind the closing brace of a type, an enum, an extension block, or a block-scoped namespace, and after this change the formatter removes it. RH5113 judges a declaration semicolon's line, not whether it exists, and covers other declarations. RH3102 covers empty statements. A candidate rule would report `class C { int _x; };` on the `;`; its fix would delete the `;` as FMT-STRUCT-031 does. File only if the maintainer confirms S1 A.
- **thoenissen/Reihitsu#1959.** Its expected fix output `};` becomes `}` once this change lands, as the spec author noted already. No new issue.

## Fixtures

These were in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/sk/` and are deleted. Every input whose result is stated above is given inline. `scripts/compile-fixture.sh` compiled every fixture used above. Fixture 06 reports only CS8805, a library compile of top-level statements; it compiles as an executable.
