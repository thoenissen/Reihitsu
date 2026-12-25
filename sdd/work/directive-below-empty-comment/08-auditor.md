Role: auditor
Commit: 9699d26aa27c26c14fc3d3aeb117ee2901d46c01
Verdict: findings

## Scope
Head `9699d26aa27c26c14fc3d3aeb117ee2901d46c01`; base `origin/main` `0aabc44b78e88d7ecf2ffe66cc9b58f5d5e6fbfe`, equal to `git ls-remote` and merged. Full audit. The diff is what the handovers describe; `scripts/lane-check.sh bug-fix`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The issue's defect is fixed. Neither finding is an unsafe fix: no offered fix was found whose result does not compile. #1 is a requirement this run wrote that the code does not meet; #2 is a wrong reason in a comment.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/specs/analyzer/RH3201.md`, RH3201-010, second paragraph; `RH3201CommentsMustContainTextCodeFixProvider.KeepsTheTokensApart`; `LastOfSeveralEmptyCommentsStays` | FC-005, FC-020, FC-017 | – | same requirement | The paragraph says that where one of several empty comments is enough to keep a directive valid, the fix for each is offered while another one stays. In front of a conditional directive with disabled code, no fix is offered for any of them (counterexample and members below) | Refuse the class, as the code does today, and say so: the spec states that several empty comments between code and a conditional directive on one line are each withheld when the code compiled would differ once all of them are gone, and a test row pins it. No production change is needed |
| 2 | low | `KeepsDirectiveValid`, XML summary: "a directive ends with its line, so the comment has no effect on a later one" | FC-031 | – | PR-introduced | The stated reason is false, although reading only the first directive is right. Removing `/** */` from `a++; /** */ #pragma warning disable CS0618` with `#pragma warning disable CS0169` and `#region r` on the next two lines gives CS1040 on all three directives (compiled) | State the reason that holds: an accepted directive leaves the compiler accepting the next one, so the comment can make a later directive invalid only together with the first |

### Finding 1
```csharp
class C
{
    void M(int a)
    {
        a++; /** */ /** */ #if NEVER
        a--;
#endif
        a--;
    }
}
```

compiles, and both comments are reported. `scripts/apply-fix.sh RH3201`: `no-fix-offered` under LF and CRLF, text unchanged. By RH3201-010 the first comment's fix is offered and Fix All leaves the second; `a++; /** */ #if NEVER` compiles.

Cause: `KeepsTheTokensApart` removes every comment between the two tokens at once. The `#if` is then misplaced and no longer opens a group (CS1040 and CS1028), so `a--;` becomes code and the tokens differ. RH3201-006 does not state this refusal; it says the requirement does not withhold where whitespace or a line break also separates the tokens. The method is byte-identical to `main`, so the output is not new. What is new is the requirement that contradicts it.

The withheld fix itself is allowed (`sdd/policy.md`, *Code-fix coverage*: rare class). Keeping it changes no output. Offering the fix would need a change to the guard that a rare class does not justify.

Class, each member run under LF and CRLF, each input compiles:

| Member | Result |
|---|---|
| `a++; /** */ /** */ #if NEVER` with disabled code; also with nothing between the parts, and with an active `#else` | none offered: fails |
| three `/** */` in front of it | none offered: fails |
| `/** */ /** */ #else` and `… #elif X` of an active branch, with disabled code | none offered: fails |
| `/** */ /** */ #pragma …`, with `#if NEVER` and disabled code on the next lines | none offered: fails |
| `/* */ /** */ #if NEVER`; `/** x */ /** */ #if NEVER`; `/** */ /** x */ #if NEVER`, with disabled code | none offered. Same cause. The result of the single removal compiles, so RH3201-005 is what the code misses here, on `main` as well |
| `#if NEVER` without code in the group; `#if !NEVER`; `#pragma`; `#region` | holds: Fix All leaves the last one |
| comments on lines of their own below `/* b */ /// c`, one or two lines, also with `/** d */` on the directive's line | holds |
| comments at the start of the directive's line, or the directive on the line below | holds: all removed |

