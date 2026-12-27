Role: validator
Commit: 50122b65aafc2995b4f6e5f518f5533201e7b52c
Verdict: pass

Audited SHA b9f4ef3fc5a09fd30d201a877bd90056a9080c9e is an ancestor of the head; the only paths changed since it are `sdd/work/1585-generated-code-detection/00-lead.md` and `18-auditor.md`, so the tree validated is the audited tree. The prompt's intended-fix or verdict text was not used.

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at $HOME/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed, plus non-Markdown files (sdd/specs/requirement-ids.txt, scripts/README.md is Markdown, the rest of src/ and tests/) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; documentation/rules untouched |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release, Reihitsu.sln) |
| scripts/test.sh --no-build (default set, run per project in parallel) | ok | see counts below |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped (`--no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`) |

Default-set counts (each via `scripts/test.sh --no-build --project <p>`, run in parallel, exit 0 each; no rerun was needed):

| Project | Passed | Failed | Skipped | Total |
|---|---|---|---|---|
| Reihitsu.Analyzer.Test | 22028 | 0 | 0 | 22028 |
| Reihitsu.Formatter.Test | 14882 | 0 | 0 | 14882 |
| Reihitsu.Core.Test | 1226 | 0 | 0 | 1226 |
| Reihitsu.Cli.Test | 930 | 0 | 4 | 934 |
| Reihitsu.ArchitectureTests | 368 | 0 | 0 | 368 |
| Reihitsu.Tooling.Test | 637 | 0 | 0 | 637 |
| Reihitsu.Playground.Test | 633 | 0 | 0 | 633 |

## Failures
None.

## Log
Captured output (outside the repository): /tmp/val/build.log, /tmp/val/analyzer.log, /tmp/val/formatter.log, /tmp/val/core.log, /tmp/val/cli.log, /tmp/val/architecture.log, /tmp/val/tooling.log, /tmp/val/playground.log, /tmp/val/linecount.log. Timing lines are in sdd/work/1585-generated-code-detection/timing.log.
