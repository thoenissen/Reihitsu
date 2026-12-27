Role: auditor
Commit: c6d2048991fbbde3ce96ea5a4d6275df0d0aad39
Verdict: pass

## Scope

Repair delta, round 1: `git diff 11b231a1 c6d20489`. Head `c6d2048991fbbde3ce96ea5a4d6275df0d0aad39`, base `09564af018befdc1513344b16982061559ff9290`, which is `refs/heads/main` on origin (checked with `git ls-remote`) and contained in the branch. Outside `sdd/work/`, the delta is the four test files that `11-test-implementer.md` describes: no path under `src/`, no spec, no change doc. The scope did not grow, and the evidence of `10-auditor.md` for production code and specs stays valid, because those files are byte-identical. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every parse of the class goes through `DeepSourceParser`. The 4 cases, which aborted the host at `ulimit -s 1536` and `2048`, now pass at `1536` and at `1024`; the lower value shows that the phase itself leaves room below the 1.5 MB assumed for macOS and Windows |

The adjacent fix (row 12) also holds: `RH8205XmlDocumentationTagsMustBeLowerCaseAnalysisCostTests` passes 6 of 6 at `ulimit -s 1536`.

## Findings
_N/A — no finding._

## Guard scope
_N/A — the repair changes no predicate, guard, or exemption._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Parsing a deep source on a thread with a 64 MB stack | `DeepSourceParser` (new, shared by both test projects); private copies in the analysis cost tests of RH3002, RH5022, RH5104, and RH5308 | No finding. The copies are pre-existing, in files this run does not change, and do the same by reading. The repair adds the shared owner instead of another copy. See *Follow-up candidates* |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeeplyNestedElementsAreReadAtLinearCost` (4 cases) | linear cost for nested inline and `code` elements | ratio above 4 | time ratio, shortest of five; `DeepSourceParser` | ok. Assertion, depth, and bound are unchanged, and the parse was and is outside the measured time |
| `NestedElementsAreAnalyzedInLinearTime` (2 cases), and every other test that parses through `AnalysisCostVerifier` | analysis time in proportion to the input | ratio above 20, or a wrong diagnostic count | `AnalysisCostVerifier` | ok. Parse options and the syntax-error assertion are unchanged, every measured run still gets a new tree, and the cleaner ran all these classes (66 passed) |

`DeepSourceParser` by reading: the thread is joined before the result is read, an exception of the parser, cancellation included, is thrown again on the caller's thread with its stack trace, and `null` options mean the default ones, as in the call it replaces. Nothing in the parse depends on the calling thread.

## Failure classes dismissed

Checked and holding: FC-017 (table above), FC-031 (every changed summary read against the code; one wording under *Hints*), FC-032 (no compiled change after `485c6f7`), FC-033 and FC-046 (the overflow was reproduced on the small stack before the repair and is gone after it; the depth stays at 4000, so a walk that reads the ancestors still exceeds the bound), FC-015 (*Policy ownership*).

All other classes cannot reach the repair: it changes test files only, and no analyzer, code fix, formatter phase, `Reihitsu.Core` helper, spec, or expected output.

Checks 8 to 11: no `TODO`, commented-out code, or tracker number; no edit outside findings 1 and row 12; no expected value of a visible surface changed; no special case in production code.

## Architecture findings
_None._

## Hints

- "more stack … than a test thread has on every platform", in the summaries of `ElementCount` and `BaseDepth`, can also be read as "more than on any platform", which is false: the 8 MB default on Linux is enough. "than a test thread has on some platforms" would be unambiguous. The intended reading is correct, so it is no finding.
- `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests.FixBaseDepth` still says that the parser reads the large input without exhausting the stack, which does not hold at 1.5 MB. The file is unchanged by the run, and row 13 already sends it to a follow-up issue; the issue should name the comment too.

## Output questions
_None._

## Follow-up candidates

- Cleanup: the four private copies of the parse thread already have a register entry, `squad/deferred/analyzer-cost-test-setup-copies.md`. The lead's `register` candidate therefore becomes a sighting there, not a new file, with `Output today` naming `DeepSourceParser` as the shared owner the copies can call.
