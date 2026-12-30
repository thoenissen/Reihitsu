Role: skeptic
Commit: 786c830972b6bc3715523b2f9ef7c080fd11c829
Verdict: proceed

## Premise

Real, and the maintainer decided it (`00-lead.md`, batch 1). `BlankLineMemberSpacingRewriter.AreOfOneFieldGroup` compares the member kind, `const`, and `static` only, so accessibility starts no group today. Callers: whole-document formatting (CLI, Playground) for every type body, and the RH5404 fix (`BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`), which formats a type around its members.

The spec diff was checked against a throwaway copy of the branch outside the repository, since deleted. Its one change was a further condition in `AreOfOneFieldGroup`, comparing `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` of both declarations. The copy is evidence for the outputs, not a design to follow.

- **Every example of the diff holds.** All `csharp` blocks of `sdd/specs`, `documentation`, and the change doc were formatted by both builds. In FMT-BLANK-022, FMT-STRUCT-030 (second example), and the formatter sections of the change doc, each input gives exactly the output block, and each output is a fixed point. The first PLAY-019 example is a fixed point.
- **No formatter-output example is stale.** The other blocks the change alters are inputs of analyzer rules or results of fixes that do not format the gap (RH2005, RH4106, RH4107, RH4108, RH4110, RH5204, RH7102, RH7103, RH7106, RH7109, RH7110, casing, using-directive ordering).
- **RH5404** on the change doc's input: LF and CRLF give the change doc's *After* in one iteration.
- **Real code.** `format.sh` gives the same result with both builds on `thoenissen/Scruffy` (0a4f3f0, 965 files), and `--check` finds nothing new in this repository's `src/` and `tests/` (2691 files). The trivia-free rate of `src/` stays 995 / 1065. The effect on real code is therefore small today; the corpus neither supports nor contradicts the change.

## Mechanism and candidates

_N/A_ as a bug. The decision is made in one predicate. Its candidates come from `GetMemberKind` (`FieldDeclarationSyntax`, `EventFieldDeclarationSyntax`), `GetAccessibilityGroup` (the modifier combinations), and `GetDefaultAccessibility` (the kind of the direct parent).

## Breaking inputs

None found. FC-003, FC-010, FC-012, FC-013, FC-015, FC-019, FC-020, FC-028, and FC-032 can reach the change. The fixtures below were formatted with the copy, under LF and CRLF, and a second pass changed nothing. All cells hold.

**Groups and containers** (*Parents of the handled node*)

| Input | Result | Existing test |
|---|---|---|
| Each of the five kinds with a change of accessibility, `readonly` and `volatile` inside a group | split / together | `FiveFieldGroupsAreEachWrittenTogetherAndSeparated` pins the old output |
| The six accessibilities; `internal protected` beside `protected internal` | split / together | none found |
| `protected private` beside `private protected` | together | none found |
| No modifier beside `private` in a class, struct, record, record struct | together | none found |
| No modifier beside `public` in an interface: constant, static field, field-like event | together | none found |
| A class nested in an interface: `int _a; private int _b; public int C;` | `_a`, `_b` together, `C` apart | none found |
| Fixed-size buffer `public fixed int A[4]; private fixed int _b[4]; private int _c;` | `A` apart, the others together | `AccessibilityVolatileRequiredNewAndFixedSizeBufferStartNoGroup` pins the old output |
| Modifiers not in the usual order (`static public`, `readonly static private`) | counted by accessibility | none found |

The two rows without a modifier are the ones that tell the default accessibility from the written modifiers; the class nested in an interface shows that the direct parent decides.

**Trivia in the gap between two accessibilities** (*Trivia in a gap*)

The predicate only picks the branch, so each cell is the output two kinds get today.

| Gap | Result | Existing test, with other member pairs |
|---|---|---|
| None; an authored blank line; a run of blank lines | one blank line | `GroupsAreSeparatedWhateverTheirOrder`, `AuthorsBlankLineBetweenGroupsIsKept` |
| `// trails`, `/* trails */` behind the first field | behind the comment | `BlankLineGoesBehindTrailingCommentAndAboveLeadingComments`, `BlankLineGoesBehindTrailingDelimitedComment` |
| `//`, `/* */` on its own line, glued `/* */`, `///`, `/** */` in front of the second field | above the comment | `BlankLineGoesAboveDocumentationComments`, `BlankLineGoesBehindTrailingCommentAndAboveLeadingComments` |
| A comment in front of the first field only | one is inserted; none within a group | none found for two fields of one kind |
| `#pragma` pair, `#nullable` pair, `#if` with active or disabled code, `#else`, `#region` | FMT-BLANK-026, FMT-BLANK-013 | `MemberGapDirectiveBlankLineTests` |
| Three fields on one line; an attribute list in front of the second field | on own lines, separated | `MembersOnOneLineAreBrokenAndSeparated`, `BlankLineGoesAboveAttributeList` |

The spec's directive example is enough for the directive row; no test per directive is needed. An accessibility modifier inside an `#if` is refused as unsupported (`unsupported syntax: a comment or directive behind a modifier`), so no gap depends on the build that way.

**Code fixes**

