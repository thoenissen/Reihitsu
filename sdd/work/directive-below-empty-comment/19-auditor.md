Role: auditor
Commit: 75abc61c2af8136384c36530bfef83c64b62afea
Verdict: findings

## Scope
Repair delta: `c64b1ce2c7d7789d0b21ec4155f538f3638c77bc` to head `75abc61c2af8136384c36530bfef83c64b62afea`. `origin/main` is `0aabc44b78e88d7ecf2ffe66cc9b58f5d5e6fbfe`, equal to `git ls-remote`, and merged. The delta is what handovers 16 to 18 describe: RH3201-010 in the spec and one XML summary. `TEXT-ONLY PROOF: PASS — base=c64b1ce head=75abc61 — 7 changed file(s) (6 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`. No test changed. The scope did not grow. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member it lists has a conditional directive between the two tokens and falls under the permission |
| 2 | closed | The summary of `KeepsDirectiveValid` is unchanged since 15-auditor.md |
| 3 | closed | Every member it lists is permitted either way; the paragraph names no span of excluded code any more |
| 4 | closed | The sentence is gone; the paragraph counts the end of the file as a token |

The hint of 15-auditor.md is taken up in the summary of `KeepsTheTokensApart`; the new sentence carries the gap of finding 5.

No offered fix was found whose result does not compile. Finding 5 is a statement of the spec that the code does not follow; the code's output is safe and, with unchanged tokens in `KeepsTheTokensApart`, equal to `main`'s.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | `sdd/specs/analyzer/RH3201.md`, RH3201-010, second and third paragraph and `Why:`; summary of `KeepsTheTokensApart` ("a conditional directive between the two tokens") | FC-001, FC-020, FC-031 | #3 | same requirement | The permission covers only a conditional directive between the two tokens, and the third paragraph says that without one the fix is offered. `#endregion` has the same effect: without the comments it is misplaced, its region stays open, and the compiler rejects the next `#elif`, `#else`, or `#endif` (CS1038). Excluded code is then read, and the code withholds the fix for every comment between the two tokens (counterexample and members below) | Text only, refuse by the cause: let the permission cover any directive between the two tokens, since which code the compiler reads depends on more than the conditional ones. Drop the general promise in the third paragraph, or limit it to what the examples show, and say the same in the summary. Examples 6 to 8 stay true. No production change and no test: the class is rare |

### Finding 5
```csharp
class C
{
    void M(int a)
    {
#if !NEVER
        #region r
        a++; /** */ /** */ #endregion
        a--;
#else
        a -= 2;
#endif
        a--;
    }
}
```

It compiles. Only `#endregion` stands between `;` and `a`. By the third paragraph the fix is offered for the first comment and withheld for the last one. `scripts/apply-fix.sh RH3201`, LF and CRLF: `no-fix-offered`, text unchanged. Without both comments, `scripts/compile-fixture.sh` reports CS1040 for `#endregion` and CS1038 for `#else` and `#endif`.

Class: the directive between the two tokens, when it is not a conditional one, and what follows it. Every input compiles; each was run under LF and CRLF, each with an active `#if !NEVER` around it unless stated.

| Member | Result |
|---|---|
| `/** */ /** */ #endregion`, then `#else` or `#elif X` with excluded code | none offered: fails |
| The same in an inner group, excluded code in the `#else` of an outer group of the same member | none offered: fails |
| The same behind the `}` of a method, excluded member in the `#else` | none offered: fails |
| `/** */ /** */ #pragma …` with `#endregion` on the next line, excluded code in the `#else` | none offered: fails |
| `/** x */ /** */ #endregion`, excluded code in the `#else` | not offered, although the result of the single removal keeps `#endregion` valid: fails |
| `/** x */ #endregion` with `//` on the line after it, excluded code in the `#else` | not offered, although removing the `//` changes no directive: fails |
| `/** */ /** */ #endregion` with an empty `#else`, without an `#else`, with a later group of its own, without any group, or with a `#region` … `#endregion` pair directly behind it | first offered, last stays: holds |
| `#region`, also nested in another region, also with its `#endregion` on the next line; `#pragma`, `#nullable`, `#line`, `#warning`, each with excluded code in the `#else` | first offered, last stays: holds |
| `/* b */ /// c`, `/* */`, `//`, and `#endregion` on lines of their own, excluded code in the `#else` | one offered, one stays: holds, because the line break of `/// c` stays in the comparison |

Not run: `#error`, which never compiles, and `#define` and `#undef`, which stand only in front of the first token, where `KeepsTheTokensApart` compares nothing.

18-spec-checker.md states that a comment the code withholds beyond the prohibition always has a conditional directive between the compared tokens; this input refutes it.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH3201-010, permission: may the fix be withheld although the single removal is safe | spec: a conditional directive between the two tokens; code: any difference of the tokens the parser reads in the innermost member once all comments between the two tokens are gone | the parser's directive stack, which holds regions as well as conditional groups | differs for `#endregion` | finding 5 |
| RH3201-010, prohibition | first directive behind the comment, parsed on the exact result | the parser | same; tokens unchanged since 08-auditor.md | agrees |

## Policy ownership
_N/A — the repair changes no code; the owners in 08-auditor.md are unchanged. RH3201-005 and RH3201-007 refer to RH3201-010 and restate nothing of it._

## Assertion adequacy
_N/A — the repair adds and changes no test. The existing tests and their summaries agree with the restated requirement; they pin offers and refusals that the examples show or the permission allows._

Visible output (check 10): no expected value and no rule page changed.

## Failure classes dismissed
- FC-037 — the proof line above, not a `grep`.
- FC-002, FC-003 — the end of the file as a token agrees with the code, which compares the end-of-file token when the comment belongs to it.
- FC-017, FC-033 to FC-035 — no test and no expected value changed.
- All others — they need changed compiled code, and the repair changes none; 08-auditor.md and 15-auditor.md hold.

## Architecture findings
- `KeepsTheTokensApart` through `RewriteParseUtilities.ParsesAsWritten`, and the text of RH3201-010, both state when the comments between two tokens decide which code is read. Finding 5 shows them disagreeing. It repeats the class of #3, which repeats #1, so `squad/findings.md`, *A repeated class is an architecture signal*, applies. Decision 10 refused by a cause that is too narrow: the kind of the directive between the two tokens is itself a cell.

## Hints
_None._

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
