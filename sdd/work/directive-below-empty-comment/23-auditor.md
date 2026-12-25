Role: auditor
Commit: 092bcffd8f750f52a6a9c45f3205283741912d0b
Verdict: pass

## Scope
Repair delta: `75abc61c2af8136384c36530bfef83c64b62afea` to head `092bcffd8f750f52a6a9c45f3205283741912d0b`. `origin/main` is `0aabc44b78e88d7ecf2ffe66cc9b58f5d5e6fbfe`, equal to `git ls-remote`, and merged. The delta is what handovers 20 to 22 describe: RH3201-010 in the spec and one XML summary. `TEXT-ONLY PROOF: PASS — base=75abc61 head=092bcff — 7 changed file(s) (6 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`. No test changed. The scope did not grow. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member has a directive between the two tokens, so the permission covers it |
| 2 | closed | The summary of `KeepsDirectiveValid` is unchanged since 15-auditor.md |
| 3 | closed | As #1; the paragraph names no span of excluded code |
| 4 | closed | The sentence is gone |
| 5 | closed | The permission covers a directive of any kind; the general promise in the third paragraph is gone; the summary of `KeepsTheTokensApart` says the same. The finding's input was run again: `no-fix-offered`, which is now permitted |

## Findings
_N/A — no finding._

Whether the permission leaves another cell open (the class of #1, #3, and #5) was traced from the cause, not from a list. `KeepsTheTokensApart` removes only comments between the two tokens and keeps whitespace and line breaks, and it compares only tokens and structure. So the comparison can differ in two ways only:

- the two tokens join, because nothing but comments separates them: RH3201-006;
- a directive is read differently. The removed comments can affect only a directive in the same gap, because a directive behind the next token does not depend on them. That directive stands between the two tokens, or in front of the end of the file: the permission, whatever its kind and whatever follows it.

A comment in front of the first token, behind the last one, or on a directive's own line leaves the method before the comparison.

Runs with `scripts/apply-fix.sh RH3201`, LF and CRLF, each input compiles:

| Input | Result | RH3201-010 |
|---|---|---|
| Finding 5's input | none offered | permitted |
| `} /** */ /** */ #endregion` behind the last token of the file, excluded type in the `#else` | none offered | permitted |
| `} /** x */ #endregion`, `//` on the next line, same place | none offered | permitted |
| `a++; /** */ /** */`, line break, `a--; /** x */ #endif`: the directive is in the next gap | both removed | no directive between the tokens, fix offered |
| `return/** *//** */a;` with a directive in the next gap | none offered | RH3201-006 |
| `//` alone above `#region` and above `#endregion` | removed | offered |
| `/* */ /// c`, then `//`, then `#pragma` | converges, both removed | the first paragraph releases the `//` once `/* */` is gone |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH3201-010, permission | spec: any directive between the two tokens, or in front of the end of the file; code: any difference of tokens once all comments of the gap are gone | the parser's directive stack | the code withholds a subset of what the spec permits, by the trace above | agrees |
| RH3201-010, prohibition | first directive behind the comment, parsed on the exact result | the parser | tokens unchanged since 08-auditor.md | agrees |

## Policy ownership
_N/A — the repair changes no code; the owners in 08-auditor.md are unchanged. RH3201-005 and RH3201-007 refer to RH3201-010 and restate nothing of it._

## Assertion adequacy
_N/A — the repair adds and changes no test. The existing expected values agree with the restated requirement: each is shown by an example, demanded by the prohibition, or allowed by the permission._

Visible output (check 10): no expected value and no rule page changed.

## Failure classes dismissed
- FC-031 — the changed summary describes the code, for both reasons to withhold.
- FC-037 — the proof line above, not a `grep`.
- FC-001, FC-002, FC-005, FC-020 — the trace above: every kind of directive and the end of the file are covered.
- FC-017, FC-033 to FC-035 — no test and no expected value changed.
- All others — they need changed compiled code, and the repair changes none; 08-auditor.md and 15-auditor.md hold.

## Architecture findings
_None._ The permission is stated by the shared cause, a directive in the gap, so it no longer replays the parser comparison.

## Hints
- The permission is wider than its reason. `Why:` calls the code rare, but a lone `//` above a `#region`, `#pragma`, or `#if` is under the permission too, and that is common code. The code offers the fix there, and the spec examples of RH3201-009 and RH3201-010 and the tests of `RH3201DirectiveBehindCommentTests` pin offers above `#pragma`. A later narrowing of the fix is still judged by `sdd/policy.md`, *Code-fix coverage*. No finding: decision 11 chose this on purpose, and no output is affected.
- Third paragraph: "the first paragraph decides for each comment on the code that the fixes before it leave" leaves out the exception of SHARED-FIX-002, which it cites: a comment whose fix is withheld on the starting code stays in that application, also when an earlier fix releases it (`FixIsOfferedOnceTheDirectiveNoLongerNeedsTheComment`). No finding: SHARED-FIX-002 uses the same words, states the exception itself, and the permission allows the result.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
