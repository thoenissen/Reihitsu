Role: auditor
Commit: 4596b14b40705327818d2b075a1ee29bce69eebd
Verdict: #1349: pass; #1710: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. "The analyzer" is `RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer`; "the tests" are its test class.

## Scope

Full audit of head `4596b14b40705327818d2b075a1ee29bce69eebd` against `origin/main` `dedcf3135b256798707d15ddecea0a54cc586388`. `git ls-remote` returned the same `main` SHA, and it is the merge base, so `main` is merged. The diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed.

The cleaner's build and the focused test results were taken over, not re-run. One run of my own, on a fixture outside the repository (now deleted): `scripts/compile-fixture.sh` (compiles) and `scripts/apply-fix.sh --diagnostics-only RH8306` (LF and CRLF give the same five diagnostics). Its results are cited below as "the fixture".

## thoenissen/Reihitsu#1349

### Findings

_N/A — no confirmed finding._

Requirements of the issue: indexers are reported (`VerifyIndexerSummaryIsCheckedLikeAPropertySummary`); the rule page names indexers; the change doc exists and is `Accepted`. The instance `Gets the value at the index.` is reported, not accepted as the issue lists it: maintainer answer 1A decides that, `VerifyIndexerSummaryThatIsNarratingSentenceIsReported` pins it, and the pull request still has to state the difference (`00-lead.md`, decision 5).

RH8306-001 to RH8306-004 were traced on indexers through `OnDeclaration`, `GetDirectTags`, `GetTextContent`, and `IsSentence`. The fixture adds inputs that no test holds, all with the result the requirements give: an indexer in an extension block, `?` on `bool` (not reported) and on `int` (reported); an alias of `System.Boolean` and `System.Nullable<bool>`, `?` (not reported); `ref readonly T`, `?` (reported); an event with accessors, whose node type is also a `BasePropertyDeclarationSyntax` (not reported, its kind is not registered); an indexer in `#if false` (not reported).

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which declarations are checked | The registered kinds `PropertyDeclaration` and `IndexerDeclaration`; the cast to `BasePropertyDeclarationSyntax` is wider, but no other kind reaches it | RH8202 registers the same two kinds; RH8022 to RH8025 divide the same declarations | Agree | holds |
| `?` is accepted | `IPropertySymbol.Type` of the analyzed declaration, `bool` or `bool?` | None: no code fix, and no formatter phase judges the wording | – | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Top-level `<summary>` elements of a declaration | `DirectDocumentationSyntaxChecker` | One owner, used |
| What reads as a sentence | The analyzer | One owner |
| Whether a type is `bool` or `bool?` | `IsBooleanType` in the analyzer, `IsBooleanOrNullableBoolean` in `CognitiveComplexityWalker` | Two private copies with the same result for every non-null type, both older than the run and unchanged by it. No finding; the cleanup is already a `register` candidate |
| Title and message | `AnalyzerResources.resx`; repeated on the rule page, in the package README, and in the spec title | All agree; no old text is left outside change docs and working docs |

### Assertion adequacy

