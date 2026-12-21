Role: spec checker
Commit: 3c162a6
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 (written statement against the tree) | `scripts/ThreadStack.props`, header comment, first sentence | It names `apply-fix`, `compile-fixture`, and `trace` as "the file-based script apps under scripts/ that parse, format, fix, or compile a caller's C# file". `scripts/trivia-free` is such an app too (it parses and formats the C# files of a corpus the caller names) and does not import the file. The sentence should name the importers without claiming they are all the apps of that kind, or name the exception. Comment only; no behavior is involved. | implementer |

## Checked
1. Change doc: ok. No spec behavior changes (`sdd/specs/cli/reihitsu-format.md` puts `scripts/trace.sh` out of scope), and none was added.
2. Specs against the diff: no spec covers these scripts, and none contradicts the diff. The added statements in `scripts/README.md` match the diff; finding 1.
3. IDs: ok, no requirement or ledger change.
4. Code owners: ok, no spec header touched and no production type added, renamed, or removed.
5. User documentation: ok, no rule, rule page, or diagnostic affected.
6. Open questions: ok. No spec author or skeptic handover in this lane, and no output question. Note for the lead: the issue's "Not checked: `scripts/trivia-free`" is still unchecked and is not under `Follow-up candidates`; the lead decides whether it is one.
7. Requirement coverage: not applicable, the diff does not touch `sdd/specs/`.
8. Test tags: ok. The `Tests` table lists no requirement, and no spec requirement covers the tool.
9. Leftovers: ok, `sdd/work/` holds only `trace-deep-nesting`.
