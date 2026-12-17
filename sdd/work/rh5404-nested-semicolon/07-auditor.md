Role: auditor
Commit: 68e502500bbcfe1f651c6f648fb65f65633077d2
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This is a full audit of head 68e5025 against base 4b65ffc (`git ls-remote origin refs/heads/main` gives 4b65ffc2e62034372f04b363ab5dc9be7cc6fb26, and HEAD contains it). The checkout is at the head SHA and the working tree is clean.

`git diff 4b65ffc...HEAD` touches these files: RH5404-003 and RH5404-004 in `sdd/specs/analyzer/RH5404.md`, the new change doc `sdd/changes/2026-12/rh5404-nested-type-semicolon.md`, the new test class `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests.cs`, and the run's working docs. It has no production path. That matches 00 through 06. `scripts/lane-check.sh behavior-change` confirmed the lane.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/analyzer/RH5404.md` line 500, the closing sentence of the new RH5404-003 nested-type example | – | – | PR-introduced | "`class K` moves six columns to the left as well, its later lines move from column 10 to column 4" is wrong for one of K's later lines: `int _x;` moves from column 14 to column 8. Only the brace lines and the `;` line go from 10 to 4. | Say what the trigger reads, for example: "its later lines move six columns to the left as well and stay right of column 0 (its braces go from column 10 to column 4)". Text only: it cannot reach compiled behavior, diagnostics, or rule metadata. |
| 2 | low | `sdd/changes/2026-12/rh5404-nested-type-semicolon.md` line 24, last sentence of *Why* | – | – | PR-introduced | "In every probe the fix's result equals the result of formatting the document." This holds only where the nested type is laid out. The doc's own `J`/`K` case and its second *Decisions* section state the opposite for a nested type that keeps its code: the fix keeps the semicolon and formatting removes it. | Limit it: "In every probe in which the nested type is laid out, …". Text only (change doc). |

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption in code. It changes only spec wording, and the new wording refers to FMT-PIPE-035 and FMT-STRUCT-031 instead of restating their conditions._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which member of the reported declaration keeps its code | FMT-PIPE-035 (`sdd/specs/formatter/pipeline.md`, *A part that cannot keep its lines*, *Joins inside a part* case 3). RH5404-003 now refers to it by name. RH3005 refers the same way. RH5107-002 and RH5109 restate the column trigger only. In code, the only owner is the layout-only mode reached through `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` with `RH5404…CodeFixProvider.GetParts`, which is unchanged. | One owner for this run's statement. The RH5107/RH5109 restatement is outside the run and already a deferred cleanup (00-lead.md row 5). |
| Whether a laid-out nested type's semicolon goes | FMT-STRUCT-031 (`sdd/specs/formatter/structural-transforms.md`). RH5404-003 and RH5404-004 now say "goes or stays as FMT-STRUCT-031 decides". `rg -i "nested type[^.]*semicolon"` over `sdd/specs` and `documentation` finds no other statement. `documentation/rules/RH5404.md` says nothing about a nested type's semicolon. | One owner. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 14 `FixRemoves…` tests in the new class with a single diagnostic, among them the issue input verbatim (FC-034), `};`, column −1, join case 3 (`?.`), the trivia cells on both sides of `;`, blank line, member behind, enum, union, extension block, empty type → `class I;`, two levels, and namespace | A nested type that FMT-PIPE-035 lays out loses its `;` exactly as FMT-STRUCT-031 states, every comment and directive stays where FMT-STRUCT-031 puts it, and the fix converges in one pass | A fix that follows reading A (keeps `;`), drops or moves a comment or directive, needs a second pass, or changes the line ending | `VerifyCodeFixWithEndOfLine`: markup diagnostics, the fixed state re-analyzed with no diagnostic, an exact text comparison of one raw `ApplyCodeFixAsync`, LF and CRLF | adequate |
| `FixRemovesTheSemicolonOfEveryLaidOutNestedTypeKind` and `VerifySpecificationExampleOfNestedTypesThatLoseAndKeepTheirSemicolonIsFixed` | The same, for several reported declarations in one document | As above, or one fix disturbing a sibling | `VerifyEachCodeFixWithEndOfLine`: one raw fix per diagnostic, line-ending check after each fix, exact final text | adequate |
| The 6 `FixKeeps…` tests: `J` alone, a nested type that is not moved, column boundary exactly 0, the `.` minimal pair of case 3, a directive inside the type (*Another build*), and the `J` side of the spec example | A nested type that keeps its code keeps `;`, and a laid-out one keeps it where *Another build* says so | A fix that always removes `;`, or one whose case-3 or column boundary is off by one token or one column | As above | adequate. Both sides of each boundary are separate tests (FC-003). |
| `GetFixAllScenario` | Fix All corrects two reported classes, each holding a laid-out nested class with `;` | Fix All result differs from sequential single fixes, or a stale span (FC-008) | `BatchCodeFixTestsBase` | adequate |