Every test uses `Verify` with exact markup, so a missing, additional, or displaced diagnostic fails it. The message text is asserted on an indexer by the first test.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyIndexerSummaryIsCheckedLikeAPropertySummary`, `VerifyIndexerSummaryThatIsNarratingSentenceIsReported` | An indexer is judged like a property, whatever its accessibility, also as an explicit implementation; one diagnostic when both reasons hold | No diagnostic, two on one summary, or another message | `Verify` | adequate |
| `VerifyIndexerSummariesEndingLikeSentencesAreReported`, `VerifyQuestionOnRefBooleanIndexerIsNotReported`, `VerifyQuestionOnDynamicIndexerIsReported` | The `?` exception depends on `bool`/`bool?` and covers `?` alone | `?` reported on a Boolean, accepted on another type, or `!` accepted | `Verify` | adequate, both sides |
| `VerifyIndexerSummariesStartingWithNarratingVerbsAreReported` | Only the first word decides, also on a Boolean | The later verb reported, or the first one missed | `Verify` | adequate |
| `VerifyIndexerSummaryIsReportedInEveryTypeWithBody`, `…InNestedTypeIsReported`, `…InInterfaceIsReported`, `VerifyReadOnlyIndexerSummaryInRefStructIsReported`, `VerifyIndexerSummaryInExtensionBlockIsReported`, `VerifyAbstractAndVirtualIndexerSummariesAreChecked` | Every parent of an indexer is covered | A parent without the diagnostic | `Verify` | adequate |
| `VerifyIndexerSummaryInDelimitedCommentIsReported`, `VerifyIndexerSummaryOverSeveralLinesIsReportedAsAWhole`, `VerifyEverySentenceSummaryOfAnIndexerIsReported` | The span is the whole element; one diagnostic per element | A shorter span, or only the first element | `Verify` | adequate |
| `VerifyIndexerWithoutTopLevelSummaryTextIsNotReported`, `VerifyInlineReferenceInIndexerSummaryCountsAsAWord`, `VerifyNoDiagnosticForIndexerWhenDocumentationModeIsNone` | No text, a nested summary, and mode `None` give nothing; a reference counts as a space | A diagnostic in a silent case, or none behind the reference | `Verify` | adequate |

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

None new. Confirmed: the cleanup of the two private `bool`/`bool?` checks, already marked `register` in `00-lead.md`; no entry of `squad/deferred/` holds it.

## thoenissen/Reihitsu#1710

### Findings

_N/A — no confirmed finding._

Requirements of the issue: both parts of the issue's input are reported (`VerifyPartialPropertyWithTwoSentenceSummariesIsReportedOnBothParts`); RH8306-001, RH8306-004, SHARED-DIAG-004, and SHARED-DIAG-012 follow answer 3A.

The members of the class were traced: property and indexer; both parts, one part, or neither part a sentence; either order; several summaries on one part; one undocumented part; one generated part; two files; every partial type kind. All hold. The fixture adds two: a partial property typed `bool?` on one part and `System.Nullable<bool>` on the other, where only the verb summary is reported; and `dynamic` with `object`, where both parts are reported.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which part is reported | The documentation comment of the analyzed declaration alone; the branch on the `partial` modifier is gone | The second paragraph of SHARED-DIAG-004; RH8201 and RH8203 also judge each part | Agree | holds |
| A part in generated code | The compiler's analyzer driver | SHARED-DIAG-001; the analyzer has no check of its own any more | Agree; four tests pin it | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The one reported part of a partial member (SHARED-DIAG-012) | `PartialMemberUtilities` | One owner. The analyzer no longer uses it; RH2002, RH2004, and the two region base classes do, so no member became unused, and its comments name no use by RH8306 |
| Text that one part writes is judged part by part | SHARED-DIAG-004; RH8306-001 refers to it | One statement. No spec still says that RH8306 reports a partial member once |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyPartialPropertyWithTwoSentenceSummariesIsReportedOnBothParts`, `VerifyPartialPropertyWithImplementingPartFirstIsReportedOnBothParts`, and the two indexer counterparts | Both parts are reported, in either order | One diagnostic | `Verify` | adequate; both changed values are decided by 3A |
| The four `…OnTheImplementingPartIsReportedThere` / `…OnTheDefiningPartIsReportedThere` tests, `VerifyPartialIndexerWithNounPhraseSummariesIsNotReported`, `VerifyPartialIndexerWithOneUndocumentedPartIsReportedOnTheOther` | The verdict on one part does not depend on the other | A diagnostic on the clean part, or none on the other | `Verify` | adequate |
| `VerifyEverySentenceSummaryOfOnePropertyPartIsReported`, `VerifyEverySentenceSummaryOfOneIndexerPartIsReported` | One diagnostic per summary on a part | Only the first summary | `Verify` | adequate; one uses the defining part, the other the implementing part |
| The four `…WithGenerated…Part…` tests | A generated part gets nothing, the other part is still reported | A diagnostic in `C.g.cs`, or none on the ordinary part | `Verify` with a second source | adequate; the generated summary reads as a sentence too |
| `VerifyPartialPropertyInTwoFilesIsReportedOnBothParts`, `VerifyPartialMembersAreReportedOnBothPartsInEveryPartialType`, `VerifyPartialIndexerWithDifferentParameterNamesIsReportedOnBothParts` | File, type kind, and parameter names do not matter | A part without the diagnostic | `Verify` | adequate |
| `VerifyQuestionOnBothPartsOfPartialBooleanMembersIsNotReported` | The `?` exception holds on both parts | A diagnostic on either part | `Verify` | adequate |

### Architecture findings

_None._ The change removes RH8306's dependence on a helper that reads the compiler's generated-code rule again.

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

### Failure classes that reach the change

- FC-001, FC-002, FC-003: hold; see *Guard scope* and the boundary tests.
- FC-015, FC-016: hold; see *Policy ownership*. RH8306 was the only documentation rule that called `GetReportedPart`, so no sibling keeps the replaced behavior.
- FC-017, FC-034: hold; see *Assertion adequacy*. The tests use the shapes of the issues, with `partial` added to the class of #1710, which does not compile without it.
- FC-024, FC-027, and the matrix *Parents of the handled node*: hold for every parent, nesting, and form.
- FC-031: the summaries of the class, the verb list, `IsSentence`, and `OnDeclaration`, and the comments of the changed tests, describe the new behavior.
- FC-035: the values come from the spec examples and from the results on properties, and the tests were red before the change.
- FC-046 and the matrix *Cost on the analyzer path*: the work stays linear in the content of one comment, and the change removes the second look at the other part.

### Failure classes dismissed

- FC-004, FC-005, FC-019, FC-020, FC-021, FC-006, FC-022, FC-023, FC-025, FC-026, FC-028, FC-029, FC-036 — nothing is rewritten, moved, or renamed, and no trivia gap, literal, name, or body form is read. The other matrices of rewrites do not apply for the same reason.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043 — the rule has no code fix.
- FC-010, FC-011, FC-012, FC-038, FC-039, FC-041, FC-042 — the formatter and the precheck are not touched. FC-040 is retired.
- FC-013, FC-014 — the wording of a comment is content that no formatter phase judges.
- FC-032 — no compiled change follows the recorded test and build results; the later commits hold only working docs.
- FC-033 — the harness changes nothing the verdict reads; the fixture gave the same result under LF and CRLF.
- FC-037 — no comment-only claim is made.
- FC-044 — the change removes a use of such a model and adds none.
- FC-045 — the rule reads the declared type of a member, not the type of an expression.

### Remaining checks

- Code quality: the change is smaller than what it replaces, adds no type or helper, and leaves no unused `using`.
- Comments: no `TODO`, no commented-out code, no tracker number in the changed C# files.
- Scope: every changed path belongs to the two issues; the non-goals of RH8024 and RH8025 only gain the pointer to RH8306 that RH8022 and RH8023 already have.
- Visible output: new indexer diagnostics follow 1A; title, message, rule page, and README row follow 2A; the partial parts follow 3A. No changed expected value is undecided.
- Cost of special cases: _N/A — no code fix or formatter code changes, and the analyzer loses a special case._
