Role: auditor
Commit: 54e0a6def4035484dfd7beedf8a30441aae96e0d
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of thoenissen/Reihitsu#976 (`agent-filed`), lane behavior change. Head 54e0a6def4035484dfd7beedf8a30441aae96e0d is checked out with a clean tree. Base `origin/main` is 2cd52bd111ced78fabfc5234bf0b2b921bbd4d7c (`git ls-remote` matches the prompt) and is an ancestor of head.

The diff matches the handovers:
- Production: `PlaygroundFormatter.cs`, `PlaygroundFormatResult.cs`, `Pages/Home.razor.cs` (18+/9-).
- Tests: `GeneratedInputTests.cs` (new), `HomePageTests.cs`, `ErrorMarkTests.cs`, `MessageBoxTests.cs`.
- Spec: `playground.md` (PLAY-015 added; PLAY-009, PLAY-013, PLAY-014 changed; non-goal removed) and `requirement-ids.txt`.
- Change doc: `sdd/changes/2026-12/playground-generated-note.md`, Accepted.
- `src/` has not changed since 485f9f0 (implementer), and `tests/` has not changed since 8c31f7e (test implementer), so the cleaner's Release build and the 132/132 Playground run apply to head.
- `scripts/lane-check.sh behavior-change`: confirmed.

Against the specs (check 1):
- **The PLAY-015 conditions hold in the code.** `PlaygroundFormatter.Format` takes `DocumentSkipReason.Generated` from `ReihitsuFormatter.GetDocumentSkipReason`, the formatter's definition. That definition checks syntax errors first, then the marker, then a hiding carrier. For generated input, `Format` returns the source with `IsGenerated: true`. Before this change, `FormatSyntaxTree` returned that same text unchanged with `Unsupported == null`, so the output text does not change.
- **`Home.FormatInput` shows the right message.** It shows the PLAY-015 literal with no marks. Its branches run in this order: Formatted, Unsupported, IsGenerated, HoldsHiddenCode, syntax errors. The `else` branch can no longer receive a generated result. The flags are mutually exclusive by construction, so the order of the branches decides nothing.
- **Every example is covered.** PLAY-015 examples 1–4, PLAY-009 example 2, the new PLAY-014 example line, and PLAY-013 each have a test that checks exactly what the example states.
- **Every skeptic candidate is covered.** All 15 are covered, or are pinned by an existing test that checks the full list of message lines.
- **PLAY-005 still holds.** Its outcome is the formatter's document-level output for the text, and for generated input that output is the input unchanged. Syntax-error input and hidden-code input already skip `FormatSyntaxTree` the same way.
- **The issue's goals are met, except one.** The goal "the wording lives in the resources" was dropped by the lead (decision 1): the Playground has no resource file, and where the text is stored is internal. The PR has to state this difference. The issue's hiding-carrier goal (the generated note, no carrier message) is met.

Visible output (check 10):
- Message wording: covered by maintainer answer 1A, recorded in the change doc `Decisions` and in `00-lead.md`.
- Already-formatted input: covered by 2A.
- Generated input with an unsupported shape (no PLAY-008 message, no mark): covered by 3A.
- Generated input with a hiding carrier: covered by the maintainer's answer A in the Accepted `playground-generated-before-hidden-code.md`.
- Generated input with a syntax error: demanded by PLAY-006, which this run does not change.
- Marker not in the header (behind `using`, or at the end): demanded by FMT-PIPE-006 and PLAY-005, unchanged.
- Marker variants (spelling, case, `/* */`, a directive in front, the tool header, marker only): demanded by FMT-PIPE-006's definition together with 1A.

