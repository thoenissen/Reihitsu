Role: spec author
Commit: 5b3be4fcd38da2db04531a4c62ab445d4512e647
Verdict: text written

Repairs finding #1 of `13-auditor.md` in `scripts/README.md`; no requirement, example, or rule page changes.

- `apply-fix.sh --config` (line 102): RH2010 joins the rules that use the limits the configuration file sets.
- The self-hosting scan (line 200): one test row per analyzer "that the scan does not exempt", without naming the rule, so ending the exemption leaves the line true. Compared with `AnalyzerNames` in `AnalyzerSelfHostingTests`, which leaves out exactly the exempted analyzers.

`scripts/verify-text-only.sh --base dc8f58bf8d22a074b21bba6496d260fe9d65ea82 --head worktree`:

```text
TEXT-ONLY PROOF: PASS — base=dc8f58b head=worktree — 3 changed file(s) (3 non-compiled, 0 C# comment/layout-only); xml-doc impact: none
```

## Changed requirements
_None._

## Examples for the tests
_None._

## Examples checked
_None; no example changed._

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
