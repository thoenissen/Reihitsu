Role: implementer
Commit: 923e534
Verdict: tests pass

Every red test of `10-test-implementer.md` passes, and no test I ran is red. No assertion was changed, and no class of inputs is left to refuse. `08-spec-author.md` names causes for F1 and F2; I read them as claims and checked them in the code. The prompt carried no intended fix.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `KeptDocumentationComments.cs` | F1: the refusal of gaps with a possible directive is gone, so such comments are laid out as ordinary ones everywhere. `IsBlankLineBelowBraceRequiredForDirective` reads the comments behind a brace as parsed, for the one check that depends on it | FMT-DOC-014, SHARED-BLANK-011 |
| `BlankLineTokenCleanupRewriter.cs` | The removal below an opening brace uses that check. The second removal, directly before a token, no longer touches the blank lines behind an opening brace, which the first has already decided | SHARED-BLANK-011, FMT-BLANK-007 |
| `DocumentationCommentFormattingPhase.cs` | 1A: when a comment moves off a brace's line, the blank lines directly below that line go, through the blank-line phase's own method | FMT-BLANK-007 |
| `UsingDirectiveOrderingRewriter.cs` | F2: without a documentation comment that stays in front of the type, every documentation comment behind the directive moves above it | FMT-USING-006, FMT-DOC-015 |
| `UsingTrailingTriviaBuilder.cs` | 2B: where whitespace stood on either side of a moved comment, only the whitespace behind it stays | FMT-USING-006 |
| `sdd/formatter-architecture.md` | The paragraph on kept comments and the row of the documentation-comment phase | |

## Policy owners

- `rg -n "IsBlankLineRequiredForDirective" src -g '*.cs'`: SHARED-BLANK-011 is still decided only in `TokenGapAnalysis`; the new method only hands it the parsed trivia.
- `rg -n "RemoveBlankLinesBelowOpeningBrace" src -g '*.cs'`: one method, called by the blank-line phase and now by the documentation-comment phase (private to internal).

## Production diff size

- This round, `src`: 5 files changed, 159 insertions(+), 75 deletions(-). No new type.
- Run: 22 files changed, 1107 insertions(+), 665 deletions(-).

## Deleted special cases

The run declares no shape unsupported. The known limit of `06-implementer.md` (decision 10) is gone with its refusal in `TrySettleLeadingTrivia`; no limit has to be specified.

## Tests run

All in Debug, on the committed code:

- `--project formatter`, 216 classes (the four of `10-test-implementer.md`, every class the run changed, and every class about documentation comments, blank lines, or using directives): 8786 passed.
- `--project analyzer`, 61 classes chosen the same way, the three of `10-test-implementer.md` included: 3777 passed.
- `--project architecture`: 367 passed.
- The build has no warning.

A first version failed two rows of an existing test: in `{ /** a */ /* b */ /// c`, a blank line, `#region`, then `}`, the blank line was removed and the directive no longer compiled. The second change in `BlankLineTokenCleanupRewriter.cs` repairs it, and the fixtures below now cover empty bodies.

### Generated shapes

10384 fixtures, one shape per file: 11 comment sequences (both forms, two to five comments, several spaces, a comment over two lines), 59 positions (statements, members, using directives, list elements, switch sections, accessors, queries, braces with and without content, the end of the file), and 16 followers (comment lines, blank lines, `#pragma`, `#region`, `#if` with active and disabled code). All inputs compile.

- `scripts/format.sh` twice: no second run changes a file. The same under CRLF, with the same output.
- `scripts/compile-fixture.sh`: all outputs compile. No comment and no directive is lost.
- 1188 fixtures are refused as unsupported syntax and stay unchanged, the same with ordinary comments.
- Against a copy with ordinary comments, the output differs only where a comment documents a declaration, or would document one behind sorted directives; in front of the closing brace of an accessor (FMT-STRUCT-012); and where SHARED-BLANK-011 keeps the blank line below a brace.

## Open output questions

Not decided here. All outputs are stable.

1. `using System.Text;    /** a */ // b`:
   - Repaired code: `/** a */` above `using System.Text; // b`, with one space. This is option A for the example, but as a side effect: the whitespace **behind** the moved comment stays. `using System.Text; /** a */    // b` therefore gives `using System.Text;    // b`, with four spaces. Option A in general, or option B, needs a small change in `UsingTrailingTriviaBuilder.RemoveComments`.
   - `main`: `/** a */ // b` on its own line above `using System.Linq;`, the first directive.
2. `{ /** a */ /* b */ /// c` behind the brace of a type, a blank line, then `// d` or a directive, in front of a member:
   - Repaired code and `main` give the same: `/** a */ /* b */` stays behind the brace, `/// c` goes onto its own line, and the blank line is removed.
   - With a real directive the output compiles: checked with `#pragma` in a class and with `#if` in an enum. `/// c` then starts its line, so the directive below it is valid.

## Disputed tests or scope

- The documentation-comment phase now calls a method of the blank-line phase. The spec reads the line below the brace on the source, and only this phase still sees the source.
- Test gap, for the test implementer: no test holds `{ /** a */ /* b */ /// c`, a blank line, and `#pragma` or `#if` in front of the `}` of an empty body. The `#region` form is covered. The fixtures give the right output.

## Architecture findings

_None._

## Follow-up candidates

_None._
