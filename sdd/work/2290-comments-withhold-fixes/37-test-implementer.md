Role: test implementer
Commit: 0a992e2
Verdict: tests written

Repair round 2, decision 31. The check of this change is linear; nothing goes back to the implementer. The failing test measured a growth of the joint fix itself, which `origin/main` has too. No production code and no spec was changed. The prompt carried no suspected cause.

## Where the growth came from

Throwaway programs outside the repository, Release, warmed up, idle machine, LF, smallest of several samples, in microseconds per reported list or use.

| RH5518 lists in one class | 200 | 400 | 800 | 1600 | 3200 | 6400 | 12800 |
|---|---|---|---|---|---|---|---|
| Joint Fix All, one reported comment | 22 | 27 | 38 | 61 | 107 | 197 | 428 |
| The same without the comment | 21 | 23 | 32 | 51 | 90 | 172 | 404 |
| `origin/main`, with the comment | 24 | 29 | 36 | 48 | 99 | 168 | 378 |
| The check alone (`ChangesCommentLineAsync`) | 0.6 | 0.8 | 0.6 | 0.6 | 0.6 | 0.6 | 0.7 |
| Finding the comments (once per tree) | 2.7 | 2.7 | 2.8 | 2.7 | 2.6 | 2.7 | 2.7 |
| `GetPreviousToken` of every list | 4 | 8 | 16 | 29 | 61 | 122 | 242 |
| `ReplaceNodes` of every field | 2 | 3 | 5 | 10 | 20 | 41 | 133 |

- **The check:** linear. The first three rows come from separate processes and are not comparable to a few microseconds. With and without the comment alternating in one process, the difference was between -1.3 and 2.3 from 200 to 6400 lists and did not grow. The block comparison with a comment behind every field costs 1.2, 1.3, and 1.7 at 200, 1600, and 12800.
- **The joint fix:** quadratic with a small factor in the members of one class. Two Roslyn calls walk the siblings: `GetPreviousToken`, which `StartsBehindAnOpenBraceOnItsLine` calls per list, and `ReplaceNodes`. From 200 to 1600 lists this gives a true ratio of about 16 to 22, right at the bound. The repeats passed because the base samples were not fully compiled yet, which lowers the ratio.
- **The measurement:** secondary for this test. A garbage collection pauses for about 150 ms and hits single samples; the smallest of three rounds removes it.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Base/CommentOnChangedLineCheckCostTests.cs`. The bound of 16, the rounds, and `LinearCostVerifier` are unchanged.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| ApplyingAJointFixAllGrowsLinearlyBesideACommentOnALineItDoesNotChange | SHARED-FIX-017 (FC-046) | `LinearCostVerifier` | passes. 25 fields per class for both sizes; a comment behind every field, so the check compares many blocks |
| RegisteringARenameGrowsLinearlyWithTheChangedLines | SHARED-FIX-017 | `LinearCostVerifier` | passes. 25 uses per block, base of 100 uses instead of 250 |
| RegisteringTheFixGrowsLinearlyWithTheCommentsBehindCode | SHARED-FIX-017 | `LinearCostVerifier` | passes. Base of 1000 lines instead of 250 |
| WithholdingTheFixGrowsLinearlyWithTheCommentsBehindCode | SHARED-FIX-017 | `LinearCostVerifier` | passes. Base of 1000 lines instead of 250 |

The rename had the same weakness: under CRLF its ratio was 13.2 to 15.5 in five idle runs. The rename itself grows over a flat list of statements, with or without comments, and with 2000 uses a collection fell into every large sample and into almost no base sample. Blocks alone were not enough (up to 15.6 with three cores busy); the smaller base was.

### Margins

Ratios of the final tests, the smaller of processor and wall-clock time, which is what the bound applies to. 20 runs of the whole class, each in its own process: 10 idle, 10 with the other three cores busy. No failure.

| Test | Idle, LF | Idle, CRLF | Busy, LF | Busy, CRLF |
|---|---|---|---|---|
| Joint Fix All | 7.3 to 8.8 | 7.3 to 9.7 | 8.3 to 11.1 | 8.2 to 12.9 |
| Rename | 4.8 to 7.9 | 4.0 to 5.2 | 3.7 to 10.0 | 2.3 to 6.5 |
| Registering | 5.4 to 7.6 | 1.6 to 6.5 | 3.9 to 7.6 | 1.8 to 6.4 |
| Withholding | 2.8 to 6.1 | 4.9 to 6.6 | 4.5 to 9.2 | 4.0 to 8.5 |

### The quadratic forms, in throwaway copies

| Form | Test | Ratio (smaller of the two) |
|---|---|---|
| Every diagnostic compared, as before decision 20 | Joint Fix All | fails: 24.1 idle, 27.6 and 29.5 busy; 50 to 71 s until it fails |
| Each line looked up from the start of the document | Joint Fix All | fails: 27.8 idle, 36.0 busy |
| the same | Registering | fails: 40.9 idle, 60.3 busy |
| the same | Withholding | fails: 47.0 idle, 47.6 busy |
| the same | Rename | **passes**: 4.9 and 6.3 idle, 3.9 and 9.1 busy |

An assertion failure ends a test at LF, so the failing rows are LF only. Before the change of sizes and comments, no test of the class failed on the lookup form.

## Not covered, and why

- **The rename does not detect the lookup form.** Renaming costs about 250 microseconds per use and hides it, at the old base of 250 as well. The Fix All now covers a wide changed range with many comments, at a tenth of that cost per line. The rename test still pins that the fix is offered.
- **Other cost test classes:** not measured; the worklist names this class.

## Commands

```shell
scripts/test.sh --project cost --filter "ClassName~CommentOnChangedLineCheckCostTests"
scripts/test.sh --project architecture
```

Results on this commit: 4 of 4 in 17 s, 368 of 368. `scripts/build.sh`: 0 warnings. `scripts/format.sh`: nothing left to change.

## Follow-up candidates

- The joint Fix All of the attribute-list shape rules costs the square of the members of one class, on `origin/main` too: about 0.1 s for 1600 reported lists, 1.3 s for 6400. It damages no user code; no corpus file was looked for, so `no corpus hit`. By the follow-up filter this belongs in the deferred register at most.
