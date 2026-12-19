Role: skeptic
Commit: 92c0a62
Verdict: proceed

The prompt carried no intended fix and no hoped-for verdict. `02-spec-author.md` names the code change it tried in a scratch copy (`/tmp/a2063`). I treated that as a probe of what the spec requires, not as the fix. `diff -r -x bin -x obj src /tmp/a2063/src` shows that the copy differs from the branch only in the two `InteriorContainsCommentOrDirective(attributeList)` conditions (the line-break placement and the placement fix base). Every *after* result below comes from that copy, and I judged it against the requirement text, not the other way round (FC-035). *Today* means the branch at 92c0a62. All fixtures are in `/tmp/sk2063/`.

## Premise

Real. A caller reaches it: whole-document formatting through the CLI, and the 15 placement fixes and the formatter-based fixes in the IDE. On today's branch, `scripts/format.sh` keeps such a list on the line of the token behind it for every owner I tried (fixture `p2/Owners.cs`: type, record, interface, struct, delegate, constructor, destructor, operator, event with accessors, an `add` accessor, indexer, `return:` list, local function, extension-block member, enum member). It also keeps it on its own line in front of a parameter, a type parameter, and an extension parameter. The placement rules then report that output with no fix (the lead's intake check; `scripts/apply-fix.sh RH5501 /tmp/sk2063/pc` today: `no-fix-offered`). The maintainer answered A, with C as the fallback if A turns out costly (`00-lead.md`). The chat note the lead received says the same.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

Dispatch for the candidates: `AttributeTargetUtilities.GetAttributeLists` (`CompilationUnitSyntax`, `MemberDeclarationSyntax`, `AccessorDeclarationSyntax`, `LocalFunctionStatementSyntax`, `LambdaExpressionSyntax`, `ParameterSyntax`, `TypeParameterSyntax`). The placement mode comes from `AttributeTargetFormattingShared.ResolvePlacementMode`. The placement fix base is `TargetAttributePlacementCodeFixProviderBase.TryGetFixableAttributeList`.

## Breaking inputs

Failure classes that reach the change: FC-001 (the removed interior guard leaves only the gap guard behind `]`), FC-004/005/019/020/021 (matrix *Trivia in a gap*, on the gap behind `]`, combined with trivia between the brackets), FC-007/FC-008 (fix convergence, Fix All over several lists), FC-010 (second pass, CRLF), FC-013 (formatter output against the placement rules), FC-016/FC-027 (every owner, from the dispatch above), FC-028 (formatter-based fixes), FC-031 (comments and summaries that describe the removed skip), FC-035 (expected values in the spec came from the scratch copy), FC-038 (no phase may produce an FMT-UNSUP shape), and FC-040 (`///` and `/** */` between the brackets). The matrices that apply are *Trivia in a gap*, *Parents of the handled node*, and *Documentation-comment ownership*.

Every *after* below was stable on a second `format.sh` pass and identical under CRLF (`crlf/`, compared after stripping `\r`). `apply-fix.sh --diagnostics-only` for RH5505–RH5530 reported nothing on the formatted `p1`, `p2`, `p3`, and `p4b` outputs.

### Finding 1: file attribute list behind a file attribute list (compilation-unit owner). The spec and change doc do not name it.

`pc/Asm.cs` (compiles):
```csharp
using System;

[assembly: A /* c */] [assembly: B]
[module: A /* c */] [module: B]

[AttributeUsage(AttributeTargets.All)]
class A : Attribute;

[AttributeUsage(AttributeTargets.All)]
class B : Attribute;
```
- Today, `format.sh` keeps both lines as written. `apply-fix.sh --diagnostics-only RH5501` on that output gives `Asm.cs(3,1)-(3,22): RH5501`, and `apply-fix.sh RH5501` / `RH5503` give `no-fix-offered`.
- After the change, `format.sh` gives `[assembly: A /* c */]⏎[assembly: B]⏎[module: A /* c */]⏎[module: B]`, and RH5501 and RH5503 give `fixed (1 action(s), 1 iteration(s))` with the same split.
- FMT-BREAK-064 (unchanged, no comment exception) already requires `[assembly: B]` to start its own line behind the `]` of a file attribute list. So today's output is a deviation from an unchanged requirement, and this run corrects it. Nothing visible is in question. `MemberLineStartRewriter.FollowsHeaderSemicolon` handles only `;`-preceded elements, so the attribute placement rewriter decides this gap.
- FMT-BREAK-069 lists its owners without the compilation unit. The change doc's *Visible output changes* do not show this formatter change, and spec author 02 checked only `[assembly: A /* c */] class C`. Existing test: none found. The RH5501 and RH5503 `VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent` tests cover only a list followed by a class.

