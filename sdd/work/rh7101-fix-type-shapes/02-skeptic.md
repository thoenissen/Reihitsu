Role: skeptic
Commit: 2f10858e
Verdict: proceed

My prompt named the issue, the slug, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

## Premise

The premise is real, and the RH7101 code fix reaches the case in the IDE. `RH7101DoNotCombineFieldsCodeFixProvider.TryGetFixableFieldDeclaration` asks `ReihitsuFormatter.FindUnsupportedSyntax(fieldDeclaration.Parent)`, which is the whole type, before it offers the action. `ApplyCodeFixAsync` passes `fieldDeclaration.Parent` as the context of `FormatNodeInDocumentWithContextAsync`. `FormatSplitFieldInContext` then runs `FormatContext` on a copy of the whole type (`contextNode.ReplaceNode(...)`, `src/Reihitsu.Formatter/ReihitsuFormatter.cs`). So a shape the formatter refuses in any member, or in a nested type, withholds the fix for every combined field of the type. The CLI and whole-document formatting do not use the context entry point.

Observed on `2f10858e` with `scripts/apply-fix.sh RH7101 /tmp/skep1835/c`. The first fixture is the issue's example. The second has a `#region` inside a method, which FMT-UNSUP-023 refuses:

```csharp
// issue.cs
class C
{
    private int _a, _b;

    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

```csharp
// region-in-method.cs
class C
{
    private int _a, _b;

    int M(int x)
    {
        #region Body
        return x + 1;
        #endregion
    }
}
```

Output: `issue.cs [LF] == no-fix-offered`, `issue.cs [CRLF] == no-fix-offered`, `region-in-method.cs [LF] == no-fix-offered`, `region-in-method.cs [CRLF] == no-fix-offered`.

The behavior is intended under today's spec. It is not a bug. RH7101-005, RH7101-007, and SHARED-FIX-010 state the type-wide withholding on purpose. The maintainer accepted it as answer A to question 8 of `sdd/changes/2026-11/binary-operator-comment-unsupported.md`, and `unsupported-precheck.md` and `field-declaration-directives.md` record it too. This run reverses a recorded maintainer answer. Two things follow:

- The issue body says "the maintainer wants" the change. That is agent text: the issue is `agent-filed`. PR thoenissen/Reihitsu#1831 lists thoenissen/Reihitsu#1835 as follow-up work, but I found no recorded maintainer answer that asks for the reversal.
- So the change doc's items 1–6 have to be asked as output questions (see `Output questions`). They are not covered by the issue text. `00-lead.md` already plans to ask them, and lists the issue-body statement under *Maintainer clarifications*. That entry should say it is agent text.

Severity: this is an enhancement, not a defect. A diagnostic without a fix is a supported end state (`sdd/policy.md`, *Code-fix coverage*). But today's behavior is an instance of FC-030: the fix formats more than it writes back and inherits every refusal of the formatter. That gap grows with every new FMT-UNSUP shape. The ledger already has FMT-UNSUP-004 and FMT-UNSUP-008 through FMT-UNSUP-025, and each new shape takes away the RH7101 fix for whole types more often.

Today's outputs that the change must keep. The spec says off-line members decide nothing about the fields written back (FMT-PIPE-039, RH7101-008 "what it writes"). I tested that claim on today's code by comparing each type with off-line members against the same type reduced to what FMT-PIPE-039 keeps. Commands: `scripts/apply-fix.sh RH7101 /tmp/skep1835/a` and `/tmp/skep1835/b`. The field lines were identical in every pair, under LF and CRLF:

- `01-full-region.cs` / `02-reduced-region.cs`: `#region Fields` / a target with a multi-line initializer (`private int[] _a = { 1,⏎        2 }, _b;`) / `#endregion` / `#region Methods` with a method. Both gave `private int[] _a = {` / `1,` / `2` / `};` (the elements at column 28) and `private int[] _b;`.
- `03-full-if.cs` / `04-reduced-if.cs`: `#if !RELEASE` / `private int _a = 1, _b;` / `#else` / `private long _a, _b;` / `#endif` / a method. Both gave `private int _a = 1;` / `private int _b;`.
- `05-full-endif-front.cs`: a method inside `#if !RELEASE … #endif`, then `private int _a, _b;`. It was split.
- `08-full-sameline-and-off.cs` / `09-reduced-sameline.cs`: a method on its own lines, `private int _p; private int _a, _b;`, then `int N() => 1;`. Both gave `private int _p;` / `private int _a;` / `private int _b;`.
- `06-full-longinit.cs` / `07-reduced-longinit.cs`: neighbours with long names and initializers. They did not change `_a = 1`, `_b = 22`, `_c = 333`.
- `10-full-docbehind.cs`: a method with a `///` comment on the line behind the target. It was split.

