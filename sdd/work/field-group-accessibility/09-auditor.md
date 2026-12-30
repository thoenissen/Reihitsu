Role: auditor
Commit: 2096382aa7d26baa64c1a186cfc3c8ba7f543b70
Verdict: pass

## Scope

Full audit of head `2096382aa7d26baa64c1a186cfc3c8ba7f543b70` against `origin/main` `b6708279c4e2b8610fb8ce0b88c3afe1c52ae301`, which is merged and is still `refs/heads/main` on the remote. The diff is what the handovers describe: one production predicate, five specs, one change doc, seven test files, and the run's work files. `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Executed, on fixtures outside the repository:

- `scripts/format.sh` twice over three fixtures (LF and CRLF): the five kinds; all six accessibilities; no modifier in a class, struct, record, interface, and a struct nested in an interface; `partial`, `internal static protected`, and multi-name events; types written on one line. Gaps with a leading, trailing, and multi-line `/* */`, `//`, `///`, `#region` with and without blank lines, `#nullable`, `#pragma`, `#line`, `#if`/`#else`, and disabled text; split declarations with and without a comment in front. Every output meets FMT-BLANK-021, FMT-BLANK-022, FMT-BLANK-013, or FMT-BLANK-026, and the second pass changed nothing.
- `scripts/format.sh` over every unmarked `csharp` block of FMT-BLANK-022 and the change doc: every input gives its stated output, every stated output is a fixed point, and every *Before* block outside the RH5404 section gives its *After*.
- `scripts/apply-fix.sh RH5404` and `RH7101` under LF and CRLF, on types that mix members that keep and do not keep their code: converge. A blank line is written only next to a member that does not keep its code and only where the accessibility differs.

## Findings

_N/A — no finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Two neighbouring declarations are of one field group (`BlankLineMemberSpacingRewriter.AreOfOneFieldGroup`) | Node kind and modifiers of both declarations, and the kind of their direct parent, which both share; read after `base.Visit…`, so the parent is the rewritten type and never null | `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` as RH7110 uses it (SHARED-ORDACC-001, SHARED-ORDACC-002) | Same method, no copy. Its `None` and explicit-interface results need a node kind that `GetMemberKind` has already excluded | holds |
| Which gaps get the group's treatment (`ApplyFieldGroupSpacing`) or the member treatment (`EnsureBlankLinesAtSeparationPoints`) | The gap between the two declarations | The one caller, `SeparateFromPreviousMember` | Every gap of two accessibilities takes the existing branch of two kinds; no third branch | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which fields form one group (FMT-BLANK-022) | `BlankLineMemberSpacingRewriter.AreOfOneFieldGroup` | one owner |
| Accessibility a member counts with | `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup`, default from `DeclarationModifierUtilities.GetDefaultAccessibility` | one owner, reused |
| Statement of both in text | FMT-BLANK-022 refers to SHARED-ORDACC-001 and SHARED-ORDACC-002; `shared/ordering-accessibility.md` names the formatter as a user; no other spec, rule page, or `sdd/formatter-architecture.md` states the groups by kind alone. `blank-lines-members-types.md` keeps the earlier decision as a record, and the new change doc says which part it replaces | one statement |

## Assertion adequacy

