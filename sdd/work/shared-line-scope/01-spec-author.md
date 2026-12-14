Role: spec author
Commit: 6b2c0d8
Verdict: #1773: shape question; #1443: shape question (its open part is decided by the answer to #1773's question)

No intended fix, suspected cause, or hoped-for verdict was in my prompt. No spec, change doc, or rule page is written yet: the run's two issues share one shape question, so the full draft waits for the answer (`squad/roles/spec-author.md`, *Before the full draft*).

## thoenissen/Reihitsu#1773

### Changed requirements

None yet. The draft is written on the answer to question 1.

### Earlier decisions that settle part of the issue

- thoenissen/Reihitsu#1363 Q2, decided in round 9, item 10 of thoenissen/Reihitsu#912 (option a; tracked in thoenissen/Reihitsu#1394, still open for this item): the shared-line rule of SHARED-FIX-007 applies only to fixes that lay out the member; a fix that only renames or rewrites a token keeps the shared line. Example decided: RH4106 on `private int Value; private int _b;` gives `private int _value; private int _b;`. The issue's text says the reading for gap-only fixes "was never decided"; this decision already covers renames and token rewrites, and the spec text does not state it yet (SHARED-FIX-007 still says "every fix that formats the changed member, or code inside it").
- RH5111-004 (unchanged) already decides the line of an enum member, a parameter, or a variable declarator that shares its line with the code in front of it: its first token keeps its line and column. The member in front of a changed enum member therefore stays on its line under every reading that keeps RH5111-004.

What is left in question is the boundary between those decided ends: the spacing fixes (RH6023, RH6024), whose reason the lead may find covered by item 10's pattern, and the fixes that lay out only part of a member's lines (RH5111 on a field declarator or an enum member) or join a line of it (RH5113).

### Today's output, measured

`scripts/apply-fix.sh <ID> <dir>` on `main` e9b2395 (tree 6b2c0d8), fixtures in `/tmp/sa/fx/`; LF and CRLF arms give the same result in every case, each `fixed (1 action(s), 1 iteration(s))`:

| Fix | Input | Today |
|---|---|---|
| RH6024 | `int _a = 1+2; int _b;` | `int _a = 1 + 2; int _b;` (shared line kept) |
| RH6024 | `int _b; int _a = 1+2;` | `int _b; int _a = 1 + 2;` (kept) |
| RH6023 | `int _a =1; int _b;` | `int _a = 1; int _b;` (kept) |
| RH5111, field | `private int _a; private int _b =⏎        1;` | `private int _a; private int _b = 1;` (kept) |
| RH5111, field | `private int _b =⏎        1; private int _a;` | `private int _b = 1; private int _a;` (kept) |
| RH5111, enum member | `A, B =⏎        1,` | `A, B = 1,` (kept) |
| RH5111, property | `private int _a; public int P { get; } =⏎        1;` | `private int _a;⏎    public int P { get; } = 1;` (separated) |
| RH5111, property | `public int P { get; } =⏎        1; private int _a;` | `public int P { get; } = 1;⏎    private int _a;` (separated) |
| RH5113 | `int _a; int _b⏎        ;` | `int _a;⏎    int _b;` (separated) |
| RH5113 | `int _b⏎        ; int _a;` | `int _b;⏎    int _a;` (separated) |
| RH4106 | `private int Value; }` | `private int _value; }` (kept; settled by item 10) |

The fixes that separate today are exactly the callers of `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`: RH2001, RH3202, RH3203, the expression-body fixes of `ExpressionBodyToBlockCodeFixProviderBase`, the get-only fixes of `GetOnlyMemberExpressionBodyCodeFixProviderBase` (RH3209, RH3210), the empty-type fixes of `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`, RH5110, RH5111 (property only), RH5113, RH5401, RH5404, RH5408, RH5417, RH5419. That list is complete for today's code (one `rg` over `src/`); every other fix keeps a shared line.

