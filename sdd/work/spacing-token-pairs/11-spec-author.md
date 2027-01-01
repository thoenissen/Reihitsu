Role: spec author
Commit: 0a64cc6
Verdict: text written

Repair round 1, findings 1 and 2 of `10-spec-checker.md`, on the third batch of answers. The prompt carried no intended fix beyond the maintainer's answers, no suspected cause, and no hoped-for verdict.

## Changed requirements
_None._ No spec changed: RH6009-002 and RH6027-002 already state what the two removed sentences said.

## What changed
- **Finding 1 (a)**: `sdd/changes/2027-01/spacing-rules-cover-token-pairs.md`, *Decisions*, has a third batch with the code-fix title `Fix range operator spacing` of RH6027.
- **Finding 1 (b)**: *Decisions* now names the title and message of RH6027 (first batch), the title and message and the code-fix title of RH6026 (second batch), and the texts of the seven rule pages (third batch), the two removed sentences included. Its introduction says three batches.
- **Visible output changes**, *The texts of the new rules and the rule pages*: two tables quote the "Description" and "How to fix it" texts, for the pages of the five existing rules before and after.
- **Finding 2**: the sentence about an interpolated string is off `documentation/rules/RH6009.md`, and the paragraph about a spread element and a slice pattern is off `documentation/rules/RH6027.md`. Nothing else on the pages changed.

Finding 3 needs nothing (decision 15).

## Examples for the tests
_None._

## Examples checked
No example changed. A script compared the 12 rows of the two tables with the files: every new text stands on its page in the working tree, and every old one on its page on `origin/main`.

Run at the same time, Release, `--no-build` (no C# file changed since the build):

- `scripts/test.sh --no-build --project architecture`: "Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375, Duration: 1 m - Reihitsu.ArchitectureTests.dll (net11.0)"
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RuleDocumentation|FullyQualifiedName~AnalyzerPackageMetadata"`: "Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13, Duration: 13 s - Reihitsu.Analyzer.Test.dll (net11.0)"

## Output questions
_None._

## Internal choices
- The change doc quotes the page texts instead of only summarizing them, because `sdd/README.md` asks for each visible change before and after. Alternative: keep the one-sentence summary.

## Follow-up candidates
_None._