I found no phase that reads a sibling member when it lays out the fields. `rg "\.Members\b" src/Reihitsu.Formatter` finds only the field split, the one-member-per-line rewriter, the enum trailing comma, and the region precheck's top-level-statement check. No phase pairs directives across members: `rg GetRelatedDirectives|GetMatchingDirective` finds nothing in the formatter.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

The candidates still come from the dispatch:

- The types whose fields are split: `FieldDeclarationSplitTransform` visits class, struct, record (class and struct), interface, and union.
- The members of `TypeDeclarationSyntax.Members` that can be left out: every `MemberDeclarationSyntax` that can stand in a type. That covers field, event field, property, indexer, event with accessors, method, constructor, finalizer, operator, conversion operator, nested class, struct, record, interface, enum, delegate, union, and an extension block in a static class. `IncompleteMemberSyntax` is out, because it means a syntax error.

## Breaking inputs

Failure classes that reach the change:

- **FC-030**: the cause this change removes.
- **FC-043 / FC-015**: the registration query and the entry point must decide the same reduced input, with one statement of which members are left out.
- **FC-041**: the pair form of `FindUnsupportedSyntax` must stay local to the context.
- **FC-009**: no action may be offered that changes nothing.
- **FC-008**: Fix All.
- **FC-003**: both sides of the shared-line boundary.
- **FC-019 / FC-020 / FC-021 / FC-040**: the gap the shared-line decision inspects.
- **FC-004**: a directive whose partner stands in a member that is left out.
- **FC-027**: member and type kinds.
- **FC-017**: LF and CRLF for every new offered case.
- **FC-046**: the registration walk changes from the whole type to the reduced input. It shrinks, so the auditor only needs to confirm it does not grow.

Matrices of *Matrices for every change* that apply:

- *Trivia in a gap* applies: the shared-line decision inspects the gap in front of and behind the target. The cells below mark one way or the other only by whether the neighbour reaches the phases. The neighbour holds a refused shape (`= 1 + /* c */ 2`):

  | Gap | Trivia / line | Neighbour reaches the phases? | Expected |
  |---|---|---|---|
  | in front | none, same line (`_p = 1 + /* c */ 2; private int _x, _y;`) | yes | withheld |
  | in front | `/* d */` on one line | yes | withheld |
  | in front | `/* d⏎ */`, a comment that spans lines (the line break inside it does not count, SHARED-BLANK-002) | yes | withheld |
  | in front | `// d` end-of-line, then the target on the next line | no | offered |
  | in front | the target on a line of its own | no | offered |
  | in front | `/** d */` on one line: the target is documented in parse mode and not split (FMT-STRUCT-030); in mode `None` it is an ordinary comment (FC-040) | — / yes | no fix / withheld |
  | behind | none, same line (`private int _x, _y; private int _q = 1 + /* c */ 2;`) | yes | withheld |
  | behind | `/** d */` on one line, in front of `_q` | yes | withheld |
  | behind | `/// d` behind `_y;`, `_q` on the next line (the line break ending `///` counts), in parse mode and in mode `None` | no | offered |
  | behind | `/* d⏎ */` spanning lines | yes | withheld |
  | behind | `#if X`/`#endif`, or a `#pragma`, in front of `_q` (a directive ends its line) | no | offered |
  | chain | `M` with the shape shares a line with `_p`, `_p` shares a line with the target, `M` not directly next to the target | `_p` yes, `M` no | offered |

  Only the line-of-its-own cells and the same-line "none" cell on each side are common. All the rest are rare shapes.