### Finding 2: a type-parameter list keeps its wrap behind a joined list. This is correct, but worth pinning.

`pd/Tp.cs` (compiles):
```csharp
class D<[A /* c */]
    T,
    U>
{
    int this[[A /* c */]
        int a, int b] => a;

    void M<[A /* c */]
        V, W>()
    {
    }
}

class E<[A]
    T,
    U>
{
}
```
After: `class D<[A /* c */] T,⏎        U>`, `int this[[A /* c */] int a, int b] => a;`, `void M<[A /* c */] V, W>()`, and `class E<[A] T, U>;`. The `T` joins onto the `]` line (FMT-BREAK-069). `U` stays on its line because the angle-bracket list's collapse refuses an interior comment (`LineBreakListRewriter.CanSafelyCollapseInteriorList`), whereas `E` without the comment collapses. Today: `D<[A /* c */]⏎        T,⏎        U>`. Both layouts are stable. Existing test: `TypeParameterAttributeArgumentChainJoinTests` (around line 350) has an interior comment with `] T` already on one line, so it does not flip. Otherwise none found.

### Other candidate inputs, each with its observed result

Owners, from `p2/Owners.cs`, `pa/Top.cs`, `pb/More.cs`, `q6/F2.cs`. The input puts each list on the line of what follows it, or a parameter list on its own line. After: every declaration's list starts its own line. That covers a type, record, interface, struct, enum member, delegate, constructor, destructor, operator, conversion-operator parameter (joined), event with accessors, `add` accessor, indexer, `return: A /* c */` list, local function in a method and at top level, and extension-block member. The parameter, type-parameter, record `property:`-target parameter, record-struct parameter, and `extension(...)` parameter lists are joined onto the line of what follows (`record R([property: A /* c */] int X, [A /* d */] int Y);`). Existing tests: the 15 `VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent` (fix side) only. Formatter side: none found.

Field and event field:
- `[A /* c */] int _a;` and `[A /* c */] event Action E;`: today and after alike, the file is refused by FMT-UNSUP-004 (`format.sh` on `p5/Fields.cs`: `Skipped 1 file(s) with unsupported syntax`).
- A field with only a directive between its brackets (`[A⏎#if DEBUG⏎, Obsolete⏎#endif⏎] int _b;`) is placed (`]⏎int _b;`).
- The RH5517 fix on `[A /* c */] int _a;` is now offered (`fixed`). The CLI still refuses that file, so the change doc's "the placement rules report nothing on [the formatted output]" does not hold for a field or an event field with a comment. That is the unsupported contract, not FC-013.
- Existing test: none found.

