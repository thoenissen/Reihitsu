Role: spec checker
Commit: 44d0bbe
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 (user documentation) | `scripts/README.md`, the paragraph that starts "A script that starts an app", against `scripts/lane-check.sh` (the proof call with `2>&1` and the `grep` after it) | The paragraph names `lane-check.sh` among the scripts for which everything the build prints, errors included, goes to standard error and for which a failed build exits with `2` and prints no report. When the build of the proof app fails inside `lane-check.sh`, the captured output is discarded except the verdict line, so the build errors are not shown; the script prints `TEXT-ONLY PROOF: not available (exit code 2)`, continues to the classification, prints the lane report, and exits with the classifier's result. The paragraph's one stated exception names only build warnings. The next paragraph's "the losing run ... names the file on standard error" does not hold for that inner proof run either. Established by reading the script, not by running a failing build. | implementer |

## Checked
1. Change doc: ok. No file under `sdd/specs/` or `src/` changed, and the changed surface (repository scripts) is not a visible one; none required, none added.
2. Specs match the diff: ok. No spec covers the scripts; lane tooling.
3. IDs: ok. No ID added or changed.
4. Code owners: ok. No spec header touched; no production type changed.
5. User documentation: finding 1. No rule page is affected. The other statements of the diff in `scripts/README.md`, the `format.sh` header, and the comments in `scripts/lib/dotnet-env.sh` were compared with the scripts and match.
6. Open questions: ok. None raised in handovers 01 to 03; no spec author or skeptic in this lane; no follow-up candidate.
7. Requirement coverage: not applicable, the diff does not touch `sdd/specs/`.
8. Requirement tags: ok. The tests are of tooling without a spec; handover 01 lists no requirement and the added tests carry no tag.
9. Nothing left behind: ok. The only folder under `sdd/work/` in the diff is this run's.

Run: `scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptOutputStreamTests"` - 23 passed, 0 failed.

The task prompt carried no intended fix, suspected cause, or hoped-for verdict.