- *Parents of the handled node* applies, for the field declaration:
  - Parent: class, struct, record, record struct, interface, union. The shape is in a method, or in a static method for an interface. Each is expected to be offered.
  - Nesting: the shape in a type nested in the context is expected to be offered (change doc item 4). The shape in the outer type when the target is in a nested type is already offered today, pinned by `CommentInTheOuterTypeDoesNotWithholdTheFixOfADeclarationOfANestedType`.
  - Form: the type on one line, `class C { private int _a, _b; int M(int x) { return x + /* c */ 1; } }`. `M` shares the target's line, so it is expected to be withheld. This is a rare boundary that no example names.
- *Documentation-comment ownership* applies, because the copy leaves out members together with their documentation comments. The cell: `private int _x, _y; /// <summary>q</summary>⏎ int _q = 1 + /* c */ 2;`, in parse mode and in mode `None`. Expected: offered, the comment still documents `_q`, and the gap trivia stays as it stands (FMT-PIPE-029).
- *Cost on the analyzer path* applies to the registration query. The cell is a type with many members and several combined fields under Fix All. The cell holds when the cost is no higher than `main`'s.
- *Both sides of a removed token*, *Tokens that touch*, *Picking the last element*, *Converted type*, *What stands in front of an anchor*, and *A directive in the span an ordering fix moves* do not apply. The change removes no token from the output, builds no node, and picks, types, anchors, and reorders nothing.

Candidate inputs for the test implementer, with coverage (`coverage-first.md`):

1. **A refused shape in a member left out, one per member kind.** Kinds: method body, expression-bodied member, property initializer, property type, accessor list, indexer, event with accessors, constructor, operator, nested type, nested enum, an extension block in a static class with a static combined field, a `#region` inside a method (FMT-UNSUP-023, fixture `region-in-method.cs` above), and another combined field with its own refused shape (change doc item 5). Expected: offered, with the fields as for the type without the shape. Existing tests assert the opposite and must be updated, not duplicated. All are in `tests/Reihitsu.Analyzer.Test/Formatting/RH7101DoNotCombineFieldsCommentAndDirectiveTests.cs`:
   - `NoFixIsOfferedInATypeThatHoldsACommentBetweenAMethodsReturnTypeAndItsName`
   - `NoFixIsOfferedInATypeThatHoldsACommentInsideAPropertysType`
   - `NoFixIsOfferedInATypeThatHoldsACommentBehindAConditionalOperator`
   - `CommentBehindABinaryOperatorElsewhereInTheTypeWithholdsTheFix`
   - `SpecExampleCommentBehindTheArrowOfAnExpressionBodyWithholdsTheFix`
   - `CommentBehindTheArrowOfAnExpressionBodyElsewhereInTheTypeWithholdsTheFix`
   - `CommentOfAnotherRefusedShapeElsewhereInTheTypeWithholdsTheFix`
   - `CommentInsideALinkOperatorElsewhereInTheTypeWithholdsTheFix`
   - `CommentBetweenTheDotAndTheMemberNameElsewhereInTheTypeWithholdsTheFix`
   - `SpecExampleCommentElsewhereInTheTypeWithholdsTheFix`
   - `CommentInANestedTypeWithholdsTheFixOfADeclarationOfTheOuterType`
   - `DirectiveInANestedTypeWithholdsTheFixOfADeclarationOfTheOuterType`
   - `CommentInFrontOfTheArrowOfAnExpressionBodyElsewhereInTheTypeWithholdsTheFix`
   - `CommentInFrontOfAnAttachedPartWithholdsTheFix` (its method and nested-type rows; its initializer row stays withheld)
   - `VerifyNoFixIsOfferedForAShapeTheFormatterRefusesInTheType` (every row)
   - `NoFixIsOfferedInATypeThatHoldsACommentInFrontOfTheOpeningBraceOfAnAccessorList`
   - `FixAllSplitsOnlyTheDeclarationsOfTypesTheFormatterDoesNotRefuse` (class `A` is now split)

   The test implementer should `rg` the file for further `VerifyNoCodeFixIsOffered` cases whose shape stands outside the declaration: the file has 76 calls, and I checked only the names above.