`AssertRuleResult` compares the exact output under LF and CRLF, runs a second pass, and runs each phase alone. `VerifyCodeFixWithEndOfLine` compares the exact fix result per line ending.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EachOfTheSixAccessibilitiesIsAGroupOfItsOwn` | Six groups; `internal protected` equals `protected internal` | Two accessibilities merged, or the two orders split | `AssertRuleResult` | adequate |
| `FieldWithoutAccessibilityModifierIsPrivateInAClassAndPublicInAnInterface`, `FieldWithoutAccessibilityModifierIsPrivateInStructsRecordsAndUnions`, `ConstantsAndEventsWithoutAccessibilityModifierArePublicInAnInterface`, `TypeThatDirectlyContainsTheFieldDecidesItsDefaultAccessibility` | The default accessibility counts, decided by the direct parent | `GetAccessibilityGroup` (written modifiers only), a constant default, or an outer type as the source each fails one of them | `AssertRuleResult` | adequate |
| `ModifierOrderDoesNotDecideTheGroup`, `FixedSizeBuffersAreGroupedByAccessibility`, `AlternatingAccessibilitiesAreSeparatedAtEachChange` | Accessibility alone, per neighbouring pair, without moving | A comparison of modifier lists; a reordering | `AssertRuleResult` | adequate |
| `FiveFieldKindsAreSeparatedAndEachIsSplitByAccessibility`, `FieldsAndFieldLikeEventsOfOneAccessibilityAreSeparatedByKind`, `VolatileReadonlyRequiredNewAndFixedSizeBufferStartNoGroup` | Kind and accessibility each decide on their own; no other modifier does | Kind dropped; `readonly` or another modifier compared | `AssertRuleResult` | adequate, both sides of the boundary |
| `GapWithDirectiveBetweenTwoAccessibilitiesIsAGapBetweenTwoGroups`, `DisabledGroupBetweenTwoAccessibilitiesIsSeparatedOnBothSides`, `CommentsBetweenTwoAccessibilitiesKeepTheirPlace`, `AuthorsBlankLinesBetweenTwoAccessibilitiesBecomeOne`, `FieldsOnOneLineAreBrokenAndSeparatedByAccessibility` | The gap is laid out as between two kinds, trivia in place | A blank line missing, doubled, or below the comment or directive; trivia lost | `AssertRuleResult` | adequate |
| `BlankLineBehindSplitCommentedDeclarationIsRemovedBeforeFieldOfSameGroup`, `BlankLineBehindSplitCommentedDeclarationIsKeptBeforeFieldOfOtherAccessibility` | Split fields are read as written after the split | The kept or the removed blank line swapped | `AssertRuleResult` | adequate |
| `EventFieldNamesGetOneSpaceBehindTheirType`, `SpecExampleOrdinaryCommentInFrontAndCommentInsideTheFirstValueDoNotKeepTheDeclarationUnsplit`, `ComplexitySamples.Members` | Their own requirement; only the blank line changed | Unchanged | exact output | adequate |
| `RH5404….FixSeparatesFieldsOfTwoAccessibilitiesBehindAFieldThatDoesNotKeepItsCode`, `…InALaidOutNestedType`, `…FixInsertsNoBlankLineBetweenFieldsOfTwoAccessibilitiesThatKeepTheirCode` | The blank line comes only next to a member that does not keep its code | A blank line between two kept members, or none next to one not kept | `VerifyCodeFixWithEndOfLine` | adequate, both sides |
| `RH7101….FixInsertsNoBlankLineInFrontOfAFieldOfAnotherAccessibility` | One line break, no blank line (RH7101-004) | A blank line written from the context | `VerifyCodeFixWithEndOfLine` | adequate |

A search over the formatter tests found no unchanged test whose expected blank line now comes from the accessibility instead of the reason the test names.

Visible output (check 10): every changed expected value follows from answers 1A to 5A, or from the unchanged FMT-BLANK-021, FMT-BLANK-026, RH5404-003, and RH7101-004. No rule page changed.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015, FC-016, FC-044 — checked in the tables above: the predicate reads both whole declarations, "same kind and same accessibility" are explicit conditions, both sides are tested, and the accessibility has one owner. It models no other component's result.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the change only picks an existing branch that inserts at separation points; it removes and moves nothing. The cells of *Trivia in a gap* hold.
- FC-006, FC-022 to FC-026, FC-029, FC-036, FC-045 — no token, expression, or name is rewritten, and no type is read. `partial` events were run.
- FC-027 — nested types, one-line and multi-line members hold. *Parents of the handled node*: class, struct, interface, record, record struct, and union hold; an extension block and an enum hold no fields.
- FC-028 — both declarations and their parent are always inside the formatted node. The one fix that writes such a gap back is RH5404: the other type-level targets (RH5110 and the empty-type fixes) keep the body as one part or have none, and RH7101 writes back only its own fields.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043 — no fix changed; RH5404 and RH7101 converge under both line endings.
- FC-010, FC-011, FC-012 — second pass stable; the removal branch and the insertion branch are exclusive for one pair, and no other phase inserts or removes a blank line by field group.
- FC-013, FC-014 — no rule reports a blank line between two fields or a missing one (P11).
- FC-017, FC-033, FC-034 — see *Assertion adequacy*; the issue's own input is a block of the change doc and gives the stated output.
- FC-031 — the predicate's summary states the new condition; the summaries of the class, `ApplyFieldGroupSpacing`, `SeparateFromPreviousMember`, and `BlankLinePhase` still hold.
- FC-032 — the cleaner's runs follow the last compiled change; the full default set is the validator's.
- FC-035 — the expected values follow from the spec examples, written before the production change.
- FC-037 — no comment-only claim is made.
- FC-038 to FC-042 — no unsupported shape is declared or checked.
- FC-046 — a constant number of modifier scans per neighbouring pair, no recursion added.

Checks 7, 8, 9, 11: no new type, member, dependency, or special case; no `TODO`, tracker number, or commented-out code; no edit outside the run's scope.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
