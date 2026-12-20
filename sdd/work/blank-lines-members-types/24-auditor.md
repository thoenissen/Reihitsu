Role: auditor
Commit: f9f846baa20031dd3156dfb18281a5e51498a918
Verdict: pass, text cleanup

My prompt named the issues, the slug, the base and head, and the handovers. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head: `f9f846ba` (branch `claude/ecstatic-brown-tgpkwx`, clean tree).
- Base: `origin/main` at `a315c7b8ed3c51ce1ae40743138fe98f7ae25dda`. `git fetch` returned the same SHA, and `git merge-base --is-ancestor` confirms it is merged.
- Audit depth: repair delta against `adee848c`, the head of the full audit `19-auditor.md`.
- `git diff adee848c..f9f846ba` holds:
  - FMT-BLANK-022 in `sdd/specs/formatter/blank-lines.md`: a new paragraph, a sentence added to `Why:`, a new example, and two IDs added to the `Uses` row.
  - The change doc `sdd/changes/2026-12/blank-lines-members-types.md`: a visible output change, a decision bullet, and a rejected alternative.
  - Three new tests in `FieldGroupBlankLineTests.cs` and `MemberGapDirectiveBlankLineTests.cs`.
  - Handovers 19–23 and `00-lead.md`.
- The delta changes no file under `src/` (`git diff adee848c..HEAD -- src` is empty). The diff is what 20–23 describe.
- Scope did not grow. The repair changed the spec, but only to record the maintainer's answer R1 A for the exact shape of finding #1. That was the option the first audit suggested, and it describes code that is byte-identical to the first audit. I audited the spec change in full against the unchanged code and the neighbouring requirements, FMT-STRUCT-021, 022, and 030 and the rest of FMT-BLANK-022. For everything the spec change does not reach, I reused the first audit's evidence, since that code is byte-identical.
- `scripts/lane-check.sh behavior-change --base a315c7b8…` gives `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Probes in `/tmp/aud24/`, outside the repository, run with `scripts/format.sh` twice. The second pass formatted 0 of 2 files.
  - `a.cs`: a split commented declaration, then a field of the same group inside `#if DEBUG … #endif`.
  - `b.cs`: a `/* */` comment glued to a split declaration.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | R1 A decides the output. It is recorded under *Maintainer answers* in `00-lead.md` and under *Decisions* and *Visible output changes* in the change doc. FMT-BLANK-022 now states it with a two-sided example. The new tests `BlankLineBehindSplitCommentedDeclarationIsRemovedBeforeFieldOfSameGroup` and `…IsKeptBeforeFieldOfOtherGroup` pin both sides. The changed expected value of `FieldDeclarationSplitTests.SpecExampleOrdinaryCommentInFront…` follows R1 A: `private int _first …` is of the same group and has no comment in front of it. Every member the first audit enumerated goes through the same post-split comment check, so R1 A ("a split field declaration with a comment in front") decides them all: `//` on its own line, `/* */` on its own line, `/* */` glued (probe `b.cs`: blank line removed, stable), and `///`/`/** */` in documentation mode `None`. The mode-`Parse` side stays unsplit and keeps its blank line, as the new paragraph's last sentence states. |
| 2 | closed | `MemberGapDirectiveBlankLineTests.DirectiveRunAcrossRegionGetsBlankLineBehindEndIf` pins the shape the first audit named. `AssertRuleResult` runs it under LF and CRLF, with a second pass. `21-test-implementer.md` reports that changing the region-skip branch to `else` fails this test and leaves the other 22 tests of the class green. So the branch is now held. |