2. **Both sides of the shared line:** the gap cells in the table above. Pinned only for the side without a shape: `FixStartsTheFirstFieldOnTheNextLineBehindAMemberInFront`, `FixStartsTheMemberBehindTheDeclarationOnTheNextLine`, and the spanning-comment tests in the comment-and-directive file. With a refused shape in the neighbour: none found.
3. **The type's own tokens** (RH7101-008, decision 3 in `00-lead.md`): `class /* c */ C` (FMT-UNSUP-017, a spec example), a comment behind a type modifier, a refused shape in a type attribute argument (`[System.Obsolete(DiagnosticId = // n⏎ "X")] class C`), in a primary-constructor parameter default (`class C(int x = /* c */ 1)`), and in a base-list argument (`class D() : B(1 + /* c */ 2)`). Expected: withheld. None found. Each is rare, so one or two cells besides the spec example are enough.
4. **Directives whose partner stands in a member left out** (FC-004, FC-020). In each, the refused shape is in the member left out. Expected: offered, fields as written today, and no directive dropped or moved (only the fields are written back):
   - the spec example: `#if !RELEASE` in the target's leading trivia and `#endif` in front of `M`;
   - `#if !RELEASE` around the target, then `#else` with disabled text and `#endif` in `M`'s leading trivia (fixture `03-full-if.cs`, with the shape added to `M`);
   - `#region Fields` in front of the target with `#endregion` in `M`'s leading trivia (fixture `01-full-region.cs`, with the shape added to `M`);
   - an `#endif` or `#endregion` in the target's leading trivia whose opener leads a member in front that is left out (fixture `05-full-endif-front.cs`, with the shape added to `M`);
   - a `#pragma warning disable` in a member left out.

   The copy then holds unpaired directives. That already happens today when the type is the context and its own leading trivia holds a `#region` that closes outside it. No formatter phase pairs directives (see `Premise`). Without the shape, `VerifyFixSplitsAFieldInsideAnActiveConditionalGroup` and `RegionDirectiveDirectlyInFrontOfTheDeclarationDoesNotWithholdTheFix` pin today's output. With the shape: none found.
5. **Fix All** (FC-008): two combined fields in a type with a refused shape elsewhere, expected to split both; one combined field with its own refused shape and one without, in one type, expected to split only the second (change doc item 5); and the existing `FixAllSplitsTwoDeclarationsOnOneLine` with a refused shape added in a method, expected to split both. Existing: `FixAllSplitsOnlyTheDeclarationsOfTypesTheFormatterDoesNotRefuse` must be updated.
6. **Query and entry point agree** (FC-043, FMT-UNSUP-007): `FindUnsupportedSyntax(target, context)` returns null exactly where `FormatNodeInDocumentWithContextAsync` does not refuse, on both sides of every cell of item 2 and item 3. The single-node form still answers for the whole class (the FMT-UNSUP-007 example: the reason for `C`, null for `_a, _b`). Existing: `UnsupportedSyntaxEntryPointTests.SpecExampleContextEntryPointRefusesAContextThatHoldsTheShape` uses a method target, which FMT-PIPE-039 does not cover, so it stays. Pair form: none found.
7. **Location of a shape found in the reduced input** (FMT-UNSUP-001, FMT-UNSUP-007 "its location is a span in the caller's syntax tree"):
   - the target's own refused comment (`private int _a /* c */, _b;`) behind a method in front of it that is left out;
   - a same-line member behind the target with a refused shape, with a member left out in front of the target.

   Today's `MapToCallerTree` (`ReihitsuFormatter.cs`) moves the location by one constant offset between the copy and the context (`callerNode.FullSpan.Start - phaseInput.FullSpan.Start`). That offset is no longer right for text behind a member that is left out. No caller reads this location: the RH7101 fix only tests for null. See `Internal choices`. None found.
