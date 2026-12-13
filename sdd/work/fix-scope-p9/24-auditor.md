Role: auditor
Commit: 7e67e1183431c954ed97c4d4f0d399930da39417
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decisions 27–28), `19-auditor.md`, handovers `20`, `21`, and `23`, the change doc `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md`, the specs RH5417-003, SHARED-FIX-013 (*Withholding*), and FMT-PIPE-035, the repair diff `822bd3b..7e67e11`, and the measurements below.

## Scope

This audits the repair delta against `822bd3b` (repair round 2). The head is `7e67e1183431c954ed97c4d4f0d399930da39417`, and the checkout is at the head on `claude/peaceful-ritchie-3efy9y`. `git ls-remote origin refs/heads/main` gives `035a71bff6497bed704cf8154265d90e425deb8b`, which is the base and an ancestor of the head. `scripts/lane-check.sh behavior-change --head 7e67e11` confirms the lane.

The diff matches handovers 20, 21, and 23:
- the change doc (*What* bullet "New withholding for a rare class", the measurement note, section 11 and its title, section 15, and the Decisions paragraph);
- the `sdd/work/` files;
- five new tests in `RH5417FunctionAndAccessorBodyBracesMustNotShareLineSignatureTests.cs`.

No production file, spec file, rule page, or resource file changed (`git diff 822bd3b 7e67e11 --stat -- src` is empty). Scope did not grow. `0bbd451..7e67e11` touches only `sdd/work/`, so the tests at the head are the ones the test implementer ran (32/32 RH5417 signature tests, architecture 302/302). I did not run them again.

Measurements: `scripts/apply-fix.sh RH5417` on fixtures under `/tmp/aud24/fx` (outside the repository), LF and CRLF identical:

| Fixture | Result |
|---|---|
| tab in front of a comment line above the initializer (`→// c`) | `no-fix-offered` |
| the same with four spaces | fixed, 1 iteration; `}`, blank line, `// c`, `=  5;` kept as on `main` apart from the kept spacing |
| multi-line initializer starting its own line with a tab in front of only its first line (`→= new List<int>`) | `no-fix-offered`, the "first line included" arm of SHARED-FIX-013 |
| tab in front of a `#pragma` line inside a multi-line initializer that keeps its lines | fixed, 1 iteration; the `#pragma` line keeps its tab and column, and `1,  2` is kept and shifted |

Each outcome matches SHARED-FIX-013 (*Withholding*) and the change doc's new wording. A script (`/tmp/aud24/cmp.py`) compared the test strings with the change doc. The four strings of the two section-15 tests are byte-identical to the section-15 blocks: input and "after" of the first new input, and input and "before" of the second. The three tests from section 11 use the `P` member, the `Q` member, and the inline one-line example of that section. The tab bytes match (doc line 868 `\t1,  2`, line 872 `\t// c`; tests `→` expanded by `ExpandWhitespaceMarkers`).

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1–4 | closed | Closed in round 1 (`19-auditor.md`). The repair touches no code they concern. |
| 5 | closed | Both parts of the finding are done. **Record:** the change doc names the RH5417 initializer in *What* ("New withholding for a rare class"), in section 11 (combined input holding cells a and b, the measured "before", "after" withheld, and the offered one-line side), in section 15 (multi-line moves as one piece, and the fallback), and in the Decisions paragraph. **Tests:** cell (a) is pinned by `VerifyNoFixIsOfferedForAMultiLinePropertyInitializerWithATabInFrontOfALine`, cell (b) by `VerifyNoFixIsOfferedForATabInFrontOfACommentLineAbovePropertyInitializer`, and the offered side by `VerifyATabInFrontOfAOneLinePropertyInitializerOnItsOwnLineWithholdsNothing`. The round-1 hint on the multi-line initializer fallback is shown in section 15 and pinned by `VerifyAMultiLinePropertyInitializerThatCannotKeepItsLinesIsLaidOut`. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope

_N/A — the repair adds or changes no predicate, guard, or exemption. The RH5417 initializer part and its route through `HoldsTabInFrontOfALineOfAPart` are byte-identical to `822bd3b`, audited in `19-auditor.md`. The measurements above add the first-line arm and the `#pragma` arm of that check, and both agree with SHARED-FIX-013._

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Tab withholding for a layout-only part | `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`, unchanged since `822bd3b`. The repair adds no code | one owner |
| Statement of the RH5417 initializer withholding | SHARED-FIX-013 (*Withholding*), with RH5417-003 citing it. The change doc records the visible change, but it is a record and not a spec. RH5417-003 was deliberately left without a restatement (`20-spec-author.md`, *Internal choices*) | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyNoFixIsOfferedForAMultiLinePropertyInitializerWithATabInFrontOfALine` | A multi-line initializer with a tab in front of a moving later line is reported, with no action | An action registered. The test implementer's mutation (tab → four spaces) makes it fail, so the tab is the cause, not another withholding | `VerifyNoCodeFixIsOffered` (exact diagnostics, no action), LF and CRLF, tab via `ExpandWhitespaceMarkers` | adequate |
| `VerifyNoFixIsOfferedForATabInFrontOfACommentLineAbovePropertyInitializer` | A tab in front of a moving line above the initializer withholds the fix | An action registered. My spaces fixture is fixed, so the tab decides | same | adequate |
| `VerifyATabInFrontOfAOneLinePropertyInitializerOnItsOwnLineWithholdsNothing` | A one-line initializer on its own line with a tab in front stays offered, and the code is kept behind `}` | The fix is withheld (the withholding over-reaches to one-line parts), or `=  5` is respaced | `VerifyCodeFixWithEndOfLine` (exact text, both line endings) | adequate; the other side of the boundary for the two tests above (FC-003) |
| `VerifySpecificationExampleOfAMultiLinePropertyInitializerMovesAsOnePiece` | The multi-line initializer shifts as one piece with `=`: `=` moves from column 49 to 6, `{` from 55 to 12, `1,  2` from 59 to 16 | Lines re-laid out (`1,` / `2`), or any line in another column | `VerifyCodeFixWithEndOfLine` | adequate; the expected value derives independently from FMT-PIPE-035 (shift −43), not only from the built output (FC-035) |
| `VerifyAMultiLinePropertyInitializerThatCannotKeepItsLinesIsLaidOut` | A later line that would land left of the member's line falls back to formatting, as on `main` | `1,  2` kept, or a line left in a negative or wrong column | `VerifyCodeFixWithEndOfLine` | adequate; with the test above it pins both sides of FMT-PIPE-035's fallback for this part |

## Visible output is decided

Each expected value the repair adds is decided:
- **Tests 1 and 2:** withholding for a rare class (decision 27; RH5601 reports the tab).
- **Test 3:** RH5417-003, unchanged in this round (the initializer is a part, and the gap in front of it is laid out), and decision 25.
- **Test 4:** RH5417-003 together with FMT-PIPE-035 (a part spanning lines moves as one piece). It is listed as a visible change in section 15.
- **Test 5:** `main`'s output, which FMT-PIPE-035 (*A part that cannot keep its lines*) demands.

No rule page changed.

## Failure classes dismissed

The repair changes no compiled production code. The round-1 dismissals stand for the unchanged code, and every class that can only reach production code is dismissed for that reason: FC-001, FC-002, FC-004–FC-016, FC-018–FC-030, FC-036, FC-038–FC-046. Classes checked for the delta:

- **FC-003:** both sides of the new withholding are pinned (tests 1–2 against 3), and so are both sides of the fallback (tests 4 against 5).
- **FC-017:** see *Assertion adequacy*. Each test uses exact-output or exact-diagnostics helpers under LF and CRLF.
- **FC-031:** the test summaries describe what each test asserts. There is no stale or `TODO` comment, and no reference to a tracker number of this repository.
- **FC-032:** no production change after the results were gathered. `0bbd451..7e67e11` is `sdd/work/` only.
- **FC-033:** the tab survives the harness (`ExpandWhitespaceMarkers`, then `ConvertEndOfLine`). The mutation shows the tab decides.
- **FC-034:** the tests use the exact members of the change doc's section-11 input, not a simplified cousin.
- **FC-035:** the expected values match the change doc, whose "after" follows from FMT-PIPE-035's shift (checked by column arithmetic above). They are not copied from a patched implementation.
- **FC-037:** no comment-only proof is claimed in this round.

## Architecture findings

_None._

## Hints

- The test name `VerifyNoFixIsOfferedForATabInFrontOfACommentLineAbovePropertyInitializer` lacks the article its siblings carry ("…AboveAPropertyInitializer"). It is cosmetic and not a finding.
- Carried over from round 1, unchanged: no RH5110 test pins the exact column boundary of RH5110's FMT-PIPE-038 fallback. It was measured holding in `19-auditor.md`.
- The change doc's measurement note still says the "after" outputs are derived "because the change is not built yet". That held when it was written, and in this round the new "after" outputs were also measured on the built head (`20-spec-author.md`). It is a record-wording nuance only.

## Follow-up candidates

_None._