Accessor: `public int Value { [A /* c */] get; set; }` (the issue's input) becomes `{⏎[A /* c */]⏎get;⏎set;⏎}` (`q6/F2.cs`). This is FMT-BREAK-024 together with FMT-BREAK-069. It is also P11: the input is analyzer-clean (SHARED-ATTR-006), and the formatter lays it out because a comment sits inside the accessor list. Existing test: none found.

Where the trivia sits between the brackets (`pb/More.cs`, `p3/Doc.cs`, change doc example 2):
- behind `[`: `[/* c */ A] void M3()` becomes `[/* c */A]⏎void M3()`. The lost space is pre-existing and already recorded as a register candidate.
- behind the target colon: `[return: /* c */ A] int M1()` becomes `[return: /* c */ A]⏎int M1()`. This one is not named in FMT-BREAK-069's position list ("behind the `[`, in front of the `]`, between two attributes, inside an argument list"). By the cause sentence ("between two tokens of the list") it is covered.
- `///` in front of `]`: `[A /// c⏎] void M1()` becomes `[A /// c⏎     ]⏎    void M1()`.
- `/** */`: `[A /** c */] void M2()` becomes `[A /** c */]⏎void M2()`, and `void M3([A /** c */]⏎int a)` becomes `void M3([A /** c */] int a)`. The documentation comment stays inside the brackets in every case (FC-040 cell, parsed mode).
- Existing tests: `TrailingDocumentationCommentPreservationTests.PreservesDocumentationInsideAttributeList` and `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace` have `[X /** why */]` already on its own line, so they do not flip. Otherwise none found.

Directives between the brackets (`p4b/Dir.cs`, compiles):
```csharp
    [A
#pragma warning disable CS0618
    ] void M2()
    {
    }
#pragma warning restore CS0618

    void M3([A
#if DEBUG
        , B
#endif
        ]
        int a)
    {
    }

    [A
#if false
    , B
#endif
    ] [B] void M4()
    {
    }

    [A
#if !DEBUG
    ] void M5()
    {
    }
#else
    ] void M6()
    {
    }
#endif
```
After: `M2`, `M4` (both lists), and `M5` start their own lines. `M3` becomes `] int a)`. `M6`, in disabled text, stays as written. Only the active configuration's list is placed, and no `#if` is modelled (FC-044).

Boundaries:
- When the branch that holds the comma is active (`[A⏎#if DEBUG⏎] void M1() { }⏎#else⏎, B] void M1() { }⏎#endif`), the file is refused by FMT-UNSUP-009 today and after alike. The spec's examples `[A⏎#if DEBUG⏎, B⏎#endif⏎]` are placed only because the CLI and the test harness define no `DEBUG`. Under a definition they hold an active comma behind a directive and are refused.
- `#region` between the brackets is refused by FMT-UNSUP-023 (`pb` before I removed `M4`).
- Existing test: `AttributeListStructuralFinalOutputTests` around line 237 has `#if DEBUG` inside a list that already sits on its own line. Otherwise none found.

Gap behind `]` combined with an interior comment (*Trivia in a gap*), from `p1/Gap.cs` (compiles):
```csharp
    [A /* c */] /* d */ void M1() { }
    void M2([A /* c */] /* d */
        int a) { }
    void M3([A /* c */] // d
        int a) { }
    [A /* c */][B] void M4() { }
    [A][B /* c */] void M5() { }
    [A /* c */] [B /* d */] void M6() { }
    void M7([A /* c */]
#if DEBUG
        int a)
#else
        long a)
#endif
    { }
    [A /* c */] void M8() { } [A /* d */] void M9() { }
```
(The bodies are shortened here; the file has them on separate lines except in `M8` and `M9`.) After:
- `M1` becomes `[A /* c */] /* d */⏎void M1()`.
- `M2`, `M3`, and `M7` keep the line break behind the trivia (no join across it).
- `M4`–`M6` put every list on its own line.
- `M8` and `M9` each get their list on its own line, with no blank line between them. Today `[A] void M8() { } [A] void M9() { }` behaves the same, so that is pre-existing.

The gap cell `/** d */` behind `]` (`[A /* c */] /** d */ void M2()`) becomes `[A /* c */]⏎⏎    /** d */ void M2()` today and after alike. The documentation phase relocates it, and this change does not cause it.

Existing tests: none found for interior plus gap trivia together.

Placement fixes (`apply-fix.sh` on `fixin/` = `Gap.cs`, `Owners.cs`, `Doc.cs`, `Dir.cs`, `Fields.cs`; LF and CRLF):
- RH5513: `fixed` in every fixture, up to 8 iterations on `Gap.cs`, `0 not-converged`, and the result has the same line layout as the formatter for `M4`–`M9`.
- RH5523: `fixed`; `M2`, `M3`, and `M7` are not reported.
- RH5530, RH5517, RH5505, RH5519, RH5511, RH5525, RH5527, RH5521, RH5507, RH5515: `fixed`.
- The fix keeps the `]` column after a directive or a `//` comment as written. The formatter re-indents it. The interior is not the fix's gap.

Formatter-based fixes (FC-028). `rg` lists every code fix that reaches `ReihitsuFormatter` (directly or through `BlankLineCodeFixUtilities`, `ConstructPartsCodeFixUtilities`, or `ExpressionBodyCodeFixUtilities`).
- Spec author 02 checked RH5401, RH5419, RH5408, and RH5412 (changed), and RH3202, RH3203, RH3208, RH5110, and RH5404 (unchanged).
- I also checked, today and after: RH5105, RH5106, RH5107, and RH5109 give `no-fix-offered` in both on `p8/Par.cs`, because their parameter-list guard (`LeadingAndInteriorContainsCommentOrDirective`) refuses. RH5113 and RH5417 give identical results on `p9/Mem.cs`. RH5108, RH5403, RH2001, and RH5404 do not report there.
- No further fix changes output on these fixtures.

Existing tests that flip: as `02-spec-author.md` lists them. The 15 tagged SHARED-ATTR-011 include `RH5513…VerifyDiagnosticAndCodeFixWithDocumentationCommentInFrontOfList` (around line 793). That one covers a documentation comment in front of `[`, and it does not flip.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase`, attribute placement (`AttributeTargetFormattingRewriter`) | Must change |
| Placement fix base and the 15 placement fixes | Must change (offered for such a list) |
| Placement analyzers (RH5501–RH5530) | Must stay; they report the same spans |
| Fix All (`DocumentOrderFixAllProvider`) | Not involved in code; covered by the multi-list cells |
| List-shape analyzers and fixes, FMT-STRUCT-028/029 split and merge, FMT-BREAK-032 | Must stay; their interior guards stay (SHARED-ATTR-019/020) |
| `MemberLineStartRewriter` (FMT-BREAK-064) | Must stay; the compilation-unit list-behind-list gap belongs to the placement rewriter (finding 1) |
| Formatter-based fixes RH5401, RH5419, RH5408, RH5412–RH5418 | Code stays; output changes through the formatter, so their tests change |
| Precheck / FMT-UNSUP-004, -009, -023 | Must stay; they refuse the field, comma, and region cells today and after alike |
| `Reihitsu.Core` `InteriorContainsCommentOrDirective` | Must stay; other callers |
| Rule pages | Not involved; no RH55xx page states the withheld fix (`rg` over `documentation/rules/RH55*.md`) |
| CLI | Not involved |
| Tests | Must change: the flipped tests, retags, new cells |

## Refuse option

Today's code is the refuse option: the formatter leaves such a list as written and the placement fix is withheld. That leaves `reihitsu-format` output that every placement rule reports and no fix can clear, and finding 1 shows it also misses FMT-BREAK-064. A costs less than refusing. It removes two conditions, and no new check, type, or mechanism is needed. The guard it would remove is the special case.

Declaring the shape unsupported (C) has already been escalated (10), and the maintainer answered A with C as the fallback. Its span runs from a list's `[` through its `]`, inside argument lists too. It would delete:
- the placement skip, which A deletes as well;
- the structural split and merge skips (`AttributeListShapeUtilities` line 102, `AttributeTargetUtilities` line 210);
- the list-shape fix guards (`TargetAttributeListShapeCodeFixProviderBase` lines 87 and 242);
- the placement fix guard.

It would refuse every file with a conditional attribute or a comment between brackets. The class is rare: no `src/` hit by my `rg`, and no Scruffy hit per 01. The fallback condition does not trigger. No other shape the run touches calls for a declaration, and there is no simpler option.

## Output questions

_None._ Finding 1 is decided by FMT-BREAK-064 (unchanged) and by answer A. Finding 2 and the other cells follow answer A's pattern, or are unchanged.

## Internal choices

1. **Compilation-unit lists in the spec (finding 1).** Recommendation: FMT-BREAK-069 names the lists of the compilation unit, or points to FMT-BREAK-064 for them. Add the list-behind-list case to the change doc's *Visible output changes*, as an output brought back to FMT-BREAK-064, and give it a formatter test. The alternative leaves a changed formatter output undocumented.
2. **Fields and event fields with a comment.** Recommendation: one sentence in FMT-BREAK-069 or the change doc saying that FMT-UNSUP-004 refuses such a declaration first. Then "the placement rules report nothing on the formatted output" reads true, and the RH5517 and RH5519 examples are visibly fix-only cases.
3. **The statement SHARED-ATTR-011 retired with it.** The retired requirement also said that a comment in front of the list, such as a documentation comment, does not withhold the fix. SHARED-ATTR-029 names only trivia behind `]`. Recommendation: SHARED-ATTR-029 says that trivia in front of `[` withholds nothing, so `VerifyDiagnosticAndCodeFixWithDocumentationCommentInFrontOfList` keeps a requirement to tag. Otherwise it is retagged to RH5513-004 alone.
4. **The target-colon position.** Recommendation: add `[return: /* c */ A]` to FMT-BREAK-069's list of positions, or keep the cause sentence alone. Either way the output is the same.
5. **The DEBUG-dependent examples.** Recommendation: keep them, and make the tests parse without `DEBUG`, as the harness does today. The alternative is `#if false`, which shows disabled text without depending on a symbol.
6. **The retirement of RH5501-004 and RH5503-004.** It rests on "code that parses". The guard stays in the shared base, so the behavior is unchanged either way. I accept the retirement.

## Issue goals

The issue asks for a decided placement, recommends A, and names RH5530 and the RH55xx family. The maintainer answered A, so I would drop or change no goal. The issue's statement that "on the input RH5530 reports nothing" holds (SHARED-ATTR-006).

## Architecture findings

_None._ The placement rewriter and the placement fixes both decide the gap behind `]`, which SHARED-DIAG-010 defines. The compilation-unit gap has one owner, and finding 1 is a spec gap, not a second owner.

## Follow-up candidates

_None new._ The two candidates already in `00-lead.md` stand: the space lost behind `[/* c */`, which I reproduced as `[/* c */A]`, and the unsplit `[A /* c */, B]`.
