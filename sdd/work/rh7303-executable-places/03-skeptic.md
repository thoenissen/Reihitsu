Role: skeptic
Commit: 79d2267
Verdict: output question

The premise holds and the direction is right. Before the tests: ask question 5 below with the four open ones, complete the rows of questions 1 and 2, and amend the spec for findings F1 to F5.

How the "after" outputs below were obtained: a throwaway clone outside the repository, with SHARED-TYPEREGION-005 to -008 built into `RegionDirectiveUtilities` as the draft words them (open questions as recommended) and its analyzers switched off. It is deleted. It shows what the draft's text gives; expected test values still come from the spec (FC-035). "Main" outputs are from `scripts/apply-fix.sh` in this repository. Every fixture ran under LF and CRLF; the outputs quoted here are read from the LF arms. The clone's test runs are not in `timing.log`.

## Premise

Real, and reached by every host that runs the analyzer and its fix.

- `RegionDirectiveUtilities.IsWithinElementBody` answers yes only for a block, an accessor list, an anonymous function, a local function, or a statement around the directive's token. An equals-value clause, an arrow clause, a parameter list, an attribute, a base list, and the end-of-file token are none of these, so the lead's intake table follows from the code.
- The harm is larger than the issue states: `scripts/apply-fix.sh RH7309` on the change doc's own example 12 ends on `main` with `invalid-result`, so the fix writes code that does not compile.
- On the change doc's examples 1 to 16, the clone gives the stated "after" of RH7303, RH7304, RH7305, RH7309 to RH7311, and RH7401, and RH7110's in change 15 (the RH7305A and RH7308 statements, and the variants described without a block, were not run); the RH7304 and RH7310 fix results of changes 9 and 11 match as well. The exceptions are in F3.
- Existing tests: with the draft's text, 2053 of the 2055 tests of RH71xx, RH73xx, RH74xx, and `*Region*` in the analyzer project pass; the two failures are the two tests `02-spec-author.md` names. One Core test fails that it does not name (F5).
- Corpus: 0 of the region directives in `src` (5048), `tests` (5496), `scripts` (4), and `thoenissen/Scruffy` at `6ec38e3` (3368) lie inside an element, so the self-hosting build stays clean and the shapes are rare.

## Mechanism and candidates

The lane is a behavior change; this section covers the defect F1 only.

**F1 — the RH7309 fix moves region blocks across a region directive whose partner stands elsewhere.** Mechanism: `CanReorderSafely` checks the text between two consecutive blocks for conditional and position-sensitive directives, never for a `#region` or `#endregion`, so a directive of a pair that SHARED-TYPEREGION-006 leaves out stays in place while the blocks move across it. The region then encloses other members than before, which SHARED-FIX-003 forbids ("change which code a directive governs"). RH7309-005 does not refuse it either: it excepts region directives by name. The change leaves out more pairs, so it newly reports and "fixes" shapes that are silent on `main`:

```csharp
class C : System.IDisposable
#region Body
{
    #region IDisposable

    public void Dispose()
    {
    }

    #endregion

    #endregion

    #region Methods

    public void M()
    {
    }

    #endregion
}
```

`scripts/apply-fix.sh RH7309`: `main` no diagnostic; after the draft, fixed, with the two blocks swapped around the lone `#endregion`, so `Body` holds `M` instead of `Dispose`.

The class: `IDisposable` block, lone directive, `Methods` block. Every input compiles.

| Lone directive between the blocks | Its partner | `main` | Draft |
|---|---|---|---|
| `#endregion` | in the type's header | no diagnostic | **damaged** |
| `#endregion` | in an earlier member's expression body | no diagnostic | **damaged** |
| `#endregion` | in an earlier member's block body, outside every region | **damaged** | **damaged** |
| `#endregion` | between the members of an earlier nested type | **damaged** | **damaged** |
| `#endregion` | above the type | **damaged** | **damaged** |
| `#region` | in a later member's block body | no diagnostic | **damaged** |
| `#region` | in a later member's expression body | invalid result | **damaged** |
| `#region` | behind the type's `}` | no diagnostic | **damaged** |
| none; a whole pair inside a member between the blocks | – | invalid result (block and expression swapped) | correct |

A lone directive inside a block is no member of the class: pairs nest, so its partner is in the block too. The member-ordering fixes hold: SHARED-ORDER-004 refuses the move. Checked for RH7103 and RH7102 with a region that starts in `M` or `_a` and ends directly behind it: reported, `no-fix-offered`.

