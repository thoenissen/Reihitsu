Role: skeptic
Commit: d534681
Verdict: #1773: proceed (spec wording must decide the parameter-list and modifier fixes); #1443: output question (rare shapes, the lead's: the brace column, and the brace on a line the fix does not edit)

No intended fix, suspected cause, or hoped-for verdict was in my prompt. Production code is unchanged between e9b2395 and d534681 (`git diff --stat`: only `sdd/` files), so every measurement below is `main`'s behavior. Every fixture ran through `scripts/apply-fix.sh <ID> <dir>` (or `--diagnostics-only`) under LF and CRLF; both arms gave the same result in every case, and only the LF arm is quoted. Fixtures were in `/tmp/sk/` and have been deleted.

## thoenissen/Reihitsu#1773

### Premise

Real as a spec gap. No output is in question: today's code gives option A everywhere I measured, as the spec author found. A caller reaches the case: any code fix on a member that shares its line. The issue is wrong on two points:

- It says the reading "was never decided". Round 9, item 10 (thoenissen/Reihitsu#1363 Q2, "all recommendations accepted", tracked in thoenissen/Reihitsu#1394) already decided it for renames and token rewrites.
- Its *Affected* list counts RH5113 as a fix that "changes only a gap or a token". RH5113 calls `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` and separates today. Existing tests pin that: `RH5113…AnalyzerTests.VerifyFixGivesADeclarationThatSharesItsLineWithAMemberInFrontALineOfItsOwn` and `VerifyFixSeparatesADeclarationFromAMemberInFrontAcrossAComment`.

I checked the caller list in `01-spec-author.md` with `rg FormatMemberOnLinesOfItsOwnAsync src` and the three base classes. It is complete: RH2001, RH3202, RH3203, RH3205–RH3208 (RH3208 through the base, on a non-member), RH3209, RH3210, RH5110, RH5111 (property), RH5113, RH5401, RH5404, RH5408, RH5412–RH5419.

**The spec text does not decide the boundary it is meant to state.** The new sub-bullet *A fix that lays out the member* defines it by cause. Under that definition, a fix lays out the member when it "formats that declaration, moves a token of it onto another line, or replaces it", and the code it changes is "the declaration's own — the body and the braces…, the expression body, the semicolon, the constraint clauses, or an initializer the declaration holds itself, such as a property's". Two groups of fixes move a token of the declaration onto another line and still keep the shared line today. Read literally, the cause text puts them on the separating side:

| Fix | Input (in `class C⏎{⏎ … ⏎`) | Today |
|---|---|---|
| RH5105 | `    int _a; void M⏎        (int x) { } }` | `    int _a; void M(int x) { } }` (kept) |
| RH5106 | `    int _a; void M(int x,⏎                   int y⏎        ) { } }` | `…int y) { } }` (kept) |
| RH5107 | `    int _a; void M(int x⏎        , int y) { } }` | `    int _a; void M(int x,⏎                   int y) { } }` (kept) |
| RH5109 | `    int _a; void M(int x,⏎        int y, int z) { } }` | `…int y,⏎                   int z) { } }` (kept) |
| RH7105 | `    int _a; static⏎    public void M() { } }` | `    int _a; public static void M() { } }` (kept; `public` and the rest of the declaration are joined onto line 1) |

Constraint clauses and the parameter list are both direct children of `MethodDeclarationSyntax`, so "a node nested in the declaration" does not tell them apart. The text only decides these fixes if the enumeration of "the declaration's own" parts is read as complete, and the text does not say it is. Under the literal reading, these fixes would have to separate `_a` and move the brace. That would contradict decision row 1 ("complete list") and the change doc's "This is what the code does on `main`". See *Internal choices*.

### Mechanism and candidates

_N/A._ This is a spec clarification, not a bug.

### Breaking inputs

FC-003 (both sides of the boundary) and FC-016 (sibling fixes). These candidates pin the boundary. Coverage was checked with `rg` over `tests/Reihitsu.Analyzer.Test`:

- Spacing fix, member behind, and brace behind: RH6024 `int _a = 1+2; int _b;` and `int _c = 3+4; }`. This is the spec example. No existing test found.
- RH5111 on a field declarator with a field behind (`private int _b =⏎ 1; private int _a;`) and with a field in front. No existing test found.
- RH5111 on an enum member with a member in front: pinned by `RH5111…LaterLineTests.VerifyEnumMemberBehindAnotherEnumMemberAndSeveralSpacesKeepsTheWrappedOperatorUnderTheValue`.
- RH5111 on a property, both sides: pinned by `RH5111…AnalyzerTests.VerifyFixGivesAPropertyThatSharesItsLineWithAFieldInFrontALineOfItsOwn` and `…BehindItALineOfItsOwn`.
- The parameter-list boundary: RH5105 or RH5107 on a method behind `int _a;` (table above). This is the keep side next to RH5110, which separates. No existing test found with a shared member.
- RH4106 rename, `private int Value; private int _b;`. No existing test found.

The issue's *Done when* asks for "each affected fix", with an open list. See *Issue goals*.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| SHARED-FIX-007 text | must change (wording only) |
| Code fixes (all) | must stay: no output change |
| Analyzers | not involved |
| Formatter phases, `ReihitsuFormatter` entry points | not involved |
| `Reihitsu.Core` | not involved |
| Rule pages | not involved |
| Tests | characterization tests for the keep side; see *Breaking inputs* |

### Refuse option

This issue asks for no rewrite, so withholding or leaving as written does not apply. The simplest option is no new mechanism at all: state the rule by the list of fixes, and keep the cause as the `Why`. That is what row 1 decided. Declaring a shape unsupported is not an option; the reason is given under #1443.

### Output questions

_None._ Row 1 decided A as a rare shape. I confirmed there is no corpus hit: an `awk` scan of this repository's `src/` and a shallow clone of `thoenissen/Scruffy` found no line that closes an outer scope behind code (`}` count above `{` count on a line that does not start with a brace). A changes no output.

### Internal choices

- **Make the boundary decidable.** Two ways, with the same output:
  - (a) State that the enumeration of the declaration's own parts is complete, and name the rest as not laying out the member: the attribute lists, modifiers, return type, explicit interface specifier, name, type parameter list, parameter list, and base list. RH5105–RH5109 and RH7105/RH7106 then fall on the keep side.
  - (b) Make the list of fixes normative and complete, and keep the cause as the `Why`.

  I recommend (b). Row 1 decided "the complete list". The cause sentence was fitted to that list: the constraint clauses count as the declaration's own only because RH5110 calls the helper. A list cannot drift from the code without a test noticing; a cause text can. Either way, the parameter-list and modifier fixes must not end up on the separating side.

### Issue goals

- *"The maintainer's answer is written into SHARED-FIX-007"*: changed to the lead's rare-shape decision (row 1). No visible output changes.
- *"Each affected fix has a test … under LF and CRLF"*: change this to one test per keep-side mechanism, not per fix. The issue's list is open ("and the like") and includes RH5113, which is on the other side. The mechanisms are: a spacing fix (RH6024; RH6023 and RH6002 work the same way), a declarator (RH5111 field), an enum member (already pinned), a parameter-list fix (RH5105), and a rename (RH4106). No visible output changes.

### Architecture findings

None.

### Follow-up candidates

- thoenissen/Reihitsu#1394 (open) holds item 10 ("P14b applies only to fixes that lay out the member") together with item 12 (disabled-text line endings). This run delivers item 10. The PR should say so (`Refs #1394`), and the issue manager should comment there that only item 12 remains. This is a process item; the follow-up filter does not apply.

## thoenissen/Reihitsu#1443

### Premise

Real, reached by the RH5417 code fix on `void M() { } }`. Today's output (`fileNs.cs`, `top.cs`, and the spec author's fixtures) is `    void M()⏎    {⏎    } }`.