## thoenissen/Reihitsu#2177

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `sdd/specs/formatter/blank-lines.md`, FMT-BLANK-022, the new paragraph, sentence "When the next declaration is of the same group and has no comment in front of it, the author's blank lines behind the split declaration are removed" | – (spec text; FC-015's "one rule stated in more than one place" in prose) | – | PR-introduced | The sentence restates the removal condition but leaves out its third part, "and the gap holds no preprocessor directive and no disabled text". The next paragraph states that part, and it is the maintainer's decision (C2; *A blank line the author wrote in front of a directive between two fields of one group stays*). Read on its own, the more specific sentence gives the wrong output for `// The coordinates` / `public int X, Y;` / blank / `#if DEBUG` / `private int _first;` / `#endif`: it says the blank line is removed. The code keeps it, which is correct (probe `/tmp/aud24/a.cs`, stable). The code and every test agree with the decided output. Only the spec text has two statements of the rule that disagree. | Reword the sentence so it defers to the general rule instead of restating it: for example, "… so the gap behind the last of them is read as between two fields without one, and the rules below decide it", with the other-group and other-member half kept. Or add the missing condition: "… has no comment in front of it, and the gap holds no directive and no disabled text, …". The change doc's matching sentences sit next to the directive example, so they can stay. |

Why `pass, text cleanup` holds for #3: the finding is confined to the wording of a spec paragraph. No code changed in the repair, the code's output for the case matches the decided behavior, and no test, diagnostic, or rule metadata depends on the sentence.

### Guard scope
_N/A — the repair changes no predicate, guard, or exemption. `src/` is unchanged since the first audit, whose guard table stands. The new spec paragraph describes the guard "A comment stands in front of the first declaration → author's blank lines kept" on the post-split member list. That is the span the code inspects (the first audit's table, row 4), so the split case now agrees by specification._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Field-group blank-line removal | Unchanged code: `BlankLineMemberSpacingRewriter` is the one owner (first audit). In the spec, FMT-BLANK-022 now states the removal condition twice, in the new split paragraph and in the general paragraph below it. | One code owner. The two spec statements disagree in one condition (#3). |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FieldGroupBlankLineTests.BlankLineBehindSplitCommentedDeclarationIsRemovedBeforeFieldOfSameGroup` | R1 A: the blank line behind the last field of a split commented declaration is removed before a field of the same group without a comment | The blank line kept (main's output, which `20-spec-author.md` ran), any other byte, or a second-pass change | `AssertRuleResult` (exact output, two passes, LF and CRLF, per-phase stability) | adequate |
| `FieldGroupBlankLineTests.BlankLineBehindSplitCommentedDeclarationIsKeptBeforeFieldOfOtherGroup` | FMT-BLANK-021 side: a `static` field behind it keeps the blank line | The blank line removed | `AssertRuleResult` | adequate. The case is unchanged from main, and it is the boundary of the group condition (FC-003). |
| `MemberGapDirectiveBlankLineTests.DirectiveRunAcrossRegionGetsBlankLineBehindEndIf` | FMT-BLANK-026: region directives are passed over while the directive run is read, so the `#endif` above the run ends the group and gets the blank line | No blank line behind `#endif`, which the mutated branch produces | `AssertRuleResult` | adequate. The mutation evidence is in 21. |

### Failure classes dismissed
Every class below was dismissed for the same reason: the delta changes no code. The first audit's dismissals for code still hold, because that code is byte-identical.
- FC-001–FC-016, FC-018–FC-030, FC-032, FC-036, FC-038–FC-046 — no compiled change since `adee848c`, so none can be newly reached.
- FC-004/FC-020 for the split case — FMT-STRUCT-022 (unchanged) keeps the comment on the first field. Probes `a.cs` and `b.cs` kept every comment and directive.
- FC-017 — *Assertion adequacy*.
- FC-031 — the summaries of the three new tests describe what they assert. The region test's summary matches the traced mechanism: the run reaches the upper `#pragma`, and the `#endif` above it ends.
- FC-033/FC-034 — the split test uses the spec example. The region test uses the exact shape the first audit named, under LF and CRLF.
- FC-035 — the expected values come from the spec example (20) and from FMT-BLANK-026 with P3 B and C2. They were not copied from a patched run. The mutation shows the region test can fail.
- FC-037 — no text-only claim.

### Architecture findings
_None._ #3 is spec wording, not a structural defect.

### Hints
1. Check 10 for the region test: the blank line behind `#endif` follows P3 B and C2. P3 B covers `}` / `#if … #endif` / `#pragma` / member, where the `#if` group gets one blank line in front of `#if` and one behind `#endif`, and only the `#pragma` directly above the member stays as written. The blank lines around `#region R` and above `#endregion // R` come from FMT-BLANK-013 and the region rewriter, which are unchanged from main. So the expected value is decided. The lead may still add a line under *Decisions taken* saying it follows P3 B and C2 with a region inside the run, as `squad/maintainer.md` asks for a case that follows an answered pattern.

### Follow-up candidates
_None new._ The maintainer's idea of separating groups by accessibility is F5 in `00-lead.md`.

## thoenissen/Reihitsu#2065

The repair touches only field groups and the directive run, both inside the phase that #2177's section audits. Nothing in it is specific to type-declaration gaps, and the first audit's result for this issue stands.

## Whole run

- Check 1: R1 A is specified, recorded in the change doc, and pinned on both sides. #2's untested cell is covered. No requirement of either issue is left unaddressed.
- Checks 8 and 9: `rg "TODO|#[0-9]{3,}"` over the two changed test files finds nothing. The delta stays inside the run's spec, change doc, and tests.
- Check 10: the two split tests follow R1 A, and the region test follows P3 B, C2, and FMT-BLANK-013 (hint 1). The change doc's *Before* blocks match main's output, which 20 ran from a main worktree. The first audit also recorded that main keeps that blank line.
- Check 11: no production code changed.
- Commands: `scripts/format.sh /tmp/aud24`, run twice (2 of 2 formatted, then 0 of 2), and `scripts/lane-check.sh`. No build or test was run, since no finding turns on one.
