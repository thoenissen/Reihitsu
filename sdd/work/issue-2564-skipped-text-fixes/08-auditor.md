Role: auditor
Commit: da3b2dd7958199edd110a15a767627c40aecb6e6
Verdict: pass, text cleanup

## Scope

Full audit, the first of the run. Head `da3b2dd7`, base `92b97eed` (`git ls-remote` agrees, merged). The diff is what the handovers describe. The prompt carried no intended fix, cause, or hoped-for verdict. No test was run again; no finding turned on one.

Executed: a console harness outside the repository (deleted), with the Release assemblies, every analyzer and every fix, each single fix and each Fix All in the document, documentation mode `Diagnose`.

- 4034 generated inputs (LF) from three bases — usings, ordering, accessors, regions in statements and enums, documentation, layout — with a malformed `/** */` or `///` comment or an unknown `#pragma` in front of a stray `)`, and for two of the bases also `]`, at every token gap and line end, or with the comment and the token up to four lines apart. 1486 of them compile and hold skipped text. The only fix whose result has a compiler error is RH7004, which `00-lead.md` already lists. No fix throws (one exception for RH4001 was the harness, which looked up the document the fix renames).
- 10 hand-written inputs, LF and CRLF: nested regions with one pair next to the text, RH7310 in front of, around, and behind the text, and ordering fixes that move a comment away from the text. None gives an error the input had not.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs`, class summary, last sentence | FC-031 | – | PR-introduced | "a fix that also removes the partner of a reported region directive asks `StandsNextToSkippedText` about both directives" does not hold for RH7310: it removes the `#endregion` of the reported `#region` and does not ask. Its behavior is right, because no token stands between its two directives | Limit the sentence to a partner that can stand in the trivia of another token, as for RH7303 |

Finding 1 is confined to an XML comment, so it reaches no compiled behavior, diagnostic, or rule metadata.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `GetDiagnosticsWithFixablePositionAsync`: withhold by position | the one trivia list, leading or trailing, that holds the first character of the reported span (`SyntaxTriviaUtilities.FindTrivia`) | `PrecheckPhase.SkippedText` (FMT-UNSUP-027) | same definition of the text (`SkippedTokensTrivia` of a token's own trivia, so none inside a documentation comment or on a directive's line); the span differs on purpose, as SHARED-FIX-021 states | ok |
| `StandsNextToSkippedText`: which list | leading when the trivia starts before its token, otherwise trailing; also right for a missing token, whose span is empty; `default` for a position on a token gives an empty list | `FindTrivia`, which chooses the list by the same comparison | agree | ok |
| `GetRemovableRegions` (RH7303) | the list of `#region` and the list of `#endregion` | the base filter, which sees the reported one only | the pair check covers the base filter; it stands in front of the look that threw | ok |
| RH7310, removes a partner too | the reported `#region` only | – | both directives lie in one gap; where the text stands in that gap together with the `#region`, the reported position decides | ok |
| Single fix, batch, document-order, and unregistered Fix All | the same filter: registration and `CreateFixAllProvider` | `CasingFixAllProvider` does not ask | its rules report on tokens | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A fix is withheld by its reported position next to skipped text | `ReihitsuCodeFixProviderBase.StandsNextToSkippedText`; used by the base and by RH7303 | one owner |
| Looks at skipped text for other decisions | `HeaderElementGapUtilities.HoldsSkippedText`, `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText`, `UsingDirectiveOrderingSafety`, `RH3001NotOperatorShouldNotBeUsedCodeFixProvider`, `CommentBlockLines`, `PrecheckPhase.SkippedText` | not copies of this policy; the first three are the cleanup `00-lead.md` holds |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CodeFixNextToSkippedTextTests`, the withheld cases | no fix at the marked positions | a registered action | `VerifyOfferedFixesAsync`: exact reported spans, the premise (skipped text, compiles), LF and CRLF, `Diagnose` and `Parse` | adequate; red before the change |
| The same class, the seven other sides | the fix stays offered: another token, the other list of the same token, a token position, text inside a region | no action, or another Fix All text | the same, and `VerifyFixAllAsync` with exact text | adequate |
| `FixAllNextToSkippedTextTests` | the withheld diagnostic stays, the others are corrected | another text, or a compiler error | `VerifyFixAllAsync`: exact text at three scopes, calls the provider directly | adequate; covers all three kinds of Fix All |
| `RH3201DirectiveBehindCommentTests.DirectiveThatIsAnErrorAlreadyDoesNotDecideAboutTheFix` | an error elsewhere does not decide | other offers than `[true, false]` | `VerifyOfferedFixes`; expected values unchanged | adequate; the input still has CS1040 (`05-test-implementer.md`) |

Visible output (check 10): the newly withheld fixes are demanded by the unchanged SHARED-FIX-003, or are withheld for a rare class (`sdd/policy.md`, *Code-fix coverage*). No rule page changes. Nothing is undecided.

## Failure classes dismissed

- FC-001, FC-002, FC-015, FC-016: checked in the tables above; siblings by the harness. FC-003: both sides are tested.
- FC-044: the guard looks at the kind of a trivia and models no error. FC-042: it also serves the fixes that never reach the precheck.
- FC-004, FC-005, FC-019, FC-020, FC-021: the change edits no text; it only withholds. FC-006, FC-007, FC-009: harness, nothing new is offered.
- FC-008: two comments in front of one text, and mixed documents, are tested.
- FC-046: one more pass over the list `FindTrivia` already walks, per diagnostic; no new growth. The cost tests passed (`04-implementer.md`).
- FC-017, FC-033, FC-034, FC-035: above; the issue's inputs are used as reported, in the mode that shows the defect.
- FC-032: `src/` is unchanged since the Release build and the focused runs on it.
- FC-018, FC-022 to FC-030, FC-036, FC-045, FC-010 to FC-014, FC-038 to FC-041, FC-043: no rename, rewrite, type, literal, formatter phase, or precheck is changed. FC-037: no text-only claim is made.
- Matrices for every change: no token is removed, no gap is joined, no node is handled anew.

## Architecture findings

_None._ The decision has one owner.

## Hints

_None._

## Follow-up candidates

_None_ beyond those in `00-lead.md`. RH7004 next to skipped text is confirmed again, for `)` and `]`, single fix and Fix All; damages user code, `no corpus hit`.
