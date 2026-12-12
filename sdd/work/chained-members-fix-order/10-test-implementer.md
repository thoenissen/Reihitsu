Role: test implementer
Commit: 8204678e6c1768770a80a175f291b39a403c24c2
Verdict: tests written

Repair round 1, auditor finding #1 (09-auditor.md), decision 6 of `00-lead.md`. My prompt named no intended fix, suspected cause, or hoped-for verdict beyond the cell to pin. The expected output is the one `origin/main` (5d87933) gives. I confirmed it twice. First, `scripts/apply-fix.sh RH5412` on both fixtures in an `origin/main` worktree, LF and CRLF: `fixed`, with a single-line result ending in one line break. Second, the new test copied into that worktree, where all 4 cases pass. The worktree has since been removed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5412 `VerifyWhitespaceBehindTheSemicolonAtTheEndOfTheFileGoesWithItWhereTheLineDoesNotBeginWithAMember`, "Using directive" LF/CRLF: `using System; class A` / `{` / `} // note` / `;   ` (end of file, no final line break) → `using System; class A; // note` + line break | SHARED-EMPTY-006, SHARED-EMPTY-011 (FC-001, FC-002) | `VerifyCodeFixWithEndOfLine` (exact text, re-analysis, raw application) | fails at head: the result ends in `   ` instead of the empty line behind the comment's line break |
| Same test, "Comment tail" LF/CRLF: `/* x` / ` */ class A` / `{` / `} // note` / `;   ` → `/* x` / ` */ class A; // note` + line break | SHARED-EMPTY-006, SHARED-EMPTY-011 (FC-001, FC-002) | `VerifyCodeFixWithEndOfLine` | fails at head, same difference |

All 4 cases fail at head on exactly that expected-versus-actual difference (`-` empty, `+   `), never on a compile or harness fault. The sources are built by string concatenation, not raw literals, so the trailing whitespace and the missing final line break stay exact.

## Scenarios (bug fix)
_Not a bug-fix reproduction; repair cell only._

## Not covered, and why
- Other prefixes of the class (an own-line `/* */` ending on the declaration's line, `#pragma` or `#nullable` in the gap, `namespace N;` on the chain's line). The auditor traced all of them to the same `null` column branch: `ApplyCodeFixAsync` passes the column to `RemoveSemicolonBehindClosingBrace`, and from there `BuildTriviaBehindRemovedSemicolon` → `IndentLineStart`. One call site serves every prefix, so a separate case per prefix proves nothing extra. The test covers the two counterexamples the finding names.
- RH5413–RH5416 and RH5418 share `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` with RH5412, as 05-test-implementer.md states, so they get no own cells.
- Non-EOF cells: there SHARED-EMPTY-011 or SHARED-EMPTY-009 withholds the fix. The existing tests named in 05-test-implementer.md (*Existing pins kept unchanged*) pin those.

## Commands
```shell
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyWhitespaceBehindTheSemicolonAtTheEndOfTheFile"
```

## Follow-up candidates
_None._