The expected values match `scripts/format.sh` for the laid-out cells (04-test-implementer.md). I re-derived them for the cells I added below. No expected value comes from patched code, because no code changed (FC-035).

## Failure classes dismissed
- FC-001, FC-002, FC-005, FC-044: there is no guard or predicate in code. The spec's qualifiers ("unless FMT-PIPE-035 does not let it keep its code", "goes or stays as FMT-STRUCT-031 decides") name the owners and both triggers, so no qualifier is left out (FC-002 at the spec level is closed by the 03 amendment).
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-036, FC-045: no rewrite changes. Every probe result compiled (`apply-fix.sh`: 0 invalid-result).
- FC-007, FC-008, FC-009: convergence in one pass and Fix All are asserted by the helpers above. Every probe was `fixed` in 1 iteration, except the `#region` cell (a11), which is `no-fix-offered`. That cell is a shape the precheck declares unsupported (`format.sh` skips it as "unsupported syntax"), so SHARED-FIX-010 withholds the fix. RH5404-004 only says that the nested type's gap does not itself withhold the fix, so this does not contradict it.
- FC-010, FC-011, FC-012, FC-028, FC-038–FC-043: no formatter phase, precheck, or entry point changes.
- FC-013, FC-014: no rule's report changes. The fix's laid-out output equals `format.sh` in every probe below.
- FC-015, FC-016: see *Policy ownership*.
- FC-018, FC-026, FC-029, FC-046: no rename, token re-resolution, key/value layout, or new walk.
- FC-031, FC-037: the only C# change is a new test file, and its summaries describe what each test asserts. No `TODO` and no tracker number (`rg`).
- FC-032, FC-033, FC-034, FC-035: no compiled change. The harness writes both line endings and compares the raw fix text. The first test is the issue's input verbatim.
- *Documentation-comment ownership* (FC-040): no declaration's first token, modifiers, or attributes move. Probe a06 (`/** <summary>d</summary> */` behind the removed `;`, in front of `int _y;`) still documents `_y`. Probe a15 (`/// d` in front of `;`) stays and equals `format.sh`.

Cells I constructed on top of the tests and the skeptic's matrix, for the matrix *Both sides of a removed token* × *Trivia in a gap* × *Parents of the handled node*. Each was run with `scripts/apply-fix.sh RH5404 --max-iterations 1` under LF and CRLF, and its LF result was compared byte for byte with `scripts/format.sh` on a copy. All hold: `fixed` in 1 iteration and equal to whole-document formatting, apart from a11.
- The leading trivia of the token behind the removed `;`: `// c` on its own line (a01), `/* c */` on its own line in front of a member (a02), `#pragma` (a03), `#if X⏎int _z;⏎#endif` disabled text (a04), `/** */` in front of a member (a06).
- On the semicolon's line: `; int _y;` (a05), `} /* c */;` (a07), `}; // c` followed by a member (a08).
- In front of the semicolon on a line of its own: `// c` (a14), `/// d` (a15), `#region`/`#endregion` (a11, unsupported in both).
- Directive groups: an empty `#if X⏎#endif` (b01), empty `#if X⏎#else⏎#endif` (b02), both removed; `;` in both branches of `#if X⏎;⏎#else⏎;⏎#endif` (b04), kept; `#endif` in the gap with its `#if` in front of the nested type (b03), which is not moved and keeps its code.
- Parents: interface (a09), struct with a member behind (a13), and a reported declaration that has its own `;` (a10).
- `;` and the outer `}` on one line (b05).

## Architecture findings
_None._ The skeptic's finding (RH5404-003 restated FMT-PIPE-035 and FMT-STRUCT-031) was resolved within the run: the requirement now refers to them (00-lead.md row 4). I found no other shared decision between components that the diff reaches.

## Hints
_None._

## Follow-up candidates
_None new._ The RH5107-002 and RH5109 restatement of FMT-PIPE-035's column trigger is a cleanup the lead already sends to the deferred register (00-lead.md row 5). The register entry is not in the diff yet. The lead writes it with the run's note.

Fixtures: `/tmp/aud2274/{p,q}` (inputs), `/tmp/aud2274/{f,fq}` (formatted copies), `/tmp/aud2274/{x,xq}` (the fix results, rebuilt from the LF diffs). All are outside the repository.