8. **No refused shape anywhere** (RH7101-008, "what it writes"): every existing RH7101 fix test must pass unchanged. For example `VerifyFixDoesNotReformatUnrelatedMembers`, `FixOfOneDeclarationLeavesAnotherDeclarationOfTheTypeCombined`, `FixOfADeclarationLeavesADeclarationOfANestedTypeCombined`, `FixOfTheFirstOfTwoDeclarationsOnOneLineStartsTheOtherOnTheNextLine`, `FixStartsTheFirstFieldOnTheNextLineBehindAMethodInFront`, and `ReihitsuFormatterFieldSplitTests`. No new test is needed for the cases they pin. The paired fixtures in `Premise` are inputs whose outputs these tests do not pin yet (the multi-line initializer between regions, and `#else` in the next member). One of them, with a refused shape added in the member left out, makes a direct test that the output does not depend on that member.
9. **New adjacency** (FC-041): with members left out, the target's first token now follows `{` or a kept member, and its last token is followed by `}`. A comment in the target's leading trivia (`// c` above it) and a comment in the leading trivia of `}` behind a member left out must still not refuse the input. Expected: offered. None found.
10. **LF and CRLF** (FC-017) for every new offered cell: the spec examples of RH7101-008, at least.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH7101 analyzer | Must stay: the diagnostics are unchanged |
| RH7101 code fix (registration) | Must change: asks about the target together with the context (SHARED-FIX-010, FMT-UNSUP-007) |
| RH7101 code fix (apply) and Fix All | Must stay in structure. More declarations become fixable; Fix All's per-declaration loop is unchanged |
| `ReihitsuFormatter.FormatNodeInDocumentWithContextAsync`, split-field path | Must change (FMT-PIPE-039) |
| `ReihitsuFormatter.FindUnsupportedSyntax` | Must change: gets a target-and-context form; the single-node form must stay |
| `PrecheckPhase` predicate | Must stay: same predicate on a smaller input |
| Formatter phases | Must stay |
| Context entry point for targets that are not split fields (RH3208, RH5111, fluent chains) | Must stay. I checked: RH5111 passes a declarator, an assignment, a parameter, or an enum member; the chain helper passes a chain expression; RH3208 passes a local function. None passes a combined field |
| CLI, whole-document formatting, Playground | Not involved: none of them uses the context entry point, and a file with a refused shape is still refused as a whole |
| `Reihitsu.Core` | Not involved. The shared-line gap decision already uses `SyntaxTriviaUtilities.AreSeparatedByEndOfLine` and `SyntaxTokenNavigationUtilities` from Core |
| Rule page `documentation/rules/RH7101.md` | Not involved: it does not mention when the fix is withheld |
| Tests | Must change: the existing withholding tests listed under item 1 flip. The per-shape precheck tests that call the context entry point use method targets and stay |

## Refuse option

**Refuse: keep `main`.** The fix stays withheld for a combined field in any type that holds a refused shape anywhere, nested types included.

- Cost: no production lines and no test changes.
- The class: each refused shape is rare, and several already break another rule. A comment behind a binary operator is reported by RH5049, and a `#region` inside a member by RH7303. So by `sdd/policy.md` the class is rare.
- The policy also says a narrowing is worth it only while it stays a cheap check. This narrowing is not a cheap check: it adds a new public query form, a reduced input for the context entry point's split path, and location mapping across members that are left out. It changes four specs, and the tests under item 1 flip.
- On that reading of the policy alone, the refusal would win.

