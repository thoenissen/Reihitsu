Role: test implementer
Commit: 2d3637ce
Verdict: tests written

Repair round 1, for finding #1 of `06-auditor.md`. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict to ignore. The auditor's suggested comparison (`position >= openBrace.Span.End`) is a suggestion for the implementer; the tests assert only the behavior SHARED-ATTR-012 states (no fix while an enclosing brace is missing), not any implementation.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Formatting/RH5505ClassAttributesMustFollowPlacementRulesAnalyzerTests.cs`, next to `NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBrace`, each with LF and CRLF `DataRow`s, on the existing helper `VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(…, scope => scope.OpenBraceToken)`. The helper's shape assertions (the namespace's opening brace is missing, it is the only missing brace among the list's ancestors, the namespace starts before the list) and its "one diagnostic, on the list" assertion pass for every fixture; each run fails only at `Assert.IsEmpty(result[0].Actions)`, the finding's difference (fix offered, should be withheld).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBraceAndTheListStartsTheNextLine` (`namespace N` / `[Serializable] internal class C` at column 0) | RH5505-004, SHARED-ATTR-012 (FC-003 boundary) | enclosing-brace helper | **fails** (LF, CRLF) |
| `NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBraceAndTheListStandsOnTheNamespacesLine` (`namespace N [Serializable] internal class C`) | RH5505-004, SHARED-ATTR-012 | enclosing-brace helper | **fails** (LF, CRLF) |
| `NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBraceAndItsLineEndsInAComment` (`namespace N // c`, list at column 0 next line) | RH5505-004, SHARED-ATTR-012 (FC-004/FC-019 trivia in the gap) | enclosing-brace helper | **fails** (LF, CRLF) |
| `NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBraceAndAnInlineCommentPrecedesTheList` (`namespace N /* c */ [Serializable] …`) | RH5505-004, SHARED-ATTR-012 (trivia in the gap) | enclosing-brace helper | **fails** (LF, CRLF) |

Run on head 2d3637ce: 8 failed (the four new tests × LF/CRLF), 2 passed (the existing indented-list test, LF/CRLF, the other side of the boundary).

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Namespace missing `{`, list's `[` at the missing brace's position (four shapes above) | LF, CRLF | code-fix path (analyzer reports, then registration) | reproduced | observed: one action registered; expected: none (SHARED-ATTR-012) |
| Namespace missing `{`, list indented on the next line (existing test) | LF, CRLF | code-fix path | holds | withheld |

## Not covered, and why

- **The other side of the boundary** (list with leading trivia, so it starts after the missing brace) is already pinned by `NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBrace` (indented list). A comment line in front of `[` (leading trivia of `[`) moves the list's start the same way as indentation; no extra test.
- **RH5507, RH5509, RH5521, RH5525** (the other rules whose target can be a namespace member): one call site. `rg -n "HasUnusableEnclosingScope|TryGetEnclosingBraces" src --include=*.cs` shows `HasUnusableEnclosingScope` is a `private static` member of `TargetAttributePlacementCodeFixProviderBase`, called once (line 303, in the registration check), and it reads `SyntaxIndentationUtilities.TryGetEnclosingBraces`; `rg -l ": TargetAttributePlacementCodeFixProviderBase" src` lists all five providers as derived from that base. No override, no switch to other helpers; the target kind only decides which list the analyzer reports, not the guard.
- **Other scope kinds with a missing opening brace** (block, type, enum, accessor list, switch, initializer): the auditor's parse check shows none puts an attribute list at the missing brace's position, so no fixture of the boundary exists for them; the existing cell-5 tests stay.
- **A missing closing brace at the boundary**: a descendant list always ends before the closing brace; already covered by `NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace`.
- **Directive in the gap**: a directive between `namespace N` and `[` is leading trivia of `[`, so it is the indented-list side of the boundary, already held.
- **Idempotency / Fix All**: no fix is expected, so there is nothing to converge.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5505ClassAttributesMustFollowPlacementRulesAnalyzerTests.NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBrace"
```

## Follow-up candidates

_None._