`FixIsWithheldBetweenCodeAndAConditionalGroupWithDisabledText` covers one comment only. The rows of `LastOfSeveralEmptyCommentsStays` use `#pragma` only.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `KeepsDirectiveValid`: does the removal make a directive invalid | first directive behind the comment in the leading trivia of its token, in the re-parsed result | the parser, over the whole document | A probe outside the repository compared the guard with the CS1040 count of the whole result: every sequence of one to three of 13 pieces of trivia, 6 directive tails, 4 places, LF and CRLF; 95040 sources, 152352 diagnostics, 4464 withheld by this guard. No disagreement, and no offered fix whose result has a parse error | agrees |
| Comment in trailing trivia is not checked | the leading trivia of the comment's own token | the lexer: leading trivia starts accepting | same probe | agrees |
| Directive that is invalid already | `IsMisplacedDirective` before the parse | RH3201-010, "although it accepts that directive with the comment" | same probe, with an invalid directive in front of a valid one | agrees |
| `GetRemovalSpan` | the span the fix removes | the same method in guard and fix; branches as on `main` | one owner | agrees |
| `KeepsTheTokensApart`, unchanged, for several comments | all comments between the tokens | RH3201-010 decides for one comment alone | differs in front of disabled code | finding 1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A directive is invalid behind something on its line (CS1040) | `RH3201CommentsMustContainTextCodeFixProvider.IsMisplacedDirective` only; it reads the parser's diagnostic | one owner |
| Line required above a directive (SHARED-BLANK-011) | `IsBlankLineRequiredForDirective` in `Reihitsu.Core` | another question: a syntactic check for blank lines; not copied |
| Removal span | `GetRemovalSpan` | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The withheld cases of `RH3201DirectiveBehindCommentTests` | diagnostic reported, no fix | one registered action | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed`, LF and CRLF, two documentation modes; U+2028 on its own | adequate |
| `FixIsWithheldBetweenCodeAndAConditionalGroupWithDisabledText` | as above | as above | same | adequate for one comment; two missing (finding 1) |
| `EmptyCommentThatNoDirectiveNeedsIsReportedAndFixed`, `FixIsOfferedWhereTheDirectiveStaysValid` | exact result | any other text, or no fix | exact text, LF and CRLF | adequate |
| `LastOfTwoEmptyComments…`, `LastOfSeveralEmptyCommentsStays`, `CommentBetweenTwoRemovedCommentsStays` | each offered, Fix All leaves one, that one is withheld | another count, text, or offer | exact text for single fixes and Fix All | adequate for `#pragma`; no disabled code (finding 1) |
| `FirstOfTwoEmptyComments…`, `OnlyTheComment…`, `CommentThatIsReportedOnly…`, `FixIsOfferedOnce…`, `DetachingComment…`, `DirectiveThatIsAnErrorAlready…` | order of the fixes; released and later guards; earlier errors | another offer or text | exact text or the list of offers | adequate |
| `RH3201CommentsMustContainTextCodeFixCostTests` (3) | one registration grows linearly | ratio above 20 | `LinearCostVerifier` | adequate: four runs passed, ratios of the three measured ones 2.8 to 11.1 |

Visible output (check 10): every expected value follows from SHARED-FIX-003, SHARED-FIX-002, and RH3201-010. No rule page changed.

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-044 — the guard reads the parser's result on the exact text the fix writes; the probe covers both sides of the boundary.
- FC-004, FC-019, FC-021, FC-022 — the removal is unchanged; it takes only the empty comment and whitespace.
- FC-006 — no offered result with a parse error in the probe.
- FC-007, FC-008 — `DocumentOrderFixAllProvider` decides each guard on the changed code; pinned by the order tests.
- FC-009 — an offered fix always removes a comment.
- FC-010 to FC-014, FC-028, FC-029, FC-030, FC-032 — no formatter code changed and the fix formats nothing.
- FC-015, FC-016 — see *Policy ownership*; the sibling defect in RH5104 is already a follow-up candidate.
- FC-018, FC-023 to FC-027, FC-036, FC-045 — no rename, identifier, member kind, handled node, or type is read. Places in the code are covered by the tests and the probe.
- FC-033, FC-034, FC-035 — the reproduction is the issue's exact input, red before the change; expected values come from the spec.
- FC-037 — no text-only claim.
- FC-038 to FC-043 — no shape is declared.
- FC-046 — one parse per registration, only with a directive behind the comment; `KeepsTheTokensApart` already parses per registration. Measured linear.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
