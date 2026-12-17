Role: skeptic
Commit: 967619a (production code as on main e9b2395; every run below is on this tree)
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Premise

**Real, and reachable.** Whole-document formatting and the CLI reach it (`scripts/format.sh` on the fixtures below), and so do the code fixes that format a node holding the declaration (list below). On this tree, every property or indexer accessor list with a comment, directive, or disabled text between the name or `]` and `{` is formatted, not refused. The only exception is a region directive, which FMT-UNSUP-023 already refuses.

**Where the maintainer's answer is recorded.** The issue text is agent-filed, so it is no evidence of a maintainer decision. The decision is recorded in an accepted change doc: `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md`, *Decisions*, "Item 15" (thoenissen/Reihitsu#1442, first batch, answer C). Item 15 is "an accessor list that cannot be joined", and its example is `int Q /* q */ { get; set; }`. The answer covers lists the line-break phase would otherwise join. It does not name lists with bodies, with attributed accessors, or of events. The draft change doc cites only thoenissen/Reihitsu#2136 under *Why* and *Decisions*. It should cite the accepted change doc as the record.

**The issue's mechanism holds for auto lists only.** The only special case is in `AccessorListLayout.Apply` (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs:66-83`). It applies only when `ShouldNormalizeAccessorListBraces` is false and no accessor has an attribute, which means a list of auto accessors with no comment or directive inside it. Only there does `WouldJoinAcrossUnjoinableTrivia` choose between the one-line collapse and spreading the list. Every other property or indexer list is spread whatever stands in the gap, so the gap serves no special case for those lists. Indexers reach `Apply` through `DeclarationBraceLineBreakRewriter.cs:199`, and properties through `PropertyLayoutLineBreakRewriter.cs:113`. Events go through `LineBreakBlockRewriter.VisitEventDeclaration` and never reach `Apply`.

## Mechanism and candidates

_N/A (behavior change)._ Dispatch: `BasePropertyDeclarationSyntax` with an `AccessorList`. The subtypes are `PropertyDeclarationSyntax` (the token in front of `{` is the identifier, also with an explicit interface specifier), `IndexerDeclarationSyntax` (the `]` of `BracketedParameterListSyntax`), and `EventDeclarationSyntax` (excluded by the draft).

## Breaking inputs

Failure classes that reach the change: FC-019, FC-020, FC-021 (trivia in the gap), FC-040 (documentation mode), FC-041 and FC-043 (node-level inputs and the node a fix asks about), FC-042 (the deleted guard), FC-038 (output never refused), FC-024 (partial members and explicit interface implementations), FC-003 (both sides).

**Matrix *Trivia in a gap*.** Sides: trailing trivia of the name or `]`, and leading trivia of `{`. Trivia: `/* */`, `/** */`, `//`, `///`, `#if`/`#endif` (also with disabled text), `#pragma`, `#region`. Lines: one line, own line. Every cell is refused under reading A, and under reading B for an auto list (see the output question). Run on this tree:

- `int P /* a */⏎// b⏎{ get; set; }` (both sides). Today it gives `int P /* a */`, a **blank line**, `// b`, then the list spread. After the change the location must be `/* a */`, the first trivia.
- `public int P⏎/// <summary>x</summary>⏎{ get; set; }` (`///` on its own line, so structured trivia in front of `{`). Today it gives a blank line, the doc comment expanded to three lines, and the list spread. FC-040: the result must be the same in both documentation modes. Also `int P /// x⏎{ get; }`, with `///` in the name's trailing trivia (not run; the test decides how Roslyn attaches it).
- `public int P3 /** d3 */ { get; set; }`. Today it gives `public int P3`, a blank line, then `/** d3 */ {`. This is the deferred entry `squad/deferred/doc-comment-between-property-name-and-accessors.md`, which the change resolves for properties and indexers.
- `int P⏎    #region r⏎    #endregion⏎{ get; set; }`. Today: `error: …/P7_region.cs(4,5): unsupported syntax: a region directive inside a member. The file was left unchanged.` After the change the reason becomes FMT-UNSUP-025's. **This CLI message change is not under *Visible output changes* in the change doc.**
- Disabled text (`#if FALSE`/`// x`/`#endif`) and `#pragma warning disable` in the gap. None found in existing tests.

**Matrix *Parents of the handled node*.** These compile, and are formatted (spread) today. Each needs a refused-input case under A, and the auto-list ones under B:

- explicit interface property `int I.P /* p */ { get; }`, and explicit indexer `int I.this[int a] /* i */ { get { return a; } }`;
- partial property, both parts (`public partial int P /* p */ { get; set; }`, `… /* q */ { get => _p; set => _p = value; }`);
- an extension-block member (`extension(string s) { public int L /* l */ { get { return s.Length; } } }`);
- `{ get; init; }`, and `field`-backed accessors;
- `required`, and `static … { get; } = 1`;
- interface and abstract members (in the spec examples);
- a property in a nested type (FC-039; not run).

**FC-003, other side.** These must stay formatted:

