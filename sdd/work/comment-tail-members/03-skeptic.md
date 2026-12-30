Role: skeptic
Commit: 3e5d651
Verdict: output question

One question is open (RH5517, an enum member behind the comment); decision 6 of `00-lead.md` rests on a premise that does not hold for it. Everything else can proceed. `00-lead.md` and the change doc carry no intended code change that had to be ignored; handover 02's recommendation on its output question was checked, not taken over.

## Premise

Real, for the part that is left. Caller and path: the code fixes in an IDE, on a document no precheck has seen.

- `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` (`src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs`) and `TargetAttributePlacementCodeFixProviderBase` break a gap between two members only when it stands on one line of the text (`SharesLineWithSiblingMember`). A line break inside the comment's text makes that false, so the member behind the `*/` stays.
- Only `GetOnlyMemberExpressionBodyCodeFixProviderBase.CanConvert` asks `SharesLineWithSiblingMemberAcrossMultiLineComment` when it registers. That is why RH3209 and RH3210 alone withhold on every side.
- Reproduced with `scripts/apply-fix.sh`, LF and CRLF equal, for RH5412, RH5404, RH5417, RH5113, RH5513, RH5517, RH3202 (outputs below).
- The formatter part of the issue is settled: `scripts/format.sh` refuses the shape (FMT-UNSUP-026).
- Nothing in `src/` holds the shape (text scan of the 1070 C# files; two hits, both comment text).

## Mechanism and candidates

Mechanism: a fix that separates the changed member from a sibling decides "shares a line" by the line on which each token stands, so a gap whose only line break lies inside a comment's text counts as separated, and the fix registers without asking whether the sibling stands on the comment's last line.

Dispatch types, all derived from the code:

- The callers of `FormatMemberOnLinesOfItsOwnAsync`: RH2001, RH3202, RH3203, RH3205 to RH3207, RH3209, RH3210, RH5110, RH5111 (property only), RH5113, RH5401, RH5404, RH5408, RH5412 to RH5416, RH5417, RH5418, RH5419. This equals the list in SHARED-FIX-007.
- `TargetAttributePlacementCodeFixProviderBase` with `SeparateLine`: the eleven rules of the change doc, plus RH5501, RH5503, and RH5530, whose lists belong to no member.
- `MemberDeclarationSyntax` as the changed member. It includes `EnumMemberDeclarationSyntax`, `GlobalStatementSyntax` (as a sibling), and an extension block.

Checked and not in the class: the shape fixes (RH5514 leaves the sibling on the line also without a comment), the ordering fixes (RH7102 offers no fix for any of five shared-line inputs), the RH5111 fix on a field's declarator, and RH7101 (no fix on either side, for either comment kind, also with a line of the declaration between the comment and the reported field).

## Breaking inputs

Classes that reach the change: FC-001, FC-002, FC-003, FC-008, FC-015, FC-016, FC-019, FC-027, FC-034. FC-005 and FC-020 do not: a directive, disabled text, `//`, and `///` end their line, so the gap is separated.

### The class: side, comment kind, owner of the list, token at the other end

| Member | Today | Under SHARED-FIX-020 | Existing test |
|---|---|---|---|
| Behind the changed member, `/** */`, sibling | offered: fails | withheld | RH3209 only (`RH3209…AnalyzerTests`, SHARED-GETONLY-008) |
| Behind, `/* */`, the fix edits another line | offered: fails | withheld | none found |
| Behind, `/* */`, the fix edits the comment's line | withheld | withheld | RH3209, RH3210, RH7101 |
| In front, `/** */`, a fix without the formatter | offered: fails | withheld | none found |
| In front, `/** */`, a fix through the formatter | withheld (SHARED-FIX-010) | withheld | RH5417 spec example (RH5417-003 area) |
| In front, `/* */`, the fix edits the comment's last line | withheld (SHARED-FIX-017) | withheld | `ACommentThatEndsOnTheLineOfTheMethodWithholdsTheFix` (RH3202), `VerifyAMultiLineCommentBehindAnotherDeclarationWithholdsTheFix` (RH5511), RH7101 |
| In front, `/* */`, the fix edits a later line | offered: fails | withheld | none found |
| List of a type, an extension block, a namespace, a file | offered: fails | withheld | none found |
| A top-level statement in front, a type behind | offered: fails | withheld (a member of the file's list, RH5110-006) | none found |
| **Enum member behind the comma and the comment (RH5517)** | **offered** | **not decided, see Output questions** | none found |
| Enum member in front of the comment (RH5517) | offered | stays: the fix leaves the next enum member behind the comma on one line too (SHARED-ATTR-026, last example, unchanged) | `VerifySpecificationExampleOfEnumMembersSeparatedByACommaOnOneLine` pins the one-line form |

### Candidates the ten examples of SHARED-FIX-020 do not hold

RH5412, siblings at the level of the file and of a namespace, `scripts/apply-fix.sh RH5412`; both are offered today and are withheld after the change:

```csharp
class E1 { } /** c
    d */ class A1 { int _a; }

namespace N
{
    class E3 { } /** c
        d */ class A3 { int _a; }
}
```

RH5412, a top-level statement or a namespace in front (one file each). Offered today, withheld after the change:

```csharp
int x = 1; /* c
    d */ [System.Obsolete]
class E1 { }
```

```csharp
namespace M
{
} /* c
    d */ [System.Obsolete]
class E1 { }
```

RH5412, tokens in front that belong to no member of the list (one file each). Offered today, result `class E1;` on its line, and stays offered:

```csharp
namespace N; /* c
    d */ [System.Obsolete]
class E1 { }
```

```csharp
using System; /* c
    d */ [Obsolete]
class E1 { }
```

```csharp
[assembly: System.CLSCompliant(true)] /* c
    d */ [System.Obsolete]
class E1 { }
```

RH5113, further comments, a line break, and a directive in the gap:

```csharp
class C
{
    int _q
        ; /** c
        d */ // e
    int _b;

    int _r
        ; /** c
        d */ /** e
        f */ int _c;

    int _t
        ; /** c
        d */
#pragma warning disable CS0169
    int _e;

    int _f; /** c
        d */ int _u
        ; int _g;

    int _h; int _v
        ; /** c
        d */ int _i;
}
```

All five are offered today. `_q` and `_t` stay offered. `_r`, `_u`, and `_v` are withheld; for `_v` the sibling `_h` on the other side stands on one line, so one side alone has to decide.

RH5417, Fix All next to a withheld member:

```csharp
class C
{
    void P() { } void Q() { } /** c
        d */ int _d;

    void O() { } int _b; /** c
        d */ int _c;
}
```

Today all three are fixed. After the change, `Q` keeps its diagnostic; `P` is fixed and still separated from `Q`; `O` is fixed and separated from `_b`, because the comment stands between two other members.

RH5417, a one-line type and an extension block in front of the comment: `void N` in `class D { void N() { } } /** e⏎f */ int _b;` stays offered (its neighbour is the closing brace), and RH5404 on `D` is withheld.

Line terminators: `int A() => 1; /** a<U+2028>b */ int _b;` is offered by RH3202 today, while RH3209 withholds for U+2028 and U+0085. One predicate gives withheld for both; one test with U+2028 is enough.

Neighbours that belong to no member and stay offered, none of them in the specs or the change doc:

- RH5513, a local function's later list, `int x = 1; /* c⏎d */ [A]⏎[B] void F() { }`, and `[B] void G()⏎{⏎} /* c⏎d */ int y = 2;`: offered today.
- RH5530, an accessor's later list, `get => 1; /* c⏎d */ [A]⏎[B] set { }`: offered today.
- RH5111, a field: `int _q =⏎1; /** c⏎d */ int _a;` gives `int _q = 1; /** c⏎d */ int _a;` today.

### Matrices

- *Trivia in a gap*: covered by the cells above. A directive cannot stand on the line of the `*/` behind other text, so `_t` is its only cell.
- *Parents of the handled node*: the list owners above.
- *Documentation-comment ownership*: a withheld fix moves nothing; the cells that stay offered keep today's output.
- *Both sides of a removed token*, *Tokens that touch*, *Picking the last element*, *Converted type*, *Anchor token*, *Ordering*: the change adds no such edit.
- *Cost*: one look at two gaps for each diagnostic, no new walk.

### Existing tests

Handover 02 left the hits of its text search partly unopened. I scanned every test file of the analyzer project for a comment that starts behind code and has code behind its `*/` (208 hits), read the list for every affected rule, and opened those that could verify a fix for a sibling gap. No test expects a fix that SHARED-FIX-020 withholds. The two RH5417 closing-brace tests and the RH5110 tests (diagnostic only) are unaffected.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers | must stay: no diagnostic changes |
| Formatter | not involved: refuses the shape (FMT-UNSUP-026) |
| Code fixes | must change: 14 registration sites do not ask the question today (RH2001, RH3202, RH3203, the expression-body base, the empty-type base, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419, the attribute-placement base) |
| RH3209, RH3210, RH7101 fixes | must stay |
| Fix All | follows: every provider of the class fixes one diagnostic after the other through its own registration |
| `Reihitsu.Core` | not involved: `SyntaxTriviaUtilities.AreSeparatedByEndOfLine` already gives the answer |
| Rule pages | must stay: `general-notes.md`, *A diagnostic without a code fix*, covers it, and *Comments that share a line with code* promises no fix the change takes away |
| Tests | must change: SHARED-FIX-020 has none |

## Refuse option

The change is the refuse option. An existing helper already makes the decision (`BlankLineCodeFixUtilities.SharesLineWithSiblingMemberAcrossMultiLineComment`), so it costs one condition at each of the 14 sites: no new type, no new mechanism. The class is rare (no hit in `src/`).

Other options, none recommended:

- **No change** — contradicts answer 2A.
- **Withhold every fix whose member touches a comment FMT-UNSUP-026 refuses**, one check in `ReihitsuCodeFixProviderBase` — fewer lines, but it also takes away the spacing and rename fixes and the fix behind a comment that starts its own line. The change doc rejects it already.
- **Declaring a shape unsupported** — already done for this shape (FMT-UNSUP-026); there is nothing left to declare.

## Output questions

**1 · RH5517 · Field attributes must be on their own line — an enum member behind a comment that spans several lines**

Input:
```csharp
enum F
{
    W, /** e
        f */ [A] X
}

class AAttribute : System.Attribute;
```

Before (`main`):
```csharp
enum F
{
    W, /** e
        f */ [A]
    X
}

class AAttribute : System.Attribute;
```

After, A: unchanged from today.

After, B (recommended): no fix offered; the diagnostic stays.

Neighbours, the same under A and B:

| Input | Output |
|---|---|
| `W, [A] X` on one line | `W,`, then `[A]`, then `X`, each on its own line, as today |
| the field `int _w; /** e⏎f */ [A] int _x;` in a class | no fix offered (answer 2A) |
| `[A] V, /** c⏎d */ W`, the changed member in front of the comment | fix offered as today: `[A]`, then `V, /** c⏎d */ W` |
| `W, /** e⏎f */⏎[A] X`, the member on the line below the `*/` | fix offered as today |

Why B: on one line, the fix gives this enum member a line of its own as it does for a field, so the answer for the field fits it, and the same rule treats both alike.

Facts for the lead, not part of the question:

- Handover 02 gave as reason for A that the fix never moves an enum member away from its neighbour. That is wrong for a member behind the comma. SHARED-ATTR-032 breaks the line in front of the list "whatever that token is"; its first example gives `V,⏎[A]⏎W`, `SpecExampleFixBreaksTheLineBehindAFieldAndAnEnumMember` pins it, and `scripts/apply-fix.sh RH5517` gives it for `W, [A] X` and for `W, /** e */ [A] X`.
- Decision 6 cites the comma sentence of SHARED-FIX-007. It decides the side behind the changed member (`V`), where an unchanged example of SHARED-ATTR-026 shows the output. It does not decide the side in front (`X`), which SHARED-ATTR-032 owns. No unchanged requirement and no answer shows that output.
- Only the member's first list on the closing line of a `/** */` comment is affected. With `/* e⏎f */`, no fix is offered today. A later list on a line below (`/* e⏎f */ [A]⏎[B] X`) is offered today, and stays under both options: SHARED-ATTR-032 leaves the gap in front of the first list alone when the comma stands there.
- Neither SHARED-FIX-020 nor the change doc names enum members. Whichever option is chosen, both need the case; under A, the sentence in the `Why:` that every fix that separates members treats the gap alike is not true for RH5517.

## Internal choices

1. **The refusal's cause.** SHARED-FIX-020 states its cause as "another member of the same list on the other side of the gap". The cause that fits all fixes is: the fix would write a line break between the two members if the gap stood on one line. It gives every row of the table above, includes `X` under option B, and leaves out `V`. Recommendation: state it that way under B; under A, keep today's wording and name the enum case as the exception.
2. **What stands in front without withholding.** The bullet *The gap* lists "the opening brace of the list or a `using` directive". The cause its members share is: a token that belongs to no other member of the list. The list leaves out the `;` of a file-scoped namespace, an extern alias directive, and the `]` of a file's attribute list. Recommendation: state the cause and give the tokens as examples. Outputs are the same.
3. **A top-level statement is a sibling.** SHARED-FIX-020 does not say it; RH5110-006 does for the file's list. Recommendation: one clause.
4. **Local functions and accessors.** "The list is complete" in section 2 of the change doc names assembly, module, and accessor lists, but RH5513 and RH5527 also place the lists of a local function. Recommendation: name local functions and accessors among the neighbours that stay, in section 6 and in the bullet *The fixes*.
5. **RH2001-007 still says the opposite.** It states that "a comment behind its last token do[es] not withhold the fix", apart from SHARED-FIX-017. RH5111-005, RH5113-005, and SHARED-ATTR-032 got a pointer for the same kind of sentence. SHARED-FIX-020 overrides it in general terms, so nothing visible depends on it. Recommendation: add the same pointer there.
6. **RH5110-006** says that where a declaration shares its line with no other member of its list, "the fix keeps the declaration on its line". Behind such a comment there is now no fix. Recommendation: the same pointer.

## Issue goals

- *Required output: the formatter breaks in front of the member* — drop. FMT-UNSUP-026 refuses the file; the maintainer decided it.
- *One shared decision serves the formatter rewriter and the fix helper* — drop. The formatter never sees the shape, so the rewriter's gap test decides nothing about it.
- *The specs state the comment-gap case once* — keep; SHARED-FIX-020 does it.
- *Tests cover the comment in front of and behind a member* — keep, for the code fixes instead of the formatter.
- The issue comment that proposes to separate the member and offer RH3209 and RH3210 — superseded by answer 2A.

Dropping the first two changes no visible output. The purpose is met, so `Closes` fits.

## Architecture findings

_None._ The check reads trivia that is there and predicts no phase. One predicate decides it, and the change removes the second statement of the rule (SHARED-GETONLY-008). The risk that remains is FC-016: 14 sites have to ask it, so the tests need at least one withheld case for each.

## Follow-up candidates

_None._
