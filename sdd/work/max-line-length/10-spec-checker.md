Role: spec checker
Commit: 8e0f4e35
Verdict: consistent

The prompt carried no intended fix or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| none | | | | |

## Checked
1. ok. The change doc `sdd/changes/2026-12/max-line-length.md` is Accepted, has `Visible output changes` and no task list, and each visible change has the maintainer's answer under `Decisions` (batches 1 to 4). The lane check confirms behavior-change.
2. ok. The new and changed requirements (RH0001-011, SHARED-LIMIT-003, SHARED-FIX-014, FMT-PIPE-040, CLI-025 to CLI-027) match the diff. The `"formatting": 1` examples moved to `"layout": 1`. No stale `formatting` examples are left.
3. ok. The seven new IDs are in `requirement-ids.txt` at their sorted positions. None was reused or deleted. The FMT-PIPE-037 collision after the merge is resolved as FMT-PIPE-040.
4. ok. Owners `FormattingContextObserverScope`, `CodeFixLineLength`, and `ConfigurationFileLookup` are in `sdd/specs/README.md`. SpecConsistencyTests passed.
5. ok. The RH0001 rule page is unchanged and stays true (decision recorded in the change doc).
6. ok. No output question is open. The follow-up candidates for #2228 are in `00-lead.md`.
7. ok. `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 331, Skipped: 0, Total: 331. Every new requirement has covering tests: CLI-025 (16), CLI-026 (13), CLI-027 (14), FMT-PIPE-040 (12), RH0001-011 (7), SHARED-FIX-014 (2), SHARED-LIMIT-003 (5).
8. ok. The tags in the diff match the test implementer's tables in 04, 06, and 08. SHARED-FIX-014 is tagged on the RH3202 test and on the call-site architecture test.
9. ok. `sdd/work/` holds only `max-line-length`. The lead deletes it before publishing.