No rule page changed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Input is generated (new `case DocumentSkipReason.Generated` in `PlaygroundFormatter.Format`) | Whatever `ReihitsuFormatterHelpers.GetDocumentSkipReason` inspects: the comment trivia (`IsCommentTrivia`, documentation comments included) in the leading trivia of `root.GetFirstToken(includeZeroWidth: true)`, after `HasSyntaxErrors` | `FormatSyntaxTree` and `FormatDocumentAsync` skip on `GetDocumentSkipReason != None`. The CLI (`FormatCommandHandler`, line 443) and `PipelineTraceCommand` (line 216) switch on the same call | Identical: same function, same tree (PLAY-005 parse) | holds |
| `Home.FormatInput` branch `result.IsGenerated` | The one flag set only by the `Generated` case | `HoldsHiddenCode` / `Unsupported` / `Errors` branches; each result sets exactly one reason | Mutually exclusive; the `else` (syntax errors) branch is no longer reachable for generated input | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Generated marker in the header (FMT-PIPE-006) | `rg -n -i "<auto-?generated" src` found `ReihitsuFormatterHelpers.ContainsAutoGeneratedMarker` / `IsAutoGeneratedSource` (Formatter), which the Playground reads through `ReihitsuFormatter.GetDocumentSkipReason`. It also found `PartialMemberUtilities` (Analyzer, lines 300–301, case-sensitive), a separate, pre-existing decision about Roslyn generated code for partial members that this change neither touches nor depends on | one owner for the Playground's decision; holds |
| Skip-reason order (syntax errors, generated, hiding carrier) | `ReihitsuFormatterHelpers.GetDocumentSkipReason` only. The Playground, the CLI, and the trace switch on its result | holds |
| Playground message texts | `rg -n "left unchanged\." src`: all three `Home.FormatInput` literals plus `CreateUnsupportedMessage`, in one place (lead decision 1). The tests repeat the text as expected-value constants | holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `GeneratedInputTests.SpecExampleGeneratedInputIsShownUnchangedWithTheMessage` (LF, CRLF) | PLAY-015 ex. 1: output = input, exactly the one message line, no mark | formatted output; no box; another or an extra line; any mark | `AssertShownUnchangedWithTheMessage` (`AreEqual` on the output text, `AreSequenceEqual` on all message lines, empty marks in the input copy and on the page) | adequate; the input is unformatted, so the output check also proves the formatter was skipped |
| `...SpecExampleAlreadyFormattedGeneratedInputIsShownWithTheMessage` (LF, CRLF) | PLAY-015 ex. 2 / 2A | no box | same | adequate; the message is what falsifies it |
| `...SpecExampleMarkerBehindTheFirstTokenIsFormattedWithoutMessage` | PLAY-015 ex. 3 | marker misread as a header; any box; any mark | exact expected text from the spec | adequate |
| `...MarkerAtTheEndOfTheInputIsFormattedWithoutMessage` | marker in trailing trivia does not count | unchanged output or a box | expected from `FormatSyntaxTree` (formatter unchanged; PLAY-005 defines it), plus `AreNotEqual(input, expected)` so that leaving the input unchanged fails | adequate (FC-035 does not apply: the code under test is the Playground, not the formatter) |
| `...MarkerFormsInTheLeadingTriviaOfTheFirstTokenShowTheMessage` (6 rows) | the formatter's definition is used, not a private one | a row formatted or without the message | `AssertShownUnchangedWithTheMessage` | adequate; the "only the marker" row also fails if the trailing line break were stripped |
| `...MessageDisappearsOnTheNextFormatOfInputThatIsNotGenerated` | the box goes away on a format that shows no message | box or `role=alert` still present | full first-message list, exact output, empty `FindAll` | adequate |
| `...MessageIsReplacedOnTheNextFormatOfGeneratedInputWithASyntaxError` / `...WithHiddenCode` / `...OfUnsupportedInput` | PLAY-015's disappearance sentence and the single box | stale PLAY-015 line, or a merged list | `AreSequenceEqual` on all lines; mark offsets for unsupported input | adequate |
| `...GeneratedInputReplacesTheMessageAndRemovesTheMarkOfTheFormatBefore` | PLAY-014: the PLAY-015 format clears earlier marks | a leftover `/* c */` mark | `GetMarks` plus `.playground-mark` count | adequate |
| `MessageBoxTests.GeneratedInputMessageIsShownInTheAlertBox` | PLAY-013 | missing `role=alert`, box not after the button, wrong text | attribute, sibling, and exact lines | adequate |
| `ErrorMarkTests.SpecExampleGeneratedInputIsNotMarked` | PLAY-014 example line | a mark; no message | `AssertMarks` (exactly one box, input text intact, no marks anywhere) | adequate |
| `HomePageTests` — 5 updated tests (hidden carrier LF/CRLF, comparison input, carrier + unsupported, unsupported example 4, after a syntax error) | PLAY-009 ex. 2 and PLAY-015 ex. 4 | no box, the hidden-code or unsupported line, or a mark | the "no box" assertion is replaced by `AreSequenceEqual` on exactly the PLAY-015 line; the marks assertions are kept (ex. 4 gains one) | adequate; each is stronger than before |

## Failure classes dismissed
- FC-001, FC-002: the one new condition is the `Generated` member of the formatter's own result. It inspects no span of its own, so it has nothing to narrow, and no qualifier was left out.
- FC-003: both sides are tested. Marker in the header vs. behind `using` vs. at the end; generated with and without a syntax error; generated with and without a carrier or an unsupported shape.
- FC-004, FC-005, FC-019–FC-021: no edit joins, moves, or removes tokens or trivia. Generated input is returned byte for byte (CRLF tested).
- FC-006, FC-022–FC-027, FC-029, FC-036: no rewrite, rename, or node handling.
- FC-007–FC-009, FC-018, FC-030, FC-043: no code fix is touched.
- FC-010–FC-012: no formatter phase changed. Idempotency of generated input is trivial, because the output is the input.
- FC-013, FC-014: no analyzer or rule.
- FC-015: covered under *Policy ownership*; one owner.
- FC-016: the sibling Playground messages (PLAY-006/008/009) already had their own paths; no other private copy of the generated check exists in the Playground.
- FC-017: covered under *Assertion adequacy*; every assertion compares the full list of message lines.
- FC-028, FC-041: no node-level entry point is involved.
- FC-031: checked every changed summary and inline comment. Each describes the new code: the `Format` summary, the `PlaygroundFormatResult` parameter docs (`Text`, `Formatted`, `IsGenerated`), the `_messageLines` doc, and the inline comment in the new `Home` branch. The stale inline comment of the old shared case was removed, and the stale test summaries were rewritten.
- FC-032: no project result gathered before the compiled change was relied on. The cleaner and implementer runs are on the final `src`/`tests`.
- FC-033, FC-034: this is not a reproduction (behavior change).
- FC-035: expected values come from the spec examples. The one exception is the formatter's own output for the end-of-input marker; the formatter is not changed here.
- FC-037: no text-only claim.
- FC-038–FC-042, FC-044: no unsupported shape is declared or checked, and no guard models a computed result.
- Matrices for every change: none applies. No code fix, formatter phase, token removal, node handling, or list pick is involved.

## Architecture findings
_None._

## Hints
- `PlaygroundFormatResult` now carries four mutually exclusive reasons as separate members: `Unsupported`, `HoldsHiddenCode`, `IsGenerated`, and `Errors`. `Home.FormatInput` depends on that exclusivity. This follows the pattern `HoldsHiddenCode` already set and is correct today. Carrying the `DocumentSkipReason` itself would make the exclusivity structural. That is a possible later simplification, not a defect of this run.
- Code check 7 found nothing else. Inserting `IsGenerated` before `Errors` breaks no caller, because every construction passes `Errors` by name.

## Follow-up candidates
_None._