The maintainer decided the issue's main case: round 9, item 11 (a), on thoenissen/Reihitsu#1363 Q3, "all recommendations accepted".

There is further evidence that the leftover shape is a defect: a layout rule reports it. `scripts/apply-fix.sh --diagnostics-only RH5404` on RH5417's result

```csharp
class C
{
    void M()
    {
    } }
```

gives `a.cs(1,7)-(1,8): RH5404: Element must not be on a single line` (RH5404-001: a type whose closing brace shares its line with the body's code). The same holds for an extension block: `(3,5)` and `(1,14)` on `static class E { extension(int x) { … } } }`. RH5404 does not report a namespace.

Two consequences:

- **The input class is rare by definition.** The input `void M() { } }` already violates RH5404 for a type or extension block (`sdd/policy.md`, *Code-fix coverage*). My measurement: RH6024's input `int _a = 1 + 2; }` gives the same RH5404 diagnostic on `C`.
- **Today the user reaches the brace's own line in two steps.** RH5404's fix on `C` moves the brace (`class C⏎{⏎    class D⏎    {⏎        int _x;⏎    } }` → `    }⏎}`). Measured: RH5404 on `class C⏎{⏎    class D { int _x; } }` took 2 iterations to `    }⏎}`. A namespace brace is moved only by formatting the document.

**The brace moves even where the fix does not edit the brace's line.** The issue and the item-11 decision say "a brace that shares a line the fix edits". The draft says "exactly where a member behind would", with no edit condition. Today the member rule separates a member on a line the fix never touches:

```text
scripts/apply-fix.sh RH5110 — input:
class C
{
    void M<T>() where T : class
    {
    } int _x;
}
result: "    }⏎    int _x;"  (separated; the fix edits only the `where` line)
```

So under the draft, the RH5110 fix on `class D<T> where T : class⏎    {⏎    } }` (in `namespace N`) moves the namespace's `}`, which stands on a line the fix does not edit. Today the result is `    } }`. Row 2 covers this ("under every condition"), but the change doc shows no such example. See *Output questions*, 2.

**Today the fix already moves the brace in one case.** RH5113 on `    int _b⏎        ; }` gives `    int _b; }`: the brace leaves its own line and joins the member's first line. Under the draft it ends on a line of its own (`int _b;⏎}`). Before and after the fix, the brace shares its line with the member's last token, so "after the fix" gives the same answer as "before" in every case I measured (RH5113, RH3209 `} }` → `int P => 1; }`, RH5417).

### Mechanism and candidates

_N/A._ This is a behavior change. Where the candidates come from:

- the callers of `FormatMemberOnLinesOfItsOwnAsync`, listed under #1773;
- the owners of the brace. Every `MemberDeclarationSyntax` whose members hold the changed member and that ends in `}`: `ClassDeclarationSyntax`, `StructDeclarationSyntax`, `InterfaceDeclarationSyntax`, `RecordDeclarationSyntax` (class and struct), the union declaration (RH5418), `ExtensionBlockDeclarationSyntax`, and `NamespaceDeclarationSyntax`;
- owners with no brace: `FileScopedNamespaceDeclarationSyntax` and `CompilationUnitSyntax`;
- `EnumDeclarationSyntax`, whose members are not under the rule.

### Breaking inputs

Failure classes that reach the change: FC-003, FC-004, FC-007, FC-008, FC-016, FC-017, FC-019, FC-021, FC-026 (`} } }`, several identical tokens on one line, re-resolved after an earlier edit), FC-027, FC-030, FC-033, FC-040.

Matrices that apply: *Trivia in a gap*, *Parents of the handled node*, *Picking the last element*, *Documentation-comment ownership* (`/** */` in the gap), and *Tab width* (the copied whitespace). Each cell is checked under LF and CRLF with a second iteration. "Today" is measured; "draft" is what SHARED-FIX-007 as written gives.

| # | Cell | Input (behind `class C⏎{⏎` unless stated) | Today | Draft | Existing test |
|---|---|---|---|---|---|
| 1 | Type, Allman | `    void M() { } }` | `    } }` | `    }⏎}` | none found (spec example) |
| 2 | Member in front | `    int _a; void M() { } }` | `    int _a;⏎    void M()⏎    {⏎    } }` | brace to col 0 | none found (spec example) |
| 3 | Accessor list (RH5417 on a property) | `    int P { get { return 1; } } }` | `…    } }` | brace own line | none found |
| 4 | Namespace behind type (RH5404) | `namespace N⏎{⏎    class D { int _x; } }` | `    } }` | `    }⏎}` | none found (change-doc example) |
| 5 | Type behind nested type (RH5404, list of a class) | `    class D { int _x; } }` | 2 iterations to `    }⏎}` (the second is RH5404 on `C`) | 1 iteration | none found |
| 6 | Several braces, FC-026 | `namespace N⏎{⏎    class C⏎    {⏎        void M() { } } }` | `        } } }` | three lines | none found (spec example) |
| 7 | Extension block | `static class E⏎{⏎    extension(int x)⏎    {⏎        public void M() { } } }` | `        } } }` | `        }⏎    }⏎}` | none found |
| 8 | `};` behind | `    void M() { } };` | `    } };` | `    }⏎};` | none found |
| 9 | `/* c */` in the gap | `    void M() { } /* c */ }` | `    } /* c */ }` | `    } /* c */⏎}` | none found (spec example) |
| 10 | `// c` behind the brace | `    void M() { } } // c` | `    } } // c` | `    }⏎} // c` | none found |
| 11 | `/** c */` in the gap, both documentation modes (FC-040) | `    void M() { } /** c */ }` | not measured | parsed mode: `/** c */` goes with `}` to the next line; unparsed mode: stays behind `M`'s `}` | none found |
| 12 | Multi-line comment gap (FC-003 boundary) | `    void M() { } /* a⏎    b */ }`; RH3209 `    int P { get { return 1; } } /* a⏎    b */ }` | brace stays; RH3209 offered (`int P => 1; /* a⏎    b */ }`) | not decided (inherits *Sharing a line*'s "unspecified") | none found |
| 13 | Chain starts on the header (type on one line) | `class C { void M() { } }` | stays | stays | `RH5417…FixLeavesTheMemberInFrontOnTheLineOfAMemberOfATypeWrittenOnOneLine` |
| 14 | Brace behind another member | `    void M() { } int _x; }` | `int _x; }` below `M` | stays | none found (spec example) |
| 15 | Changed member first of three on the line (*Picking the last element*) | `    void K() { } void M() { } int _x; }` | not measured | brace behind `_x` stays | none found |
| 16 | Chain starts on a comment tail | `    /* a⏎    b */ void M() { } }` | not measured | stays | none found |
| 17 | Tab in the copied whitespace | `class C⏎\t{⏎\tvoid M() { } }` (tab bytes) | `\tvoid M()⏎ {⏎ } }` (the body's braces at one space, per the tab bullet) | `\t}` | none found |
| 18 | Untouched last line (RH5110) | `namespace N⏎{⏎    class D<T> where T : class⏎    {⏎    } }` | `    } }` | `    }⏎}` | none found |
| 19 | Brace joined by the fix (RH5113) | `    int _a;⏎    int _b⏎        ; }` | `    int _b; }` | `    int _b;⏎}` | none found |
| 20 | Fix All, two members on the line (FC-008, SHARED-FIX-002) | `    void M() { } void N() { } }` | sequential: `…    } }` behind `N` | Fix All equals every order of single fixes | none found |
| 21 | Fix All across nesting | `class C⏎{⏎    class D⏎    {⏎        void N() { } } void P() { } }` | not measured | both orders give `D`'s `}` at col 4, `P` on its own lines at col 4, `C`'s `}` at col 0 (traced from the text, not run) | none found |
| 22 | K&R head on one line | `class C {⏎    void M() { } }` | `    } }` | `}` col 0 | none found (spec example) |
| 23 | K&R head over two lines | `class C : System.IDisposable,⏎    System.ICloneable {⏎    public void Dispose() { } }` | `    } }` | `}` at **col 4**, reported by RH5204 | none found |
| 24 | Top-level statements file; file-scoped namespace | `System.Console.WriteLine();⏎⏎class C⏎{⏎    void M() { } }`; `namespace N;⏎⏎class C …` | `    } }` | `}` col 0 | none found |
| 25 | Result re-analysis (FC-007) | outputs of rows 1, 4, 5, 7, 23 | RH5404 reports `C` / `E` on today's results | RH5404 and RH5204 must not report the fix's result | none found |
| 26 | Representative per caller path (FC-016) | RH3202 (direct; spec author measured `int M() => 1; }` → `    } }`), RH3205 (expression-body base; not measured), RH3209 (get-only base, `int P { get { return 1; } } }` → today `int P => 1; }`), RH5412 (empty-type base, `class D { } }` → today `class D; }`), RH2001 (replaced declaration, `private int P { get; set; } }` → today `private int _p; }`), RH5111 property, RH5113 (row 19), RH5404 (row 4) | `… }` on the member's line | brace own line | none found |

Measured row 23, which fails the draft. RH5204 runs on the output the draft gives:

```text
scripts/apply-fix.sh --diagnostics-only RH5204, fixture predicted.cs:
class C : System.IDisposable,
    System.ICloneable {
    public void Dispose()
    {
    }
    public object Clone()
    {
        return null;
    }
    }
→ predicted.cs(10,5)-(10,6): RH5204: Indentation must use 4 spaces per scope level
```

With the brace at column 0, there is no diagnostic. On today's `} }` result for the same type, RH5404's fix puts the brace at column 0. `scripts/format.sh` also puts it at column 0, with the opening brace on its own line.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Shared-line helper in `Reihitsu.Analyzer.CodeFixes` (the callers' common path) | must change |
| The callers listed under #1773 | output changes as SHARED-FIX-007 states; their own code must stay |
| Attribute-placement fixes (SHARED-ATTR-026), RH7101 (RH7101-004) | must stay (the spec excepts them) |
| Ordering fixes (RH7102, RH7103, RH7109, …) | not involved: `ordering-move-safety.md` withholds a move when a declaration shares a line with a brace of the type |
| Fix All | must stay correct (row 20, row 21) |
| Analyzers (RH5404, RH5204) | must stay; used as checks of the result |
| Formatter phases, `ReihitsuFormatter` entry points | not involved |
| `Reihitsu.Core` | not involved |
| Rule page `RH5417.md` | not involved (spec author's decision; rare shape) |

### Refuse option

- **Leave the brace as written (today).** Costs no production lines. For a type or extension block, the input is already reported by RH5404, and RH5404's fix then moves the brace. That is a second step, and it also lays out the type's other body lines: measured, RH5404 on `int _a = 1+2;  int _b;` … `    } }` also separated `_a` and `_b`. A namespace brace is left to formatting the document. The class is rare (no corpus hit; the input violates RH5404). Refusing would go against the maintainer's round-9 item-11 decision, so it is not the lead's to take without asking. I do not recommend it.
- **Narrower: move only the list's own brace, not the chain outward (row 6).** Removes the outward loop, which only rarer shapes need: several closing braces on one line. The outer type's brace left behind is then reported by RH5404, and its fix moves it. A namespace's brace is left to formatting. Row 3 decided the chain. This option only saves a loop, so I leave it to the lead.
- **Declaring a shape unsupported is not an option**, for this issue or for #1773. The shape is "a member's last token, or the list's closing brace, sharing a line with the next member's first token or the brace". It spans the boundary of the node these fixes format: they pass the member (`FormatNodeInDocumentAsync(document, member)`), and the brace or the next member stands outside it. The precheck checks only the input it receives (FMT-UNSUP-003). A declaration would therefore withhold none of the fixes and delete none of the shared-line code. A shape that deletes nothing is not declared (`sdd/policy.md`, *Special cases do not grow the source*). It would also make the CLI refuse whole files that the formatter formats correctly today.
- **Existing helper:** `BlankLineCodeFixUtilities.TryGetMemberColumn` in `Reihitsu.Analyzer.CodeFixes`, not in Core. It already computes the column a member of a list is separated with, and the owner of the brace is itself such a member. It is relevant to question 1 below. Nothing in `src/Reihitsu.Core` decides a closing brace's column.

### Output questions

Both are rare shapes. No corpus hit: `rg -U` and `awk` over `src/` and Scruffy found no K&R type head at all, and no line that closes an outer scope behind code. Neither damages user code. Per `maintainer.md`, *Rare shapes are the lead's*, the lead decides them and lists them under `Review notes`.

**1 · Code fixes · the column of the moved closing brace of a type whose opening brace stands on a wrapped header line** (revisits row 3)

Row 3 rests on two facts that do not hold:

- "That is the type's column in Allman and in K&R layout alike". It is not, for a K&R head over two lines.
- "a shape the layout rules report". RH5404 states that it does not report an opening brace on the header line (`RH5404.md`, non-goals), and RH5404 gave `no-diagnostic` on `kr/a.cs` and `kr/b.cs`.

Input (RH5417):

```csharp
class C : System.IDisposable,
    System.ICloneable {
    public void Dispose() { } }
```

Before (`main`):

```csharp
class C : System.IDisposable,
    System.ICloneable {
    public void Dispose()
    {
    } }
```

After, A (recommended): the brace starts with the whitespace of the line on which the list's owner (the type, extension block, or namespace) starts.

```csharp
class C : System.IDisposable,
    System.ICloneable {
    public void Dispose()
    {
    }
}
```

After, B (the draft): the whitespace of the line on which the opening brace stands.

```csharp
class C : System.IDisposable,
    System.ICloneable {
    public void Dispose()
    {
    }
    }
```

Why A: B's brace is reported by RH5204 and differs from where RH5404's fix and formatting put it. A gives the same output as B in Allman, in K&R with a one-line head, and with a `where` line (both sides of the boundary: rows 1, 22, 23). A also matches the issue's own goal, "at the type's column".

The neighbouring cell is an Allman opening brace indented away from the type (`class C⏎  {`): A gives column 0, B column 2.

**2 · Code fixes · the closing brace on a line the fix does not edit** (row 2 covers it; listed so the change doc and `Review notes` show it)

Input (RH5110):

```csharp
namespace N
{
    class D<T> where T : class
    {
    } }
```

Before (`main`):

```csharp
namespace N
{
    class D<T>
        where T : class
    {
    } }
```

After, A (recommended, the draft): as the member rule does on an untouched line (the RH5110 measurement above).

```csharp
namespace N
{
    class D<T>
        where T : class
    {
    }
}
```

After, B (the item-11 wording, "a line the fix edits"): as Before.

Why A: the brace follows the member rule, which already separates `int _x` on that same untouched line today. Two conditions would split one rule. The other side of the boundary is row 1, where the fix edits the line and both options move the brace.

### Internal choices

- **Row 12, the multi-line comment gap.** Leave it unspecified, as *Sharing a line* does for members, or state "the brace stays" (today's output, RH3209 offered). I recommend stating that it stays. It gives the test implementer the other side of the *on one line* boundary (FC-003). Nothing visible differs from today. SHARED-GETONLY-008 withholds RH3209 and RH3210 only for a member across such a gap, not for a brace. If it should also apply to the brace, that would be a visible change I do not recommend.
- **Change doc, *Visible output changes*.** Add an RH5113 example (row 19: today the fix moves the brace up onto the member's line) and the RH5110 example (question 2). Without them, every example is RH5417, RH3202, or RH5404, and the two cases where the brace's line differs from the edited line are missing.
- **The `Why` sentence of SHARED-FIX-007 and the change doc's "as formatting the document puts it" / "a shape the layout rules report".** Correct them to whichever column the lead chooses in question 1.

### Issue goals

- *"at the type's column"*: the draft departs from this goal with the opening-brace line. It is visible only in rare shapes (question 1). I recommend keeping the goal (option A).
- *"When the fix edits a line that the containing type's closing brace shares"*: widened by row 2 to every line the member rule separates on (question 2), to namespaces and extension blocks, and to the chain outward (row 3). Each is visible only in rare shapes and is already decided by the lead. The PR should state the widening.
- *"the RH5417 spec states the case"*: done in the draft. Keep.

### Architecture findings

None new. The brace's column is decided by copying whitespace from the text: the fix decides a line break and a column outside the node it formats. This is the existing mechanism of *Where the separated code starts*, which the maintainer decided. It is no node-level entry point predicting a phase (question 10), and its owner is SHARED-FIX-007.

The same decision has a second owner: RH5404's fix, which lays the type out through the formatter. Row 23 shows the two disagree under the draft's column source (col 4 against col 0). The cell is rare. The narrow repair is the column source in question 1, A, which adds no mechanism.

### Follow-up candidates

None.

## Whole run

- No repository file other than this handover was changed. Fixtures (`/tmp/sk/`) and the Scruffy clone (`/tmp/corpus/`) were deleted.
- Existing tests that pin a `} }` result: `RH5417…FixLeavesTheMemberInFrontOnTheLineOfAMemberOfATypeWrittenOnOneLine` and `RH3202…ChainedMemberTests.FixLeavesAMethodWhoseChainStartsOnTheConstraintClauseOfTheContainingType`. Both are cases where the chain starts on a type header, and both stay correct under the draft. I found no existing test that pins a `} }` result that the change would move.