Three facts argue against it:

- Today's behavior is FC-030. The fix formats the whole type although it writes back only the fields, and so it inherits every formatter refusal.
- The withheld area grows with every FMT-UNSUP shape the formatter declares, and without any change to RH7101.
- The change makes the work smaller. The registration query walks the reduced input instead of the whole type, and the pipeline formats less per fix and per Fix All iteration. Today a Fix All over k fields in a type of n members runs the pipeline over the type k times.

The decision about which members to leave out already exists: `mayShareLineWithPrecedingMember` and `mayShareLineWithFollowingMember` in `FormatSplitFieldInContext`. So the change adds no second statement of the shared-line rule, provided it reads those same values. I recommend making the change (option A of output question 1).

**Declaring a shape unsupported:**

- For the issue's own class this is not an option: the issue removes a refusal.
- For the same-line boundary it is an option. It is a shape the issue is not about, so it is escalation 10 (output question 2).

**Other simpler options:**

- Ask the precheck about the target and the same-line members only, and still format the whole type. Rejected: the phases would receive refused shapes (FMT-UNSUP-001, FMT-UNSUP-002), as the change doc states. I agree.
- `rg src/Reihitsu.Core` finds no helper that already decides "the members a split field's layout depends on". The gap decision is the Core pair named under `Surfaces`.

## Output questions

**1 · RH7101 · Do not combine fields — a shape the formatter refuses elsewhere in the type**

This is the change doc's items 1–6, asked together. It reverses the maintainer's earlier answer (question 8: A in `sdd/changes/2026-11/binary-operator-comment-unsupported.md`). The issue body's statement of the maintainer's wish is agent text, so the answer is not on record yet.

Input:
```csharp
class C
{
    private int _a, _b;

    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```
Before (`main`): no fix offered; the diagnostic stays.

After, A (recommended):
```csharp
class C
{
    private int _a;
    private int _b;

    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```
The same holds for every member on lines of its own and for nested types (change doc items 2–6). A shape in the declaration itself, in a member on its line, or among the type's own tokens still withholds the fix (item 7).

After, B: unchanged from `main`; no fix offered.

Why A: the fix writes back only the fields, so a refusal elsewhere in the type has nothing to do with them (FC-030). Under B, every new unsupported shape further widens where RH7101 has no fix. A also shrinks the work done at registration and per fix.

Follow-up filter facts: no damage to user code under either option, because B withholds and A writes what the formatter writes for the type without the shape. Corpus: no file named. `thoenissen/Scruffy` is not in the sandbox, so the shape is rare by the filter's rule. The question is asked anyway because it reverses a maintainer answer and is the issue's own change.

**2 · Formatter · Declare a combined field that shares a line with another member unsupported (escalation 10)**

- **The shape:** a field declaration with more than one declarator, and a member of the same type directly in front of it or directly behind it, where nothing in the gap between the two starts a line. Two cases:
  - in front: from the last token of the member in front through the declaration's first token;
  - behind: from the declaration's `;` through the first token of the member behind.
- **Where a line starts:** a line break counts as SHARED-BLANK-008 counts it: an end-of-line, or the line break ending a `///` comment or a directive. A line break inside a comment that spans lines does not count.
- **What it excepts:** the type's `{` and `}`, which are not members, and every gap with a line break that counts.
- **The special cases it would delete:**
  - FMT-PIPE-029's shared-line write-back: the two layouts for a member in front, the replacement of the gap's whitespace, and the documentation-comment-in-the-gap cases, with their tests in `RH7101DoNotCombineFieldsCommentAndDirectiveTests` and `ReihitsuFormatterFieldSplitTests`;
  - FMT-PIPE-039's keeping of same-line members;
  - RH7101-008's same-line withholding clause;
  - decision 2 in `00-lead.md`.
