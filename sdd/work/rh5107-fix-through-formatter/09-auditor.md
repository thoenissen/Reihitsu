Role: auditor
Commit: 67cdd355672f1c3a3fe6effaec58c2ae413f8ffd
Verdict: pass, text cleanup

My prompt named the issue, slug, lane, branch, head, and base, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside.

## Scope

- Full audit of thoenissen/Reihitsu#1758.
- Head 67cdd35 is checked out, and the working tree is clean.
- `git ls-remote origin refs/heads/main` gives dbf08c71f75c8418acc686c137f6ae847965a19b, which is an ancestor of HEAD, so `origin/main` is merged.
- `scripts/lane-check.sh behavior-change`: confirmed.
- The diff against the base matches the handovers:
  - one production file, the RH5107 code fix provider;
  - the RH5107 analyzer tests and a new cost-test file;
  - the spec `sdd/specs/analyzer/RH5107.md`, the change doc, the rule page, and `sdd/work/`.
- Probes ran on the head build. The fixtures are in `/tmp/au5107/` and are not part of the repository. `apply-fix.sh` ran every fixture under both LF and CRLF:
  - `lit/` has 8 fixtures: verbatim strings, raw strings, interpolated raw strings, and comment-looking text inside a literal, all in a default value, shifted left, right, to exactly the boundary column, and past it. All 16 arms are `fixed`, none is `invalid-result`, and every literal's content is unchanged. In `r2`, the raw string lands exactly in `void`'s column and keeps its code. In `r5`, it would land left of that column, so the formatter lays it out with the list, aligned under its opening quotes.
  - `par/` covers the parents and modifiers that no test pins: an extension `this` and `params`, a partial method, a record struct, a struct primary constructor, an explicit interface implementation, a generic method with a constraint and `)` on its own line, `ref`, `scoped ref`, `in`, and `out`, and a `static` lambda whose `(` starts a line. Both arms are `fixed`, each list is laid out as RH5107-003 states, and the code outside the list is unchanged.
  - `doc/` has `/** */`, `///`, and `/* */` behind a `)` that stands on its own line, also with `=> a` behind it. Both arms are `fixed`. The comment stays behind `)`, which joins the last parameter's line.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider.cs`, `MayOfferFix` summary | FC-031 | – | PR-introduced | The summary says the fix is withheld "when a tab stands in front of a line of a parameter". The code withholds it only when a parameter spans lines and a tab stands in front of a line that moves (`ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`). A one-line parameter with a tab in front of it gets the fix: `FixAlignsAParameterOnOneLineWithATabInFrontOfIt` pins that. | Say "when a parameter that spans lines has a tab in front of one of its moving lines (SHARED-FIX-013)". Text only: an XML doc comment, so no compiled behavior changes. |
| 2 | low | `documentation/rules/RH5107.md`, *How to fix it*, first sentence, and change doc item 14, which quotes it | – | – | PR-introduced | The sentence reads "Move the comma to the end of the preceding line, so that every parameter starts its own line, aligned under the first parameter of the list". After the fix, the first parameter does not start a line: it stands behind `(`. Moving a comma alone also does not give every parameter its own line: in input `D`, `int a, int b` stays on one line. The second sentence states the fix result correctly. | Shorten the first sentence to "Move the comma to the end of the line of the parameter in front of it." and keep the second sentence. This is page prose under decision 7. It holds no example and no metadata, so it cannot reach diagnostics or rule metadata, and `RuleDocumentationExampleTests` reads only the examples. |

