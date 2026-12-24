Role: auditor
Commit: fca97f27d0d90d15e5254e7e6accf788ae14fb7b
Verdict: pass, text cleanup

## Scope

Full audit, first of the run. Head fca97f27d0d90d15e5254e7e6accf788ae14fb7b, base 2ad336e23ba83049e94fafbe83ddb0c38e549046 (`origin/main` and `git ls-remote` agree, and it is the merge base). The diff is what 04 to 09 describe; `scripts/lane-check.sh behavior-change` confirms the lane. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The concurrent 10-spec-checker.md (52df30f) was not read.

Both issues share the head, the RH5408 analyzer, and the formatter joins, so evidence that serves both stands under *Whole run*.

## thoenissen/Reihitsu#2120

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.JoinedGap.cs`, summary of `GetJoinedGapReason(JoinedGap gap)` and summary of `FindTriviaInJoinedGap(SyntaxNode node)` | FC-031 | – | PR-introduced | The first summary names the gaps inside a `ref` or `scoped` type as the ones without a reason. `JoinedGap.FunctionPointerType` and `JoinedGap.ArrayBrackets`, which this change adds, also fall through to `null`, and for them the stated cause ("refused as the inside of a declaration's type") holds only in a declaration or a parameter: `typeof(int[ // c⏎])` is supported (FMT-BREAK-102). The second summary says the method looks at the gaps `GetGap` states and names only the gap behind `is` as left out. The enum's own summary was updated, these two were not. | Name the two gaps of FMT-BREAK-102 in both summaries: no reason under FMT-UNSUP-017, refused only in the type of a declaration or a parameter (FMT-UNSUP-004, FMT-UNSUP-024). |

Finding 1 is confined to two XML summaries of private methods. It reaches no compiled behavior, diagnostic, or rule metadata.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `SyntaxNodeUtilities.IsHeadWrapped` (RH5401, RH5419) | First modifier or first type token through the name or the `[`; trivia not read | The formatter's joins of every head gap (FMT-BREAK-011, -041, -052, -056, -066, -076, -100, -102, -014, -015) | Agree: no formatted output held a wrapped head, see *Whole run* | holds |
| The same head | The precheck's refusals (FMT-UNSUP-017, FMT-UNSUP-024) | `FindUnsupportedSyntax` in the three code fixes | Agree: with a comment or directive in a wrapped head no fix was offered, and no offered fix left the diagnostic | holds |
| `JoinedGapUtilities.GetTypeInteriorGap` | The token behind the gap; `delegate` and the rank's `[` left out, ranks with a size left out | `ContinuationJoinRewriter.IsJoinedGap`; the skips in `ListElementInteriorJoinRewriter` and `GenericConstraintLineBreakRewriter`; `PrecheckPhase.GetJoinedGapReason` | Agree: one join, two skips, no precheck reason | holds |
| `ContinuationJoinRewriter.IsInCallingConventionsWithTrivia` | Behind the list's `[` through its `]`; the gap in front of the `[` left out | FMT-BREAK-102, *A comment in one of the two lists*; FMT-BREAK-014 for the parameter list | Agree | holds |
| `JoinedConstructUtilities.IsTuple` | Also `TupleTypeSyntax` | `JoinedConstructLineBreakRewriter.GetTokensThatEndLines`, `WidthConstructSurroundings`, `RootConstruct.JoinedConstruct` | Agree: every kept tuple type was stacked, none without trivia was kept | holds |
| `SyntaxNodeUtilities.IsJoinedAccessorList` | The accessor list, `{` through `}` | `AccessorListLayout.Apply`, `PrecheckPhase.FindTriviaInFrontOfAccessorList`, RH5408 | One predicate; the reordered `Apply` gives the same result for each combination of body, attribute, and interior trivia | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The head and whether it is wrapped | `SyntaxNodeUtilities.GetSignatureStartToken`, `IsHeadWrapped`; RH5408 measures one span that starts at the same token | one owner |
| An accessor list the layout joins | `SyntaxNodeUtilities.IsJoinedAccessorList`; `LineBreakDetection.ShouldNormalizeAccessorListBraces` states the wider body-or-trivia question and also serves events | one owner |
| Gaps of a function-pointer type and of array brackets | `JoinedGapUtilities.GetTypeInteriorGap`, joined only in `ContinuationJoinRewriter` | one owner |
| A tuple is one line or stacked | `JoinedConstructUtilities.IsTuple` and `GetTokensThatEndLines` | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5401, RH5419 `WrappedHeadTests.VerifyWrappedHeadIsReportedAndJoined` | Every head gap is reported and joined | A silent gap, or another text | `Verify` plus exact text after one fix per diagnostic, LF and CRLF | adequate |
| The same classes, `VerifyWrappedHeadWithTriviaIsReportedWithoutAFix`, `VerifyModifierWrittenInAConditionalGroup…` | Reported, no action | An offered action | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifyHeadOnOneLineWithACommentIsNotReported`, `VerifyLineBreaksInFrontOfTheHeadAreNotReported` | No over-report | A diagnostic | `Verify` | adequate |
| `TupleTypeLayoutTests`, `FunctionPointerAndArrayBracketJoinTests` | Exact layout, stable | Another text or an unstable second pass | `AssertRuleResult` | adequate |
| `ALineBreakBetweenBracketsThatHoldASizeStays` | The break stays | The two tokens on one line | `AssertLineBreakIsKept`, which checks no column | adequate for its guarantee; the spec example pins the exact text |
| `VerifyFormatterJoinsAWrappedHead`, three classes | Formatter output is clean | A diagnostic on the output | `VerifyFormatter` | adequate |
| RH5108, RH5109 `VerifyFixJoinsATupleTypeInAParameter`; RH3202 `VerifyFixKeepsAWrappedTupleType…` | Change doc, section 6 | Another fix result | exact text, LF and CRLF | adequate |
| Rebuilt `NestedListInParameterAlignmentTests`, `ZeroWidthTokenLineStartTests` | Alignment where a break still stands | A moved column | exact text on a comment that keeps the break | adequate; the deleted cases have no reachable output any more |

### Architecture findings

_None._ The shared decision 03 named is gone: the analyzers read lines, not the formatter's joins.

### Hints

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2124

### Findings

_N/A — no finding of its own._

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5408 `IsWrappedAroundValue` | First modifier or type through the value's first token, and the value's last token through the `;` | `IsInitializerCollapsible`, `CanJoinSignatureOntoAccessorList`, `IsSemicolonGapCollapsible` | Agree: every gap that can hold a counted line break is either a head gap or one of the silencing gaps of RH5408-003 | holds |
| RH5408 `IsInitializerCollapsible`, the `=` gap | `=` through the value's first token, on one line too | RH5408-003 | Agree | holds |
| RH5408 eligibility without the value | The value is not read | The code fix, which asks `IsEligibleSimpleAutoProperty` and `FindUnsupportedSyntax` | Agree: a value the formatter refuses gets no action | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Eligibility of a simple auto-property | `IsEligibleSimpleAutoProperty`, read by the analyzer and the code fix | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5408 `WrappedHeadTests`, specification examples and `VerifyFixJoinsTheGapsAroundAWrappedValue` | Exact spans and fix text | Another span or text | `Verify` plus exact text per fix, LF and CRLF | adequate |
| `VerifyAccessorListInFrontOfAWrappedValueIsJoinedAsTheFormatterJoinsIt`, 12 values | The fix equals the formatter | A difference | `VerifyCodeFixMatchesFormatter`; the spec example pins the exact text of a collection initializer and of a wrapped argument list | adequate |
| `VerifyFixKeepsDisabledTextInsideTheValue` | Disabled text stays | Moved or lost text | exact text | adequate |
| `VerifyCommentOutsideTheHeadAndTheValue…`, `VerifyPropertyWhoseOnlyLineBreaksAreInsideTheValue…`, `VerifyPropertyOnTheLineOfAWrappedValue…` | No over-report | A diagnostic | `Verify` | adequate |
| `VerifyFixAllLeavesThePropertyWithACommentInItsHead` | One Fix All pass around a withheld fix | A second pass or a changed member | `NumberOfFixAllIterations = 1` | adequate |

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

### Evidence

Built in a separate worktree at the audited SHA (`scripts/build.sh`: 0 warnings, 0 errors); it and all fixtures are deleted. No suite was run.

- **Formatter, trivia in every gap.** Four sources with tuple, function-pointer, and array types in about 60 positions (type arguments, casts, `typeof`, patterns, collection expressions, initializers, constraints, attributes, a `for` header, a tuple, heads, primary constructors). Each gap got a line break, a blank line, `// c`, `/* c */` on either side of the break, a comment across the break, a comment on its own line, `/** */`, `#pragma`, and `#if` with and without disabled text; combinations of two to five gaps were formatted with a maximum line length of 150, 60, and 30. Several seeds, about 17000 inputs each for the first two sources. For every input the precheck accepts: tokens, comments, and directives kept, the second pass changes nothing and is not refused, CRLF equals LF, no tuple type, function-pointer type, or size-free bracket pair without trivia keeps a line break, and every tuple type that keeps one is stacked.
- **Analyzer against formatter.** On those outputs, and on a source with twelve auto-properties with different initializers and five expression-bodied members with trivia in every gap, RH5401 and RH5408 reported nothing, and RH5419 only parameter lists the formatter keeps on several lines (RH5419-004). The other RH5 and RH6 layout rules reported nothing on the outputs apart from the comment rules RH5104 and RH5020.
- **Code fixes.** 16 declarations, ten kinds of trivia in every gap, with and without a wrapped accessor list, LF and CRLF, through `scripts/apply-fix.sh`: RH5401 160 fixtures, RH5408 5100, RH5419 360. No `not-converged`, `no-progress`, `invalid-result`, `line-ending-drift`, or `analyzer-failure`.
- **Node level.** 10307 calls of `FormatNodeInDocumentAsync` on members, statements, lists, and expressions around a changed gap. With a bare line break, the differences from document formatting are all at the parentheses of `typeof(…)`, which this run does not touch, or in the surroundings of the target.
- **Cost.** Tuple types nested 400 deep and one with 4000 elements format in the time of a small file.

### Visible output is decided

Every changed expected value and rule page follows a recorded answer or an unchanged requirement: 1A to 5A of batch 1, the tuple rule, 1A to 3A of batch 2, decisions 3 to 6, 9, 13 to 17, 20, and 22. `int⏎H => 1⏎+ 2;`, reported without a fix, is a row of question 1 of 01. The RH4115 test source changes its layout only. Undecided visible output: none.

### Special cases

The guard for calling conventions with a comment is the refusal of decision 13 itself, a check of the list's trivia. Stacking a commented tuple type is answer 3A. No other code serves a rare class only. The run declares no shape, so no deletion is owed.

### Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015, FC-016, FC-042, FC-044 — traced, see *Guard scope* and *Policy ownership*; no new model of a computed result.
- FC-004, FC-005, FC-019, FC-020, FC-021 — *Trivia in a gap* run cell by cell above.
- FC-006, FC-022, FC-023, FC-024, FC-026 — tokens are unchanged by a join; raw, interpolated, and verbatim values and explicit implementations were in the inputs; no name is read.
- FC-007, FC-008, FC-009, FC-030, FC-043 — the fix runs above; each fix asks about the declaration it formats.
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028, FC-038, FC-039, FC-041 — the formatter and node-level runs above; the precheck's own spans are unchanged.
- FC-027 — *Parents of the handled node* run for tuple, function-pointer, and array types.
- FC-046 — `IsHeadWrapped` compares two positions; the deep and long inputs above.
- FC-018, FC-025, FC-029, FC-036, FC-045 — no rename, no change of a body transform, no key/value layout, no type read.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; expected values come from the specs, as 05 states, and the raw text is checked under both line endings.
- FC-032 — the cleaner's results are later than the last compiled change.
- FC-037 — no text-only claim. FC-040 — retired.
- The matrices for removed tokens, documentation-comment ownership, elastic trivia, last elements, converted types, anchors, ordering directives, and tabs — the change removes no token, moves no declaration, builds no node, picks no element, reads no type, and computes no column.

### Scope

No edit outside the run. The two deleted register entries are the ones decisions 10 and 12 name.
