Role: spec author
Commit: dd4e2b2
Verdict: spec written

Repair round 2: finding 1 of `10-spec-checker.md`. No normative sentence, example, or visible output of the rules changed. The prompt carried no intended fix or hoped-for verdict.

## Changed requirements

No requirement changed. The finding, re-derived from RH5127-001 (a list is multi-line by a line break between two arguments or inside one, not by one next to a parenthesis), is corrected in all three places:

- `documentation/rules/RH5127.md`, *Description*, second sentence
- `sdd/specs/analyzer/RH5127.md`, overview
- `sdd/changes/2027-01/attribute-argument-lines.md`, RH5127 bullet under *What*

Found in the one reading of both pages and both overviews, and corrected:

- RH5126 overview and the RH5126 bullet of the change doc: they claimed every first argument below the opening parenthesis. RH5126-002 excludes one behind a comment, a directive, or disabled text.
- Both overviews and the sentence on the fix in the change doc: "keeping the code of each argument" had no limit. RH5127-004 removes joined line breaks and formats an argument that has no room.

The RH5126 page is unchanged. Its one exception, a comment or a directive, is in the general notes, which own it.

## Examples for the tests

_None._ No example changed.

## Examples checked

No spec example changed. These inputs check the changed sentences; all compile (`scripts/compile-fixture.sh`). `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF:

| Input | RH5127 | RH5126 |
|---|---|---|
| `[A(⏎1, 2)]` | not reported | reported |
| `[A( // c⏎1, 2)]`, `[A( // c⏎1)]`, `[A(⏎#pragma warning disable CS0168⏎1)]` | not reported | not reported |
| `[A(1, 2⏎)]`, `[A(1,⏎2)]` | not reported | not reported |
| `[A(1, 2,⏎3)]`, `[A(1, new[]⏎{⏎2⏎})]`, `[A(new[]⏎{⏎2⏎}, 3)]` | reported | not reported |

RH5101 reports `F(⏎1)` and not `F( // c⏎1)`, so "as RH5101 does for a call" holds in the change doc.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed, 0 failed.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The page names where the line break stands and does not list the layouts that are not reported. Alternative: name a line break next to a parenthesis as an exception, which `create-rule-doc` rules out.

## Follow-up candidates

None beyond those in `00-lead.md`.
