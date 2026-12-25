Role: auditor
Commit: c64b1ce2c7d7789d0b21ec4155f538f3638c77bc
Verdict: findings

## Scope
Repair delta of rounds 1 and 2: `9699d26aa27c26c14fc3d3aeb117ee2901d46c01` to head `c64b1ce2c7d7789d0b21ec4155f538f3638c77bc`. `origin/main` is `0aabc44b78e88d7ecf2ffe66cc9b58f5d5e6fbfe`, equal to `git ls-remote`, and merged. The delta is what handovers 09 to 14 describe: RH3201-010 in the spec, one XML summary, and tests. `scripts/verify-text-only.sh` reports 1214 identical tokens for the code-fix provider, so production behavior equals the first audit's. The scope did not grow. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Second paragraph of RH3201-010 and 17 new test cases; every member it lists as failing is now specified as withheld and pinned. Finding 3 is a member it did not name |
| 2 | closed | The summary of `KeepsDirectiveValid` states the reason that holds: whether a directive behind the first one is accepted does not depend on the comment unless the first is affected too |

No offered fix was found whose result does not compile. Both new findings are statements of the spec that the code does not follow; the code's output is safe and equals `main`'s.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | medium | `sdd/specs/analyzer/RH3201.md`, RH3201-010, second paragraph; `KeepsTheTokensApart` through `RewriteParseUtilities.ParsesAsWritten` | FC-001, FC-020, FC-017 | #1 | same requirement | The paragraph withholds the fix wherever the compiler reads other tokens without the comments, anywhere in the file. The code compares only the innermost member declaration that holds both tokens. Where the code that is no longer excluded lies in another member or type, the fix is offered (counterexample and members below) | Spec only: limit the paragraph to the tokens of the innermost member declaration (a namespace is none; without one, the whole file) that holds the token in front of the comment and the token after it, and let the first paragraph decide otherwise. Add one row to `LastOfSeveralEmptyCommentsStays` for finding 3's input. No production change: the class is rare, and the first paragraph already withholds every single removal that breaks a directive |
| 4 | low | Same paragraph: "A comment that belongs to the last token of the file, as a `/* */` comment directly behind that token on its line does, has no token after it" | FC-002 | – | PR-introduced | A comment in front of the last token belongs to that token too, and has it after it. For `} /** x */ #if NEVER`, `int _a;`, `#endif`, `//`, `}` with `}` as the last token, the `//` is withheld, as the rest of the paragraph demands, but by this sentence it has no token after it. 14-spec-checker.md saw the wording and read it as "behind that token" | Say "a comment behind the last token of the file on its line" instead of "that belongs to" |

### Finding 3
```csharp
class C
{
#if !NEVER
    void M(int a)
    {
        a++; /** */ /** */ #if !NEVER
        a--;
#endif
        a--;
    }
#else
    void N()
    {
    }
#endif
}
```

It compiles. Without both comments the inner `#if` is misplaced (CS1040), so the first `#endif` closes the outer group, `#else` is an unexpected directive (CS1028), and `N`, which was excluded, is read as code. I showed this by putting a syntax error into `N`: the input still compiles, and the text without the comments reports the error. By the second paragraph no fix is offered for either comment. `scripts/apply-fix.sh RH3201`, LF and CRLF: the first comment is removed, the second is withheld. The result compiles.

Class: the place of the code that is no longer excluded, by the directive that becomes misplaced. Every input compiles; each was run under LF and CRLF.

| Member | Result |
|---|---|
| Inner `#if !NEVER` … `#endif` in `M`, `N` in the `#else` of an outer group | first of two offered: fails |
| The same with `/** x */` in front of the `#if` and the reported `//` on the line after it | offered: fails |
| The same with `/** x */ /** */`, the outer group around the types `C` and `D` | offered: fails |
| Misplaced `#endif` of an inner `#if NEVER` / `#else` group in `M`; `N` in the outer `#else`, or in an outer `#elif X` | first of two offered: fails |
| The same with `/** x */ #endif` and `//` on the next line | offered: fails |
| Both groups inside one member, for the misplaced `#if` and the misplaced `#endif` | none offered: holds |
| Misplaced `#endif` without an outer group, also with a later group in another member | all excluded code stays excluded; first of two offered: holds |
| Excluded code between two variables of a field declaration; excluded type or member directly behind the directive, comment in front of the last token or of the end of the file | none offered: holds |

The class repeats #1: the same decision, the comparison of tokens in `KeepsTheTokensApart` against RH3201-010. #1 named the members where one comment keeps its own group's code excluded; this one is an outer group.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH3201-010, second paragraph: does the compiler read other tokens without the comments | code: innermost member declaration that holds both tokens; spec: the whole file | the parser, over the whole file | differs for a group around several members | finding 3 |
| Comment on a directive's own line | tokens in structured trivia are exempt | "part of the directive" in the spec | same | agrees |
| Comment with no token on one side | `GetNextToken` and `GetPreviousToken`; the end of the file is a token only as the comment's own token | the end-of-file sentence | same, apart from the wording | finding 4 |

`KeepsDirectiveValid`, `IsMisplacedDirective`, and `GetRemovalSpan` have identical tokens to the audited 9699d26; 08-auditor.md holds.

## Policy ownership
_N/A — the repair changes no code; the owners in 08-auditor.md are unchanged._

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EmptyCommentsThatTogetherKeepCodeExcludedAreReportedWithoutACodeFix` | every diagnostic reported, none with a fix | one registered action | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | adequate |
| `FixIsWithheldForEveryCommentThatTogetherWithOthersKeepsCodeExcluded` (11) | the same, and Fix All leaves the comments while it removes another one | an action, or any other text | the same, then `VerifyFixAll` with exact text and markup for what stays | adequate |
| `LastOfTwoEmptyCommentsInFrontOfAGroupWithoutCodeStays` (2) | both offered, Fix All leaves the last, which is withheld | another offer or text | `VerifyFixAllLeavesTheLastComment` | adequate |
| `LastOfSeveralEmptyCommentsStays`, new row | as above for an active group | as above | same | adequate; no outer group (finding 3) |
| `FixIsOfferedWhereTheDirectiveStaysValid`, 2 new rows | the other side of the condition, exact result | no fix, or other text | exact text | adequate |

Visible output (check 10): the expected values equal `main`'s output, and RH3201-010 as amended by decision 8 gives them. No rule page changed.

## Failure classes dismissed
- FC-031 — the changed summary describes the code; confirmed against the parser behavior in 08-auditor.md.
- FC-037 — the production part of the delta is proven by `scripts/verify-text-only.sh`, not by a `grep`.
- FC-033 to FC-035 — the new expected values are the spec's examples or the unchanged input.
- FC-003 — both sides of the new condition have a test: disabled code against none, and a directive behind code against one on its own line.
- FC-005 — the paragraph covers comments and directives; the rest is finding 3.
- All others — they need changed compiled code, and the repair changes none; 08-auditor.md holds.

## Architecture findings
_None_ by structure. Finding 3 repeats the class of #1, so `squad/findings.md`, *A repeated class is an architecture signal*, applies.

## Hints
- `KeepsTheTokensApart` now carries the second paragraph of RH3201-010, but its summary names only the joining of the two tokens. The method is unchanged, so this is no finding; a reader who narrows it would see no hint of the directive case, which only the tests pin.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