Why `pass, text cleanup`: both findings are an XML documentation comment and prose on the rule page. Neither reaches compiled behavior, a diagnostic, or rule metadata. Re-check #1 with `scripts/verify-text-only.sh`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Withhold for a comment or directive (RH5107-004) | `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(list)`: from `list.FullSpan.Start` to `list.Span.End`. This is the leading trivia of `(` through `)`, without the trailing trivia of `)`. | The spec boundary of RH5107-004, from the leading trivia of `(` through the leading trivia of `)`. Also `FormatNodeInDocumentAsync`, which writes back the target's last-token trailing trivia unconditionally and the first-token leading trivia only when `(` does not start a line. The RH5109 fix uses the same helper on the same node. | Same span and the same boundaries. Every cell of *Trivia in a gap* and *Both sides of a removed token* inside the list is withheld; tests cover `//`, `/* */`, `/** */`, `///` in three modes, `#pragma`, `#if`/disabled text, and `#pragma` in front of a `(` that starts a line. The cells outside the list are offered and keep the comment in place: tests cover a comment behind `)`, behind `)` on its own line, and behind the token in front of `(`, and the `doc/` probe covers `/** */` and `///` behind `)`. | holds |
| Withhold for a tab in front of a moving line (SHARED-FIX-013) | `HoldsTabInFrontOfALineOfAPart(root, text, GetParts(list))`: each parameter span that covers several lines, widened to its first line when the parameter starts that line. | The parts that `FormatAroundPartsAsync` passes to the layout-only mode come from the same `GetParts`. | Same parts. | holds |
| Withhold for unsupported syntax (SHARED-FIX-010) | `ReihitsuFormatter.FindUnsupportedSyntax(list)` | The formatter receives `list` as its target through `FormatNodeInDocumentAsync(document, list, parts)`. | Same node (FC-043). `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses` shows that a refused shape outside the list does not withhold the fix. | holds |
| Withhold for a syntax error (SHARED-FIX-011) | The base class sets `FormatsThroughFormatter => true` and caches the verdict per tree. | The formatter's syntax-error skip. | Same tree. | holds |
| Report only when no trivia is in front of the comma (SHARED-JOIN-001, analyzer) | The gap between the previous parameter's end and the comma. | The fix guard covers the whole list, a superset. | The fix guard is the stricter one. A gap the analyzer exempts has no diagnostic, so there is no fix to guard. | holds |
| Memoized verdict (`_offerVerdicts`, keyed on the `ParameterListSyntax` node) | Inputs: the list node, plus `root` and `text` of the same tree. | Not applicable. | The verdict is a pure function of an immutable tree. A node belongs to exactly one tree, and the document's text is that tree's text, so a cached entry cannot go stale. Keys are weak and the value does not reference the key, so the table does not leak. `GetValue` is thread-safe. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Comment and directive check of a list | `Reihitsu.Core/SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective`. It is called by RH5101, RH5102, RH5107, and RH5109. | One owner, and the RH5107 fix calls it. |
| Tab in front of a moving line of a part | `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`, which calls `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine`. 12 fixes call it. | One owner, and the RH5107 fix calls it. |
| Unsupported shapes | `ReihitsuFormatter.FindUnsupportedSyntax`, which calls `PrecheckPhase` | One owner. |
| Layout of the parameter list | `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, which calls `ReihitsuFormatter.FormatNodeInDocumentAsync`. The old `anchorColumn` and comma-line edit are deleted, and the provider has no column, line-break, or "never a single line" logic left (decision 9). | One owner. The architecture finding that started the issue is resolved. |
| Guard composition and `GetParts` for `ParameterListSyntax` | `RH5107…CodeFixProvider.MayOfferFix`/`GetParts` and `RH5109…CodeFixProvider.RegisterCodeFixesCoreAsync`/`GetParts`. RH5101 and RH5102 compose the same three checks for argument lists. | Two call sites of the same shared owners, with the same three checks and the same parts. Parity holds by reading. Composing the shared checks at each fix is the repository's existing pattern. Merging the two is decision 12, a follow-up. Not a finding. |
| Per-construct verdict cache | `RH5107…_offerVerdicts`. The only other caches are the per-tree caches in `ReihitsuCodeFixProviderBase` (`_hidingCarrierVerdicts`, `_syntaxErrorVerdicts`). | It follows the base class's pattern. Other fixes that report several diagnostics in one construct have no such cache; that is decision 13, a follow-up candidate. Not a finding. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixLaysOutTheWholeParameterList`, `FixLaysOutTheParameterListOfTheFirstSpecificationExample`, `FixKeepsTheCode…`, `FixJoins…`, `FixRemovesABlankLine…`, `FixKeepsAnOpeningParenthesis…`, `FixLaysOutTheParameterListOfEveryKindOfDeclaration`, `…LocalFunctionAndAnAnonymousMethod` (LF and CRLF) | Exact RH5107-003 output for each list | Any character differs, or a line ending is foreign | `VerifyEachCodeFixWithEndOfLine`: the Roslyn `Verify` with Fix All and iterations, single fixes applied to the raw text, exact comparison, and a line-ending check after each fix | adequate |
| `OneApplicationOfTheFixToEitherCommaCorrectsBothCommas`, `…FirstMiddleOrLastComma…` | One application on any comma gives the final list (*Picking the last element*: first, middle, and last of four parameters) | The result of one application at comma *i* differs from the expected text | `TryApplyCodeFixAtAsync` per separator, exact comparison | adequate |
| `FixKeepsTheCodeOfAParameterWhoseLaterLineLandsInTheColumnOfTheListsLine` / `FixLaysOutAParameterWhoseLaterLineWouldStartLeftOfTheListsLine` | FC-003 pair one column apart | `K` gets laid out, or `L` keeps its code | `VerifyCodeFixWithEndOfLine`, exact | adequate (both sides) |
| `VerifyCommentOrDirectiveElsewhere…`, `…InEachGapOfTheList…`, `…BehindAnotherComma…` (3 modes), `…OnTheLineBehindTheComma…` (3 modes, and CRLF) | RH5107-004: withheld, and still reported | An action is registered, or the diagnostic disappears | `VerifyNoCodeFixIsOffered`: the analyzer verifies the markup, and no action is registered for any reported diagnostic | adequate |
| `FixIsOfferedForACommentBehind…` (three tests) | The fix is offered and the comment stays in place | The fix is withheld, or the comment moves | Exact output | adequate |
| `FixIsWithheldForATabInFrontOfAMovingLine…` / `FixAlignsAParameterOnOneLineWithATabInFrontOfIt` / `FixCountsATabInFrontOfTheLineOfTheOpeningParenthesisAsOneColumn` | SHARED-FIX-013 on both sides; FMT-PIPE-018 counts the tab in front of the line as one column | The fix is offered for a moving line, withheld for a one-line parameter, or aligned with a tab counted as four | Exact output, or no action | adequate |
| `NoFixIsOfferedInAFileWithASyntaxError` | SHARED-FIX-011 on both sides: offered without the error, withheld with it | An action is registered with the error present | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | adequate |
| `FixAllCorrectsAListWithThreeReportedCommasInOneIteration`, `FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves`, `VerifyFixAllLaysOutOnlyTheParameterListWithoutAComment` | SHARED-FIX-002: Fix All in one iteration equals the single fixes applied in order, including a lambda list moved by the outer fix | Fix All needs a second iteration, or differs from the sequential single fixes | `Verify` with `NumberOfFixAllIterations = 1`, plus exact sequential single fixes | adequate |
| `RH5107…CodeFixCostTests` (one fix with 400/3200 parameters; Fix All with 200/1600; LF and CRLF) | FC-046: cost per application grows linearly, ratio ≤ 20 against about 8 for linear and about 64 for quadratic | A ratio above 20. The test failed at 47 and 75 before the memo was added | Own harness: minimum of alternating samples, processor and wall-clock time, parse and compile done beforehand, exact output asserted first | adequate. Note: every sample reuses the same document, so the memoized guard verdict is computed during warm-up and is not measured afterwards. The guard's own cost on a long `ParameterListSyntax` (the same three checks on the same parts) is pinned by `RH5109…CodeFixCostTests`, whose provider has no memo and so evaluates the guard on every sample. The quadratic path that the memo removes, one registration per reported comma under Fix All, is measured and failed without the memo. |