| Input | Result | Existing test |
|---|---|---|
| RH5404-003 example (`A` does not keep its code) | blank line behind `A`, none behind `_b` | none found |
| RH5404, the same body in a nested type whose `};` goes | blank line behind the nested `A` | none found |
| RH5404, `class K { public int A; private int  _b; private int  _c; }` | no blank line, all keep their code | none found for differing accessibility |
| RH7101, `public int A, B; private int _c;` on one line, and `_c` on its own line | no blank line inserted | none found; optional, unchanged behavior |

The nested input, fixed in one iteration under both endings:

```csharp
class Outer { public int A; private int  _b; class Inner { public int[] A = {
    1,
  2
}; private int _b; }; private int _d; }
```

```csharp
class Outer
{
    public int A;
    private int  _b;

    class Inner
    {
        public int[] A = {
                             1,
                             2
                         };

        private int _b;
    }

    private int _d;
}
```

**Existing tests the change breaks**, from full project runs on the copy. This replaces the line-based list in `02-spec-author.md`:

- `Reihitsu.Formatter.Test`, 5 of 15169: `FiveFieldGroupsAreEachWrittenTogetherAndSeparated`, `AccessibilityVolatileRequiredNewAndFixedSizeBufferStartNoGroup`, `BlankLineBehindSplitCommentedDeclarationIsRemovedBeforeFieldOfSameGroup`, `EventFieldNamesGetOneSpaceBehindTheirType` (`DeclaredNameSpacingTests`), `SpecExampleOrdinaryCommentInFrontAndCommentInsideTheFirstValueDoNotKeepTheDeclarationUnsplit` (`FieldDeclarationSplitTests`).
- `Reihitsu.Analyzer.Test` (24658, without the cost tests), `Reihitsu.Cli.Test`, and `Reihitsu.Playground.Test`: none.
- `UnsupportedVariableDeclarationTests`, line 210, is on the spec author's list but does not break: that input is refused. Leave it.
- `ComplexitySamples.Members` (Playground) passes, but its summary calls it the code of the first PLAY-019 example, which has a new blank line. It needs the same line.
- `Reihitsu.Tooling.Test` failed 7 tests, all of `lane-check.sh` and `verify-text-only.sh`. The copy was no git repository, which those scripts need. Not confirmed on the branch; the validator's run covers it.
- `Reihitsu.Core.Test`, `Reihitsu.ArchitectureTests`, `Reihitsu.SelfHosting.Test`, and the cost tests were not run on the copy.

The skeptic rows in the timing log are runs on that copy; their `failure` results are the ones above.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, blank-line phase | must change: `AreOfOneFieldGroup` and its summary; the phase's other decisions stay |
| Other formatter phases | must stay |
| RH5404 code fix, Fix All included | code must stay; its output changes through the formatter |
| RH7101 and every other code fix | must stay; the analyzer project passes on the copy |
| Analyzers | not involved: no rule reports a blank line between fields, nor a missing one, so SHARED-DIAG-010 holds (P11) |
| `Reihitsu.Core` | must stay: `GetOrderingAccessibilityGroup` already decides this |
| CLI, Playground | no code change; output follows the formatter |
| Rule pages, resources | not involved |
| Tests | must change, as listed above |

## Refuse option

Refusing means keeping the groups by kind, which was option 1B; the maintainer chose 1A. It would save about one condition. The input class is not rare in principle, though the corpus holds no line that changes. No new type, mechanism, or guard is needed, so no unsupported shape is worth declaring.

Existing helper: `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` makes exactly the decision of SHARED-ORDACC-001 and SHARED-ORDACC-002. `GetAccessibilityGroup` next to it reads the written modifiers only and would give the rejected option 4B.

## Output questions

_None._ The two outputs `02-spec-author.md` names as not shown to the maintainer are decided: the split declaration by FMT-BLANK-022 and FMT-BLANK-021, the RH5404 fix by RH5404-003. Field-like events in an interface follow from 2A and 4A, and `internal protected` from 3A with SHARED-ORDACC-001.

## Internal choices

- **One sentence overstates RH7110.** The `Why:` of FMT-BLANK-022 ("so each place becomes one block") and the change doc's *Why* ("so each step of that order becomes one block") hold only within one kind. RH7110 compares constants, static fields, and instance fields as one kind, so one place can hold three blocks; on the issue's own input it reports `S`, because `_b` stands in front of it. Recommendation: "one block per kind" in both places. Alternative: leave it; no requirement depends on it.
- **SHARED-ORDACC-001 and SHARED-ORDACC-002 keep "An ordering rule MUST"**, and FMT-BLANK-022 states that the formatter counts the same way. Agreed: the rule is stated once, and the introduction of the shared spec names the formatter.
- **Boundaries stated as lists.** None needs restating. The group is stated by its cause (same kind, same accessibility), and "every other modifier" is general, with examples.

## Issue goals

All goals are met by the maintainer's answers. The issue's question about the order of the groups falls away, because the formatter moves no declaration. No visible output changes by that.

## Architecture findings

_None._ The accessibility keeps one owner, and no component predicts the blank-line phase's decision.

## Follow-up candidates

_None._
