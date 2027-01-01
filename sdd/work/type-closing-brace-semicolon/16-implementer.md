Role: implementer
Commit: 40533e6
Verdict: tests pass

Repair round 2, finding 1 of `14-auditor.md`. The repair was derived from the finding and RH3108-005; it matches the finding's suggested change.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3108…CodeFixProvider.cs` | `GetRemovalSpan` takes the end of the whitespace behind the semicolon from `AdjacentTokenSpacingUtilities.GetWhitespaceRunBehind`; its own loop is deleted. The semicolon is passed as a token instead of a span, which the owner needs | RH3108-005, RH3108-006 |

## Policy owners
- Whitespace behind a token on its line: `rg -n 'GetWhitespaceRunBehind\(' src -g '*.cs'` finds one definition, in `AdjacentTokenSpacingUtilities`, called there and by the fixes of RH6005, RH6021, and now RH3108.
- `rg -n 'char\.IsWhiteSpace|SyntaxFacts\.IsWhitespace' src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core -g '*.cs'` finds no loop left in the RH3108 fix.
- Whitespace-only gap in front of the semicolon: unchanged, `FormattingTextAnalysisUtilities.IsWhitespaceOnly`.

## Production diff size
Run: 7 files changed, 238 insertions(+), 3 deletions(-). Round: 1 file changed, 13 insertions(+), 19 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
Debug.

| Command | Result |
|---|---|
| `scripts/test.sh --project analyzer`, `~RH3108` | 141 passed |
| `scripts/test.sh --project architecture` | 375 passed |

No test was red before the change: decision 13 adds none for this input. `scripts/apply-fix.sh RH3108`, each fixture under LF and CRLF, with a class whose semicolon starts its own line:

| Behind the semicolon | Result |
|---|---|
| U+FEFF, U+001A, U+00A0, or two spaces, then a line break | The whole line goes |
| U+FEFF at the end of the file | The whole line goes |
| U+FEFF, then `class B;` | The declaration stays on its line, in the semicolon's column |
| A tab | No fix offered (SHARED-FIX-015), as before the change |

With the semicolon on the brace's line, U+FEFF behind it stays as written, as decision 6 states.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
