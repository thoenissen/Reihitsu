Role: cleaner
Audited commit: e2b27d4a424cb20b03592a9d665adf96c3a6d176

The prompt named the finding to fix (10-auditor.md, finding 2) and carried no suspected cause or hoped-for verdict.

## Change

`UsingDirectiveOrderingRewriter.cs`: the `<param name="firstLeadingTriviaPrefix">` text of `RestitchTrivia` now reads "The leading trivia that the first position starts with, the header included". `CreateLeadingTriviaOfLaterDirective`, which receives the same value from `RestitchTrivia` and which the finding names as carrying the same older text, got the same wording. No code changed.

## Proof

- `scripts/format.sh` on the file: formatted 0 of 1.
- `scripts/build.sh`: 0 warnings, 0 errors.
- No tests run: the diff is documentation trivia only.
- `TEXT-ONLY PROOF: PASS — base=e2b27d4 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