## Failure classes dismissed

- FC-010, FC-011, FC-012: the formatter is not changed.
- FC-014: no new rule.
- FC-018, FC-023, FC-024, FC-025, FC-029, FC-036, FC-045: no rename, identifier, member-kind, key/value, or type decision is involved. The fix changes only the trivia of one list. The `par/` probe covers an explicit interface implementation and partial methods.
- FC-028: only the document-scoped entry point is used.
- FC-032: no earlier project result is reused. My probes ran on the head build, after the merge.
- FC-033, FC-034, FC-035: behavior-change lane. The expected values come from the spec examples, and the test implementer formatted them only as a cross-check.
- FC-037: no text-only proof was claimed.
- FC-038, FC-039, FC-041, FC-042: no shape is declared unsupported (escalation 10 was answered A).
- FC-044: the guard models nothing. It reads whether trivia is present, and the layout is read from the formatter.

Classes that reach the change were traced and hold:
- FC-001, FC-002, FC-005, FC-016: see *Guard scope*.
- FC-003: the K/L pair; tab withheld and offered.
- FC-004, FC-019, FC-020, FC-021: trivia cells.
- FC-040: three documentation modes.
- FC-006: the joins of type and name, modifier (`ref`, `scoped ref`, `in`, `out`, `this`, `params`), attribute list, default `=`, and member access all compile (tests and the `par/` probe).
- FC-007, FC-008, FC-009, FC-043, FC-013 (formatter tests unchanged).
- FC-022: the `lit/` probe.
- FC-026, FC-027: parents, the multi-line form, and a lambda inside an argument.
- FC-030: the body and the `: base(...)` stay as written.
- FC-046, FC-015, FC-017.
- FC-031: finding #1.

## Architecture findings

_None._ The run removes the duplicate decision it was started for. The provider no longer computes a column or a line break. The remaining RH5107/RH5109 shared composition is two call sites of shared owners (decision 12).

## Hints

- The code-fix title `RH5107Title` is still "Move comma" (`src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx`). The fix now also splits parameters that share a line, joins a first parameter below `(`, joins `)`, and joins attribute lists, type and name, and default values inside a parameter. RH5109's title for the same layout is "Normalize parameter layout". No requirement owns titles (`sdd/README.md`: the resources own them), and the rule page now says the fix applies to the whole list. Whether the title should change is wording, a visible output, so it is the lead's call whether to ask it. I do not report it as a finding.

## Follow-up candidates

_None_ new. The candidates already in `00-lead.md` stand:
- the RH5108/RH5105/RH5106 incomplete-layout fixes;
- merging the RH5107/RH5109 guard and parts;
- possible quadratic Fix All cost in other formatter-delegating fixes that report several diagnostics per construct.