RH7309-005 has to withhold the fix by the cause: a region directive in the code between two consecutive blocks whose partner lies outside that span. This is a safety rail, cheap, and concerns a rare class; it is no output question. RH7309 is missing from the change doc's affected requirements.

## Breaking inputs

**F2 — a comment directly above the removed `#endregion` ends up above the next member** (FC-004, FC-016). The fix has no counterpart of RH7310-005. On `main` it already happens inside a body (`// About the end of Work`, `#endregion`, `N();` gives the comment above `N();`). With SHARED-TYPEREGION-007 the code behind is the next member:

```csharp
    int F() =>
        #region Value
        1;
        // The value above is fixed
        #endregion
    int G() => 2;
```

The draft gives `// The value above is fixed` directly above `int G()`. SHARED-FIX-003 lets a comment stand with the directive line that follows it, and RH7310-005 withholds its fix for exactly this. Recommended: withhold the RH7303 fix by the same condition, read at the `#endregion` (a comment starts the line directly above it, and the line directly below holds code that is not a `}`), and read the comment through the check RH7310's provider holds privately. Any region RH7303 reports is a rare input (`sdd/policy.md`), so this is the lead's to decide. A comment above the `#region` stays above the region's first code, which it headed before, and needs no refusal; the spec should say so. A `///` comment above the `#endregion` documents the next member before and after.

**F3 — visible changes the change doc does not list.** All follow from SHARED-TYPEREGION-006 and are the same under either answer to question 4.

- A region that starts in a type's header and closes behind the type, around a type whose members all lie in regions. `main`: RH7305 and RH7305A report the type, because the open `#region` puts every inner region one level deeper. Draft: RH7305 does not report it; RH7305A follows from the same regions and was not run.
- In the same shape, and where the region closes between two inner regions, RH7309 now reports an inner region out of order, and RH7311 a repeated description in the first shape. `main`: neither rule reports there.
- Change 14's own example: RH7110 reports `N`, behind the private `M`, since neither lies in a region now. `main`: no RH7110 diagnostic. The ordering rules are missing from change 14.

**F4 — wording that leaves an input open.**

- SHARED-TYPEREGION-007, "in front of the token that follows the element's last token or, behind a member of an enum, the comma": it can be read as excluding a `#endregion` in front of the comma (`A`, `#region X`, `= 1`, `#endregion`, `,`). Name both positions.
- The same requirement's bullet "when another member … stands between": a member that `#if` excludes does not count, by the token rule. With `M` holding the `#region`, `#if DEBUG` / `void N()` / `#endif`, and the `#endregion`, both directives are reported and fixed where `DEBUG` is undefined, and only the `#region` where it is defined. State that the compiled tokens decide.

**F5 — an unclosed `#region`.** `RegionDirectiveUtilitiesTests.GetTopLevelRegionsDoesNotPromoteInnerPairWithinUnmatchedOuterRegion` asserts that an inner pair behind an unclosed `#region` is no top-level region. The new SHARED-TYPEREGION-006 makes it one ("not nested in another such *pair*"). Such code does not compile (CS1038) but is on screen while a user types a region. See *Internal choices*.

