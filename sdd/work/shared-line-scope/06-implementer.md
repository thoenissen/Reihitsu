Role: implementer
Commit: 3c98ac0
Verdict: #1773: tests pass; #1443: test disputed

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict. Production code changed only in `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs`. The commit that holds the change is the one this handover is committed with.

## thoenissen/Reihitsu#1773

### Changes

None. The keep-side tests passed on 3c98ac0 and still pass. The list of fixes in SHARED-FIX-007 (*The fixes it applies to*) matches the callers of `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`, and the change below is reached only through that method. `SeparateMemberAsync` (SHARED-ATTR-026) explicitly does not separate the closing brace. Fixes outside the list do not reach the helper.

### Policy owners

See #1443.

### Production diff size

See *Whole run*.

### Deleted special cases

_N/A._

### Tests run

See *Whole run*.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1443

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | New private `GetClosingBracesToSeparate(member)`. It collects the closing brace of the member's list (a `BaseTypeDeclarationSyntax`, including an extension block, or a `NamespaceDeclarationSyntax`) when that brace is the token directly behind the member's last token across a gap on one line of the text (`TokenGapUtilities.HasLineBreakBetween`). It then continues outward while the next token is the closing brace of the owner's parent and the gap is on one line. | SHARED-FIX-007 (*The closing brace of the list*), RH5417-003 |
| same | `BreakGaps` takes a new `separatesClosingBraces` flag. When the flag is set, it ends the member's last line with the same trailing trivia it already writes for a sibling member. It gives each collected brace `CreateLineStartLeadingTrivia` with the whitespace of the line where the brace's owner starts (`Parent.SpanStart`, which is the first attribute list where one exists). Every brace except the last also gets a line-end trailing trivia. The tokens outside the member are now replaced through one dictionary, not through the previous two-token array. | SHARED-FIX-007 |
| same | `FormatMemberOnLinesOfItsOwnAsync` passes `separates` for the flag, so the brace moves only where the chain's line begins with a member. `SeparateMemberAsync` passes `false`, so the attribute-placement fixes keep the brace (SHARED-ATTR-026). Summaries of `FormatMemberOnLinesOfItsOwnAsync` and `BreakGaps` updated (FC-031). | SHARED-FIX-007, SHARED-ATTR-026 |

### Policy owners

- `rg -n "FormatMemberOnLinesOfItsOwnAsync" src` finds a single owner of the shared-line separation in code fixes, `BlankLineCodeFixUtilities` (`BreakGaps`). Its callers are the providers and bases listed in SHARED-FIX-007.
- `rg -n "CloseBraceToken" src/Reihitsu.Analyzer.CodeFixes/Core` finds `TrailingCommaCodeFixHelper` (unrelated: initializer braces) and the new method. No private copy of a closing-brace separation exists in the code fixes.
- `rg -ln "SHARED-FIX-007" src` finds Core utilities and providers that cite the requirement for other clauses. None of them separates a list's closing brace.

### Production diff size

See *Whole run*.

### Deleted special cases

_N/A._

### Tests run

See *Whole run*.

### Disputed tests or scope

- **Test:** `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyContainingClosingBraceThatStaysBehindABlockCommentOnItsLineKeepsTheFix` (LF and CRLF). This is an existing test, tagged SHARED-EMPTY-009, that the run did not change.
  - **What it asserts:** input `namespace N⏎{⏎    class {|RH5412:A|}⏎    {⏎    } /* note */; }` gives `class A; /* note */ }`. The namespace's closing brace stays behind the comment on the converted class's line.
  - **What the specs say:**
    - The new SHARED-FIX-007 (*The closing brace of the list*) applies to the RH5412 fix. The brace is the closing brace of the namespace whose list holds the changed member. It is the token directly behind the member's last token `;`, across a gap on one line that holds `/* note */`, and the chain's line `    class A` begins with a member. So the brace MUST get its own line in column 0, with the comment staying behind `;` (*A comment in the gap*). With this change, the output is `    class A; /* note */⏎}`, and the test's diff shows only that brace.
    - SHARED-EMPTY-006 (*Behind the semicolon*) says that what stood behind the semicolon "stays behind what precedes it on its line" when the removal does not put it at the start of a line. Only a next member is named for SHARED-FIX-007 separation.
    - The `Why` of SHARED-EMPTY-009 argues that writing the brace in its own column would require laying out the containing declaration.
    - The spec diff of this run did not touch `sdd/specs/shared/empty-type-declarations.md`, so the two specs now disagree on this input.
  - **Why they disagree:** the test implementer's search for affected tests (05, regex `[;}]\s+(/\*…\*/)?\}+;?`) does not match whitespace between the comment and the brace, so this test was not found.
  - **Choice for the lead:** either the spec author amends SHARED-EMPTY-006/-009 to defer to SHARED-FIX-007 for the list's closing brace and the test implementer updates this expected output, or the run states an exception for the empty-type fixes and I add a guard for it. I implemented SHARED-FIX-007 as written and did not change the test.
  - **Visible output in question:** `class A; /* note */ }` becomes `class A; /* note */⏎}` for RH5412 to RH5416 and RH5418 on this rare shape.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

### Production diff size

`git diff --shortstat 3c98ac0 -- src`: 1 file changed, 84 insertions(+), 18 deletions(-). No new type. One new private method (`GetClosingBracesToSeparate`) and one new parameter on the private `BreakGaps`. No public member changed.

### Tests run

- `scripts/build.sh --configuration Debug`: 0 errors. The one warning (S8970, a null-forgiving operator I wrote) is fixed by removing the operator.
- `scripts/format.sh src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs`: formatted 0 of 1 file(s).
- The three focused commands of `05-test-implementer.md`, merged into one filter: `Passed! - Failed: 0, Passed: 89, Total: 89`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Failed! - Failed: 2, Passed: 16579, Total: 16581`. Both failures are the disputed RH5412 test (LF and CRLF).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5412|FullyQualifiedName~RH5417|FullyQualifiedName~SharedLine"` (after the last comment-only edit): `Failed: 2, Passed: 423, Total: 425`. The two failures are the same disputed test.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 302, Total: 302`.