- **What it would refuse:** every file that holds such a line, as a whole, in the CLI and in every fix of the file, where today the formatter splits it correctly. For example `class P { public int X, Y; public int Z; }` written on one line, or `private int _p; private int _x, _y;`.

Input:
```csharp
class C
{
    private int _p; private int _x, _y;
}
```
Before (`main`): `reihitsu-format` writes `private int _p;`, `private int _x;`, and `private int _y;` on three lines. The RH7101 fix gives the same.

After, A: `reihitsu-format` leaves the file unchanged and reports it as unsupported, with exit code 2. The RH7101 fix is withheld and the diagnostic stays.

After, B (recommended): unchanged from `main`; the shape is not declared.

Why B: the whole-document formatter handles this shape with no special case. The special case exists only in the code fix's write-back. Declaring the shape would refuse whole files the CLI formats correctly today, to simplify one code-fix path.

Follow-up filter facts: no damage to user code under either option. No corpus hit.

## Internal choices

- **One statement of what is left out.** The registration query and the entry point must build the same reduced input (FC-043, FC-015). The shared-line test must be the one FMT-PIPE-029 already asks, not a second copy. This is a constraint on the implementation, not a proposal for it.
- **Location of a refused shape in the reduced input** (item 7). FMT-UNSUP-007's new clause asks for the location in the caller's tree, but no caller reads the pair form's location or the context entry point's `Unsupported` for a split field. Option 1: keep the clause and test it. This costs a mapping that accounts for the members left out. Option 2: state that the pair form's location is unspecified. I recommend option 1. It matches the single-node form, a wrong span would mislead any later reader, and the cost is small. Neither option changes visible output.
- **Same-line neighbours of a same-line neighbour** (the chain cell). The spec keeps only the member directly in front of and directly behind the target, and the spec author's handover records this. I agree: the decision FMT-PIPE-029 reads is the gap between the target and its direct neighbour, and phases do not join members. The chain cell above tests it.

## Issue goals

The issue is `agent-filed`.

- **"Splits … without asking about, or formatting, the rest of the type."** The spec keeps the type's own tokens and the members on the declaration's line. I would change the goal to that narrower form, which the spec already has. The same-line neighbour decides the gap's line break (FMT-PIPE-029), and the split needs a type around the field (FMT-STRUCT-021). The visible effect is the two rare boundary cases the lead already decided (decisions 2 and 3 in `00-lead.md`). Both go into the PR's `Review notes`.
- **"The refusals … (RH7101-007) and … (RH7101-008) stay."** The IDs are stale. Today they are RH7101-005 (directives), RH7101-006 (documentation comment), and RH7101-007 (comments), and RH7101-008 is now the new requirement. The spec author noted this. Nothing visible changes.
- **"How the fix gets its layout … is open."** The spec now decides it (FMT-PIPE-039). Nothing visible changes.
- **The triage comment**, which puts this after the partial write-back design (thoenissen/Reihitsu#1774, closed). It is agent text and does not bind the run, and nothing in the spec depends on #1774. Nothing visible changes.
- **The maintainer's wish in the body.** It is agent text, not a recorded answer. See output question 1.

## Architecture findings

_None._ Today's behavior is an FC-030 instance that the run removes, not a defect of the run. The change must not create a second statement of the shared-line rule (see `Internal choices`).

## Follow-up candidates

- **Withhold, rather than lay out, the RH7101 fix for a combined field that shares a line with another member.** This is the local, silent counterpart of output question 2. It would delete the same FMT-PIPE-029 machinery without refusing any file, at the cost of withholding a fix that `main` offers.
  - Facts: no damage to user code; no corpus hit. So it fails the follow-up filter and goes to the deferred register, unless the maintainer's answer to question 2 asks for it.
  - It changes a visible output that `main` gives, outside this issue, so it is not an adjacent fix.

Memory: I used none. The memory index held no notes, and I wrote none.