Failure classes that reach the change: FC-001, FC-002, FC-003, FC-004, FC-007, FC-008, FC-013 (holds: SHARED-DIAG-010 lets RH7304 report in a file the formatter refuses), FC-015, FC-016, FC-020, FC-021, FC-027, FC-031 (`IsWithinElementBody`, the RH7303 fix, and RH7304 speak of "executable code"), FC-046 (a directive's place now depends on its partner; pairing the file once per directive is quadratic).

Candidate inputs. "None found": searched in the RH7303, RH7304, RH7305, RH7309, RH7310, RH7311, and `RegionDirectiveUtilities` tests.

| Input | Existing test |
|---|---|
| Block, accessor list, lambda, extension-block body, each with both directives | `RegionDirectivesInsideExecutableCodeAreReported`, `RegionDirectivesInAnAccessorListAndABlockAreReported`, `RegionDirectivesInAMethodBodyOfAnExtensionBlockAreReported` |
| Between members, enum values, extension members, types | `RegionDirectivesBetweenDeclarationsAreNotReported` |
| Every element kind: each member kind, enum member, delegate, `[assembly: …]`, using, extern alias; directive on its second token and on its last | none found |
| Header of a class, struct, interface, record, union, enum, extension block, block and file-scoped namespace: in front of `{`, of `;` (`class D;`), in each list | none found |
| The three exceptions, both sides: first token of a member, enum comma, closing brace | first and last pinned; comma none found |
| Region ends directly behind: a member, the last member, an enum member in front of and behind its comma, a type, a namespace, at the end of the file | none found |
| Region starts in a member and ends: in the next member, behind the next member, behind the enclosing type | none found |
| Region starts above a member and ends inside it, block and expression body | block: `NoCodeFixForAnEndRegionInABodyWhoseRegionLiesBetweenDeclarations` |
| Top-level statements: one, two, three; region before the first, around the middle, between two, around the last with a type and with the end of the file behind it; every row of question 2 | none found |
| Region in excluded code inside a parameter list (reported), and in an excluded member (not reported, as today) | none found for the first; body: `RegionDirectivesInsideExecutableCodeAreReported` |
| Region on the first or the last line of the file, with and without a line break at the end (question 5) | none found |
| Comment directly above the `#endregion`, above the `#region`; `//`, `/* */`, `///`; blank line below; `}` below (F2) | none found for RH7303 |
| Fix All with a region in a header, one in a parameter list, one ending behind its member, and two nested ones | none found |
| RH7309 fix: every row of F1 | none found |
| RH7305, RH7305A, RH7309, RH7311, RH7110: the shapes of F3 | none found |
| A long file with many regions, and deep nesting (FC-046) | none found |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH7303 analyzer and fix, Fix All | must change |
| RH7304, RH7310 analyzers | must change (which regions they skip); their fixes stay, apart from question 5 for RH7310 |
| Rules that read a type's regions (RH7102, RH7103, RH7109, RH7110, RH7305, RH7305A, RH7308, RH7309, RH7311, RH7401 to RH7412) | outputs change through `GetTypeRegions` |
| RH7309 fix | must change: one more refusal (F1) |
| `Reihitsu.Core` | must change: the one owner of the decision |
| Formatter | output must stay; its private copy of the position check is an architecture finding |
| RH7301, RH7302, RH7306, RH7307, RH5031, RH5032 | not involved: they check every directive wherever it stands |
| Rule pages | RH7303 changed; the descriptions on the pages of RH7304, RH7305, RH7305A, RH7308 to RH7311 name no place that becomes stale |
| Resources, CLI, Playground | not involved |

## Refuse option

- **Report the new places, but offer no fix there.** Saves almost nothing: the fix needs no code per place. Rejected.
- **Leave out SHARED-TYPEREGION-007 and -008** and judge each directive alone. This saves the partner lookup, but contradicts 2A and 3A.
- **RH7309 (F1):** the refusal is the cheap option: one more check in `ContainsUnsafeDirectives`. `SyntaxTriviaUtilities.ContainsUnbalancedRegionDirectives` already makes the decision, and the member-ordering fixes use it. No new type.
- **Declaring a shape unsupported:** none left to declare. FMT-UNSUP-023 refuses these files already, and no special case would go.

## Output questions

**5 · RH7303 · Do not place regions within elements — the fix removes a region on the last or the first line of the file**

Newly reached: on `main`, an `#endregion` at the end of the file is never reported, so no fix is offered. A region around the last statement of a `Program.cs` is the usual case.

Input:
```csharp
using System;

Console.WriteLine(1);

#region Setup

Console.WriteLine(2);

#endregion
```

Before (`main`): only `#region Setup` is reported, and no fix is offered.

After, A (recommended): both directives are reported, and the fix gives this file, which ends directly behind the last `;`, without a line break:
```csharp
using System;

Console.WriteLine(1);

Console.WriteLine(2);
```

After, B: the same code, but the line breaks behind the last `;` stay, so the file ends with an empty line, and RH5603 (File must not end with a newline) then reports it.

| Removed region | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH7303, `#endregion` on the last line | no fix offered | no line break left at the end | line breaks left; RH5603 reports them |
| RH7303, `#region` on the first line, a blank line below it, another statement behind the region | fix offered; the file then starts with a blank line | no blank line left at the start | as today |
| RH7310, empty region on the last lines | fix offered; line breaks left at the end | no line break left at the end | as today |
| RH7310, empty region on the first lines, a blank line below it | fix offered; the file then starts with a blank line | no blank line left at the start | as today |

The rows are complete for the two edges of a file and the two rules that remove region lines.

Why A: `reihitsu-format` removes both the blank line at the start and the line breaks at the end, so B leaves a second correction behind.

(Why it is open: SHARED-FIX-007 says formatting the result must change nothing, but its bullet on removed directive lines names only the start and the end of a body and doubled lines, and RH7303-004 keeps every other line. Both rules use `RemoveDirectiveLines`.)

**Corrections to the questions of `02-spec-author.md`.** The recommendations hold; two completeness claims do not.

- **Question 1** says its rows are complete for a region with exactly one directive in a header. Missing rows:

  | Region | Before (`main`) | After, A | After, B |
  |---|---|---|---|
  | starts in the header, ends inside a member of the type | only `#endregion` reported, no fix | both reported, fix offered | both reported, fix offered |
  | starts in the header, ends behind the next type | not reported | only `#region` reported, no fix | only `#region` reported, no fix |

- **Question 2** says its rows are complete for a region that holds a part of a statement and no whole one. Missing rows:

  | Region | Before (`main`) | After, A | After, B |
  |---|---|---|---|
  | starts inside a statement, ends directly behind it, another statement follows | both reported, fix offered | as today | as today |
  | starts inside one statement, ends inside the next | both reported, fix offered | as today | as today |
  | starts inside the last statement, ends between the members of a type behind it | only `#region` reported, no fix | both reported, fix offered | as today |
  | starts inside the last statement, ends inside a member of a type behind it | both reported, fix offered | as today | as today |

- **Question 3** shows only one side of its boundary. Under A, a region that starts inside a using directive and ends directly behind it is reported with both directives, and one that starts above the usings and ends inside one only at its `#endregion`, without a fix. Neither is reported on `main`.

**The enum comma is decided, not open.** 1A reports a directive behind the first and in front of the last token *of a member*, or in a *header*. The comma follows the member's last token and is in no header, so 1A gives exactly one output: not reported, as on `main` (`A`, `#endregion`, `,`: no diagnostic). A region that starts inside the member and ends in front of or behind its comma is 2A: both reported.

## Internal choices

- **Unclosed `#region` (F5).** Either the draft's text stands and the Core test changes, which also changes what the type rules report while a user types, or SHARED-TYPEREGION-006 says that a `#region` without a partner counts as enclosing everything behind it, as today. Recommended: the second. It puts no output in question and keeps the test. SHARED-TYPEREGION-008 speaks of pairs only and should say that a directive without a partner inside a top-level statement is still reported, as on `main`.
- **SHARED-TYPEREGION-006 not widened to extension blocks, two new shared requirements:** agreed.
- **Boundaries stated as lists (question 12 of the role).** The element list of SHARED-TYPEREGION-005 is complete against the syntax types: a file holds extern aliases, usings, attribute lists, and members; a namespace the same without attribute lists; types, extension blocks, and enums hold members. Its cause is one clause and worth stating: an element is an entry of such a list. RH7303-005 and SHARED-TYPEREGION-008 are stated by their cause.

## Issue goals

- "Both directives of each input are reported" — keep. For top-level statements 3A decides which regions this covers.
- "The type rules stop counting them" — keep, but it is not enough: the RH7309 fix needs the refusal of F1. The first issue comment claims that "the RH7309 fix then needs no guard of its own"; that is wrong. Dropping the claim changes one output, from a damaging fix to none.
- The second comment's reading, that RH7303 reports every position the formatter refuses — drop, as the change doc does. 1A and 3A decide otherwise.

## Architecture findings

- **Two owners of "this directive stands between members".** `PrecheckPhase.StandsBetweenMembers` (formatter, private, FMT-UNSUP-023) and SHARED-TYPEREGION-005, which `RegionDirectiveUtilities` will decide. After this change both ask the same question of the same token: the first token of a member, a using, an extern alias, or a file attribute list; a closing brace; the end of the file. They differ only at the enum comma and in how a file with top-level statements is treated, which each caller adds. A second implementation in Core would be a copy (FC-015). Recommended: one helper in `Reihitsu.Core` that both read, with those two differences at the callers; far below 100 lines, no new type, no formatter output change. The specs state the rule twice as well; SHARED-TYPEREGION-005 or FMT-UNSUP-023 should refer to the other.
- **The comment check of F2** is private to the RH7310 provider. If F2 is taken, share it instead of copying it.

## Follow-up candidates

_None._ The three rows of F1 that are damaged on `main` already share the refusal the new rows need, so they belong to this run. Nothing else outside the issue was found.

The prompt carried no intended fix and no hoped-for verdict.