### Output questions

**1 · Code fixes · a fix on a member that shares its line with another member or with the type's closing brace**

The rows below are the boundary cases; the list of fixes in each option is complete where it says so.

Input (one row per fix; each line stands in `class C { … }` or `enum E { … }`, indented four spaces):

| Fix | Input | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|
| RH6024 · Binary operators must be spaced correctly | `int _a = 1+2; int _b;` | `int _a = 1 + 2; int _b;` | same as Before | same as Before | `int _a = 1 + 2;`⏎`int _b;` |
| RH6024 | `int _a = 1+2; }` (the type's `}`) | `int _a = 1 + 2; }` | same as Before | same as Before | `int _a = 1 + 2;`⏎`}` |
| RH6023 · Assignment operators must be spaced correctly | `int _a =1; int _b;` | `int _a = 1; int _b;` | same as Before | same as Before | `int _a = 1;`⏎`int _b;` |
| RH5111 · Assignments must have proper line breaks, field | `private int _b =`⏎`1; private int _a;` | `private int _b = 1; private int _a;` | same as Before | `private int _b = 1;`⏎`private int _a;` | as B |
| RH5111, field | `private int _a; private int _b =`⏎`1;` | `private int _a; private int _b = 1;` | same as Before | same as Before (RH5111-004 keeps the declarator's line) | as B |
| RH5111, enum member | `A, B =`⏎`1, C,` | `A, B = 1, C,` | same as Before | `A, B = 1,`⏎`C,` | as B |
| RH5111, property | `public int P { get; } =`⏎`1; private int _a;` | `public int P { get; } = 1;`⏎`private int _a;` | same as Before | same as Before | same as Before |
| RH5113 · Declaration semicolon must stay on the declaration line | `int _a; int _b`⏎`;` | `int _a;`⏎`int _b;` | same as Before | same as Before | same as Before |
| RH4106 · Private field casing (decided, item 10) | `private int Value; int _b;` | `private int _value; int _b;` | same as Before | same as Before | same as Before |

In C# for the main case, RH6024:

```csharp
class C
{
    int _a = 1+2; int _b;
}
```

Before (`main`):

```csharp
class C
{
    int _a = 1 + 2; int _b;
}
```

After, A (recommended): as Before.

After, B: as Before; only the RH5111 rows on a field declarator behind which a member follows, and on an enum member, change (table).

After, C:

```csharp
class C
{
    int _a = 1 + 2;
    int _b;
}
```

- **A** — a fix gives the member its own line only where it lays out the whole member: the fixes the list above names (complete), RH5111 only on a property. A fix that changes only spaces or a token's text, and RH5111 on a field declarator or an enum member, keep the shared line. No output changes; SHARED-FIX-007 names the fixes it applies to.
- **B** — every fix that writes or removes a line break in the member's code separates it: in addition to A's list, RH5111 on a field declarator and on an enum member separate the member behind. Spacing and rename fixes keep the line.
- **C** — every fix separates, the spacing fixes included (the issue's literal reading); renames stay kept as item 10 decided.

Why A: a fix that only changes spaces, a name, or one declarator inside a declaration lays out no member, so the shared line is not the code its diagnostic names (SHARED-FIX-006), as item 10 already decided for renames; and it changes no output.

Follow-up filter facts: the case damages no user code under any option. Corpus: no hit — `rg` over this repository's `src/` and a shallow clone of `thoenissen/Scruffy` found no line that holds two member declarations, and none where a member's `;` is followed by a closing brace on the same line. The lead may therefore treat this as a rare shape (`squad/maintainer.md`, *Rare shapes are the lead's*); option A changes no output of code people commonly write.

### Internal choices

None yet.

### Follow-up candidates

None.

## thoenissen/Reihitsu#1443

### Changed requirements

None yet. The draft is written together with #1773's.

### Earlier decision that settles the issue's main case

thoenissen/Reihitsu#1363 Q3, decided in round 9, item 11 of thoenissen/Reihitsu#912 (option a; recorded on thoenissen/Reihitsu#1393, from which this issue was split): the RH5417 fix moves the type's `}` that shares a line the fix edits to its own line, "as decided for #1170: the next member to its own line". The issue's own case is therefore not asked again. Today (`scripts/apply-fix.sh RH5417`, LF and CRLF, `/tmp/sa/fx/rh5417/`):

| Input | Today | Decided |
|---|---|---|
| `class C⏎{⏎    void M() { } }` | `    void M()⏎    {⏎    } }` | `    void M()⏎    {⏎    }⏎}` |
| `    int _a; void M() { } }` | `    int _a;⏎    void M()⏎    {⏎    } }` | the same with `}` on its own line |
| `    void M() { } /* c */ }` | `    void M()⏎    {⏎    } /* c */ }` | — (see below) |
| `class C { void M() { } }` | `class C { void M()⏎          {⏎          } }` | — (see below) |

RH3202 shows the same today: `    int M() => 1; }` → `    int M()⏎    {⏎        return 1;⏎    } }`.

### What the answer to question 1 decides here

The decision ties the brace to the member rule ("as decided for the next member"), so I read its answered pattern as: the closing brace of the member list that holds the changed member goes to its own line exactly where a member behind the changed member would, under every condition of SHARED-FIX-007 (*Shared line*):

- for every fix the shared-line rule applies to — under question 1's option A the complete list above (RH3202 on `int M() => 1; }` then gives `}` its own line too), and not for a spacing fix (`int _a = 1+2; }` keeps its line under A and B; row 2 of the table);
- the closing brace of a type, a namespace, or an extension block alike, since each ends a member list (an enum member's fix is not in A's list);
- not where the line where the changed member's chain starts does not begin with a member, such as a type written on one line (`class C { void M() { } }` keeps `}` behind, as the members stay today in RH5417's spec example);
- across a comment in the gap as SHARED-FIX-007 (*A comment in the gap*) states: `} /* c */ }` gives `} /* c */` and the type's `}` on the next line.

If the lead does not read the pattern this way, those rows are a question of their own, in the shape of question 1.

### Rare shapes for the lead

No corpus hit for either shape (searches as in question 1); no user code is damaged under either option. Recommendations, for the lead to decide as rare shapes:

- **Several closing braces behind the member** — `namespace N⏎{⏎    class C⏎    {⏎        void M() { } } }`. Recommended: each brace goes to its own line, each in the column of its own list's brace, as formatting the document gives (`scripts/format.sh`, measured): `        }⏎    }⏎}`. Alternative: only the type's brace moves, and the namespace's `}` stays behind it (`    } }`), which formatting the document then moves.
- **A member behind the closing brace of a nested type** — `    class D⏎    {⏎        void M() { } } int _x; }` (D nested in C). Recommended: D's `}` goes to its own line, and `int _x; }` stays together behind it on that line, because `_x` belongs to another member list than the changed member; formatting the document then separates it. Alternative: separate `_x` and C's `}` as well.
- **The brace's column** — the decision says the type's column. Recommended for the draft: the whitespace that stands at the start of the line on which the list's opening brace stands, as written, which is the type's column in Allman and K&R layout alike. This differs from the type's line only where the opening brace stands on a line indented differently from the type's head, a shape the layout rules report.

### Internal choices

- One change doc for both issues: they share one cause, the shared-line rule of SHARED-FIX-007, and the brace is decided as an extension of the member rule (`squad/several-issues.md`). If question 1 is answered A, #1773 changes no behavior and its part of the change is a clarification; the change doc then lists only #1443's visible change.

### Follow-up candidates

None.

## Whole run

- No spec, ledger, or rule page edited; no architecture test needed yet.
- Fixtures and measurements: `/tmp/sa/fx/` (outside the repository), outputs `/tmp/sa/out-*.txt`.