- `int P /* a */⏎{⏎get; // g⏎set;⏎}` (gap and interior comment). Today it stays spread and is not refused under B. Under A it is refused.
- the event cases (below), a comment above the declaration, a comment behind `{`, and a comment behind `}` (in the spec's other-side example).

**FC-041/FC-043, node-level inputs.** The `FindUnsupportedSyntax` callers ask about these nodes:

- the getter alone (`GetOnlyMemberExpressionBodyCodeFixProviderBase.cs:95`) and the converted member (`:96`). Neither holds the gap, so RH3209/RH3210 stay withheld only through `HasLayoutOnlySeams`, which must be kept, as the change doc says;
- the property (RH5417, RH5408);
- the type (RH5404, RH5110, RH7101);
- a statement or member context (the chain fixes through `FluentChainCodeFixHelper.GetContextNode`, and RH5111).

No caller asks about an `AccessorListSyntax` alone, so the FMT-UNSUP-003 clause about "the accessor list without the declaration" covers an input no caller produces (`sdd/policy.md`, *Supported inputs*). It needs no test. The accessor-alone boundary is reachable and needs one.

**Code fixes whose withholding changes visibly**, run on this tree with `scripts/apply-fix.sh`. Each fix below is offered today. After the change it is withheld, because the node it asks about holds the declaration (SHARED-FIX-010):

- RH5404, fixture `class C { int P /* p */ { get; set; } }`. Today it is fixed, `class C⏎{⏎    int P /* p */ { get; set; }⏎}`, under LF and CRLF. It queries the type (`RH5404…CodeFixProvider.cs:103`).
- RH5110, fixture `class C<T> where T : class⏎{⏎    int P /* p */ { get; set; }⏎}`. Today it is fixed, with `where` moved to its own line and the property untouched. It queries the type (`RH5110…CodeFixProvider.cs:178`).
- RH5201, fixture `string P /* p */ { get; } = "a".Trim()` followed by `.ToUpper()` and `.ToLower()` on misaligned lines. Today it is fixed (links aligned). The chain's context node is the property, so the fix will be withheld. RH5112 and `AttachedPartLineBreakCodeFixProviderBase` use the same helper.

**The spec author's handover says RH5404 and RH5110 are not affected ("they do not format the declaration"). That is wrong:** both ask `FindUnsupportedSyntax` about the whole type. Section 4 of the change doc covers them only through its general sentence. They should be listed with before and after, as RH7101 is. Under reading A, the list also includes types that hold only a bodied property with the shape.

**Existing tests that pin today's output for the gap and must be updated (coverage-first):**

- `WrappedDeclarationAccessorListLayoutTests.ListBehindADelimitedCommentInFrontOfTheOpeningBraceIsLaidOut`, `…OfAWrappedDeclarationIsLaidOut`, `AutoPropertyTrailingCommentTests.CommentInSignatureGapIsNotCrossed`, and `CommentJoinTests.AutoPropertyIsNotCollapsedIntoHeaderTrailingComment`. These are refused under both readings.
- `AutoAccessorListLayoutTests.AttributedAutoAccessorsWithSignatureCommentAreLaidOut` and `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyFormatterTests.VerifyFormatterKeepsPropertiesWithCommentsAndDirectives` (`public int A // note⏎{ get => _value; }`). These are refused under A and **unchanged under B**, so the output question decides them.
- The analyzer tests with a gap comment (RH3209, RH5408, RH2001) assert no-fix or no-diagnostic, and their outcome does not change.

**FC-038.** No phase moves trivia into this gap. A second pass over the other-side example must not be refused. My fixtures were idempotent on a second `format.sh` pass.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `PrecheckPhase` (new check) | must change |
| `AccessorListLayout.Apply` gap guard | must change (deleted, under both readings) |
| `LineBreakBlockRewriter` event path | must stay |
| `GetOnlyMemberExpressionBodyRewriteUtilities.HasLayoutOnlySeams` | must stay (it withholds the RH3209/RH3210 fixes) |
| `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` / RH5408 analyzer | must stay |
| Code fixes (RH5111, RH5417, RH5404, RH5110, RH7101, chain fixes, every fix querying a node that holds the declaration) | no code change; visible withholding through the existing SHARED-FIX-010 query |
| CLI | no code change; reports through the existing unsupported path; the region-in-gap reason text changes |
| Analyzers | not involved |
| Rule pages | not involved (general-notes covers a diagnostic without a fix) |
| `Reihitsu.Core` | not involved, unless reading B reuses `IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` and `HasAttributedAccessor` from the precheck |
| Fix All | not involved beyond the withheld registrations |

## Refuse option

The change is itself the "declare unsupported" refusal (escalation 10, which the maintainer answered for item 15).

The other refusal is to leave the construct as written: delete nothing, and change the guard so that the list keeps its written layout. The maintainer rejected that option.

The cost of declaring is one cheap check of the gap's trivia in the precheck. It deletes one `else if` branch in `Apply`. The class is rare: a heuristic line scan of this repository's `src/` and of `thoenissen/Scruffy` (shallow clone) found **no corpus hit** for any variant (name or `]`, then a comment or directive, then `{`, on one line or across lines, with any accessors). The scan was self-tested on a fixture that holds four variants.

The simpler option is reading B (below). It refuses only what the deleted guard served. It needs no new mechanism: the precheck calls the two `Reihitsu.Core` predicates the layout already calls.

## Output questions

**1 · Formatter · Which accessor lists a comment in front of `{` refuses (shape)**

The spec author recommends A. **I recommend B.**

Input:
```csharp
class C
{
    private string _name;

    public string Name // the name
    {
        get { return _name; }
        set { _name = value; }
    }

    int W /* w */ { [Obsolete] get; set; }

    int Q /* q */ { get; set; }
}
```

Before (`main`), from `scripts/format.sh` (`W` from the spec author's run). `Q` is spread, `Name` is spread with expression-bodied accessors, `W` is unchanged:
```csharp
    public string Name // the name
    {
        get => _name;
        set => _name = value;
    }

    int W /* w */ { [Obsolete] get; set; }

    int Q /* q */
    {
        get;
        set;
    }
```

After, A (the draft): the file is refused at `// the name`, with `unsupported syntax: a comment or directive in front of the { of an accessor list`. Every property's and indexer's list counts.

After, B: only `Q` is refused, which is a list of auto accessors without attributes and without a comment inside, the list FMT-BREAK-024 would join. With `Q` removed, `Name` and `W` are formatted as today.

Why B:
- It is exactly what item 15's answer names ("an accessor list that cannot be joined").
- It refuses only what the deleted guard served. `sdd/policy.md`: "A shape that deletes nothing is not declared". The draft uses that same reason to exclude events, and it applies equally to bodied and attributed property lists, which also delete nothing.
- The precheck reuses `SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` and `HasAttributedAccessor`, the predicates `Apply` reads. That is not a restatement, and FMT-UNSUP-014 ("of the kinds whose gap FMT-BREAK-039 or FMT-BREAK-040 joins") is precedent for a conditional scope.
- The spec diff shrinks: FMT-STRUCT-015, SHARED-GETONLY-003 and SHARED-GETONLY-007 need no change, because auto getters already keep their list and convertible getters stay as today.

Why A: a uniform rule that matches its reason text. Adding a body to a getter does not flip the file between refused and formatted. It also refuses the poor blank-line output below for bodied lists.

Filter facts: neither reading damages user code; no corpus hit (rare shape). The question is part of declaring a shape, so it is escalation 10 and asked anyway.

**2 · CLI · Reason for a region directive in the gap.** Input `int P⏎    #region r⏎    #endregion⏎{ get; set; }`. Before: `(4,5): unsupported syntax: a region directive inside a member.` After: `(4,5): unsupported syntax: a comment or directive in front of the { of an accessor list.` It should be listed in the change doc. I recommend accepting it, as FMT-UNSUP-024 did. No damage; no corpus hit. Under B, the region case is decided by FMT-UNSUP-025 only for an auto list.

## Internal choices

- **A requirement of its own rather than a row of FMT-UNSUP-017.** I agree under both readings. `JoinedGapUtilities.GetGap` is not what `Apply` reads, so a row would add a third exception to "stated once".
- **The draft's two reasons for excluding events.** "The answer names properties and indexers" holds under both readings. "Deletes nothing" holds only if bodied property lists are excluded too. If the maintainer picks A, the change doc should give the first reason only.

## Issue goals

- **"Every list … for properties and indexers".** The issue's scope is broader than the maintainer's recorded answer, which covers auto lists that would join. That puts a visible output in question, so it becomes output question 1, not a lead decision.
- **"The code fixes that format such a property (among them RH5111's)".** Incomplete: type-level fixes (RH5404, RH5110, RH7101) and chain-context fixes (RH5201, RH5112) are withheld too. The change doc should list them. No goal is dropped.
- **"The accessor-list layout guards it and lays such a list out over several lines".** True only for auto lists. Other lists are spread with no guard.
- **"State it by its cause".** Kept. Under B, the cause is "a gap the line-break phase would join", as in FMT-UNSUP-014.

## Architecture findings

_None._ The guard to delete has one owner (`Apply`). `CanJoinSignatureOntoAccessorList` (RH5408) shares `WouldJoinAcrossUnjoinableTrivia` but decides reporting, and the change doc keeps it.

## Follow-up candidates

- **A comment on its own line, or a `/** */` comment, between an event's name and its accessor list's `{` gets a blank line above it (formatter).** Under reading B this also happens for bodied property and indexer lists. Input:

  ```csharp
  event Action E⏎    // e⏎    {⏎ add { _h += value; }⏎ remove { _h -= value; }⏎ }
  ```

  Output: `event Action E`, a blank line, `// e`, `{`, with the list spread. `event Action E /** e */ { … }` gives `event Action E`, a blank line, then `/** e */ {`. For bodied properties under B: `public string Name⏎// the name⏎{ get { return _name; } }` gives `public string Name`, a blank line, `// the name`, `{`, `get => _name;`.

  No damage to user code; no corpus hit, so this is a rare shape. It is a sighting for the existing deferred entry `squad/deferred/doc-comment-between-property-name-and-accessors.md`, which already names events. That entry's *Output today* changes for properties and indexers once this run refuses them, so the lead corrects it under the register's rules.
