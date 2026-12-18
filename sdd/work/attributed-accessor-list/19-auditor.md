Role: auditor
Commit: fb662b5
Verdict: #1552: pass; #2059: pass, text cleanup (whole run: pass, text cleanup)

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I set nothing aside.

State verified: the checkout is fb662b562563eb94d9480106836c169aa94c0ba7. `git ls-remote origin refs/heads/main` gives 42be21379268ba5f995a65504f63407942e1c3a2, as the prompt says, and it is an ancestor of HEAD. `git diff f40618c..HEAD` is what 15–18 describe: FMT-BREAK-024's lead-in, both bullets, and `Why:` (`sdd/specs/formatter/line-breaks-attributes-accessors.md`); the change doc (*What*, *What stays*, the *inside the list* subsection with `U` and `V`, the 2A *Decisions* paragraph, the cited commit 8f309c3); ten tests and the class summary in `AttributedAccessorListInsideJoinTests.cs`; and `sdd/work/`. No file under `src/` changed (`git diff --name-only f40618c..HEAD -- src`: none), and 8f309c3 and HEAD have the same `src/`. `scripts/lane-check.sh behavior-change`: confirmed.

Scope: architecture repair for decision 15 (`00-lead.md`), delta against f40618c. The repair did not grow into another surface. It changed no compiled code, so the compiled-behavior evidence of 09 and 14 is reused byte-identical. I audited the restated judging point against the code, the counterparts that point reaches (FMT-BREAK-027, FMT-BREAK-032, `AccessorListLayout`, the accessor pass of `AttributeTargetFormattingRewriter`, the order in `LineBreakPhase.CreateRewriters`), the other places that state the point, and the ten new tests.

Method: static tracing; then `scripts/format.sh`, two passes, over one fixture of eight members of the class that 14 and 16 did not name (LF and a CRLF copy), on HEAD and on a temporary worktree of 42be213. Fixture and worktree are under `/tmp/aud19/`, now deleted. I ran no `build.sh` or `test.sh`, so the timing log has no line from me.

## thoenissen/Reihitsu#1552

### Scope
Repair delta against f40618c. The repair touches no #1552 statement, cell, or test (15, 16). `LineBreakBehindAParamListLaysTheListOutInFrontOfAnInitializer` has an initializer; it pins main's output and agrees with the initializer bullet (the list is judged through its closing brace).

### Findings
_None._

### Guard scope
_N/A — no guard changed; see Whole run._

### Policy ownership
_N/A — unchanged from 09-auditor.md._

### Assertion adequacy
_N/A — no #1552 test added or changed._

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2059

### Scope
Repair delta against f40618c.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs`, `<remarks>` of `ApplyToAttributedAccessorList` (lines 85–89) | FC-031 | – | same requirement | The remark says the attribute placement calls the method "once every rewriter of the phase that joins a line break in the declaration has run, so the declaration is judged on the lines the phase gives it". After decision 15, FMT-BREAK-024 states the judging point differently: the declaration is judged before the phase shapes and places the accessors' attribute lists, and that later step does join line breaks inside the judged span (`int U { get; [param: A]⏎set; }`, `int V { get; [param: A]⏎[param: B] set; }`), which still count. So the remark restates the claim that #3 corrected in the spec and the change doc. The code is right and the class summary of `AttributeTargetFormattingRewriter` is right ("lays out … on the lines the phase gave its declaration, and then shapes and places the accessors' lists on that layout"); only this remark is wrong. It is confined to a comment, so it cannot reach compiled behavior, diagnostics, or rule metadata. Not a repeat of #3: no decision fails between components, and the behavior holds for every member. | Reword the remark to the spec's point: the accessor pass calls it after every other rewriter of the phase, before it shapes and places the accessors' attribute lists, so a line break that only that shaping and placement removes still counts (FMT-BREAK-024, FMT-BREAK-032). Prove it with `scripts/verify-text-only.sh`. |

### Guard scope
_N/A — no guard or predicate changed; the one decision whose statement changed is in Whole run._

### Policy ownership
_N/A — no owner changed; see Whole run for the places that state the judging point._

### Assertion adequacy
Every new test calls `AssertRuleResult`, which checks the exact output under LF and CRLF, the line ending of the output, that a second pass leaves it unchanged, and that every phase run alone leaves it unchanged (`FormatterTestsBase.AssertRuleResult`, `PhaseStabilityCheck.Verify`). Every test carries `[Requirement("FMT-BREAK-024")]`.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AttributedAccessorListInsideJoinTests.LineBreakBehindAParamListOfTheSetterLaysTheListOut` (`U`) | A line break that only the `param:` placement removes counts | List kept on the declaration's line (`int U { get; [param: A] set; }`) | `AssertRuleResult` | adequate |
| `…LineBreakBetweenTwoParamListsTheSetterMergesLaysTheListOut` (`V`) | A line break that only the merge removes counts; the merge is still applied | List on the line, or the lists left unmerged | `AssertRuleResult` | adequate |
| `…LineBreakBehindTwoParamListsTheSetterMergesLaysTheListOut` | A line break behind two lists counts, merge and placement both applied | List on the line | `AssertRuleResult` | adequate |
| `…LineBreakBehindAParamListNextToAnotherAttributedAccessorLaysTheListOut` (`P2`) | Same, with a declaration-layout list on the other accessor (FMT-BREAK-027 for `[A]`) | List on the line, or `[A]` sharing `get`'s line | `AssertRuleResult` | adequate |
| `…LineBreakBehindAParamListLaysTheListOutInFrontOfAnInitializer` (`P5`) | Same, in front of an initializer | List on the line, or `= 1;` moved off `}` | `AssertRuleResult` | adequate |
| `…LineBreakBehindAParamListOfAnIndexerSetterLaysTheListOut` | Indexer sibling (FC-016) | List on the line | `AssertRuleResult` | adequate |
| `…LineBreakBehindAParamListOfAnInitAccessorLaysTheListOut` | `init` sibling | List on the line | `AssertRuleResult` | adequate |
| `…LineBreakBehindATypevarListOfTheSetterLaysTheListOut` | The other parameter-layout target | List on the line | `AssertRuleResult` | adequate |
| `…LineBreakBehindAParamListOfTheGetterLaysTheListOut` | The first accessor | List on the line | `AssertRuleResult` | adequate |
| `…ParamListOfTheSetterOnTheLineKeepsTheListOnItsLine` | The other side of the boundary (FC-003) | List laid out | `AssertRuleResult` (already-formatted form) | adequate |

Check 10: every new expected value is main's output for its input, and decision 15 keeps that output (a rare shape decided by the lead, recorded in the change doc's 2A *Decisions* paragraph and listed for the PR Review notes). The `param:` list's position inside the laid-out list is one that FMT-BREAK-027 leaves unspecified; the tests pin main's position, which nothing changes. No expected value is changed by the run, so no output is in question and there is no `undecided output`.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ The refusal by cause holds for every member I enumerated (Whole run); no member fails.

### Hints
_None._

### Follow-up candidates
- In a laid-out accessor list, an accessor's `return:` list behind its `param:` list does not start its own line: `int A2 { get; [param: A]⏎[return: B]⏎set; }` gives `get;`, then `[param: A] [return: B]`, then `set;`. FMT-BREAK-027 requires every attribute list of an accessor to start its own line; it leaves only the `param:` list's own placement unspecified. Output is identical on main (42be213), stable on a second pass, and the same under CRLF. Damage: none (no token, comment, or trivia lost; it compiles as written). Corpus: no corpus hit (`rg '\[param:' src` finds none on an accessor; Scruffy not checked), so a rare shape → `register` under the follow-up filter. Structural cause: the placement in `AttributeTargetFormattingRewriter.TryApplyPlacementToList` decides only the gap behind each list, through the list's own mode (`TryGetTokenAfterAttributeList`). So the gap between two lists of different targets is decided by the first list alone: a `SingleLine` (parameter-layout) list pulls up the next list, whose own "start its own line" is never applied to its leading gap. Unrelated to the run's change.

## Whole run

### Previous findings
| # | Status | Why |
|---|---|---|
| 1 | closed | Closed in 14; the repair does not touch its members, and the code is unchanged. |
| 2 | closed | Closed in 14; the comment is unchanged. |
| 3 | closed | Decision 15 refuses the class by its cause, and the spec and change doc now state the cause: the declaration is judged before the phase shapes and places the accessors' attribute lists (FMT-BREAK-032, FMT-BREAK-027), so a line break that only that step removes counts. Every member 14 listed now agrees with the restated FMT-BREAK-024 and is pinned with its main output: `P1` (`U`), `P2`, `P5`, the indexer, `init`, `M1` (`V`), `[param: A] [param: B]⏎set;`, `[typevar: A]⏎set;`, and `[param: A]⏎get;`. `[param: A, B]⏎set;` is not tested, but I ran it (below): laid out, as stated. The members 14 named as holding (`[method: A]⏎set;`, `[A]⏎get;`, a line break between accessors) are unchanged. |
| 4 | new | See thoenissen/Reihitsu#2059. |

### Findings
See #4 under thoenissen/Reihitsu#2059. No other finding.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Attributed accessor list on one line (FMT-BREAK-024, second sentence) | `AccessorListLayout.ApplyToAttributedAccessorList` → `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists`, from the first token behind the declaration's own attribute lists through the list's `}`. It runs in `VisitPropertyDeclaration`/`VisitIndexerDeclaration` of the accessor pass, which is the last rewriter in `LineBreakPhase.CreateRewriters` (line 61). That is before `base.Visit…` reaches the accessors, whose `FormatAttributeLists` runs `ShapeAccessorAttributeLists` and `ApplyPlacement`. No other step of the accessor pass edits the declaration in between. | Restated FMT-BREAK-024: "on the lines this phase gives it before it shapes and places the attribute lists of the declaration's accessors"; FMT-BREAK-032's `Why:` (the shape is decided behind that layout); FMT-BREAK-027 (a `param:`/`typevar:` list on an accessor left unspecified) | Agree. Every join the first bullet lists is made by an earlier rewriter: the non-accessor attribute pass (line 55) for FMT-BREAK-027, `ContinuationJoinRewriter` for FMT-BREAK-041, and the list and chain joins for FMT-BREAK-011/-019/-056/-058/-061. The only removals after the judgment are a `SingleLine` placement (`AttributeTargetFormattingShared.UsesParameterLayout`: `param:`/`typevar:` on an accessor) and the merge (`UsesMergedListShape`), which are exactly what the second bullet names. | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether an attributed accessor list stays on the declaration's line | `AccessorListLayout.ApplyToAttributedAccessorList`, with `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists` as the shared measure (also read by `AttributeTargetFormattingRewriter.StandsInOneLineProperty` and the analyzers through SHARED-ATTR-006/-014); unchanged since 09 | one owner |
| Statement of the judging point | FMT-BREAK-024 (normative); FMT-BREAK-032 `Why:` (consistent); change doc *What*, *What stays*, 2A *Decisions* (record, consistent); `AttributeTargetFormattingRewriter` class summary (consistent); `AccessorListLayout.ApplyToAttributedAccessorList` remarks (not consistent, #4); test class summaries of `AttributedAccessorListInsideJoinTests` (updated, consistent) and `AttributedAccessorListJoinedDeclarationTests` (only about a declaration the phase joins onto one line, which `U` is not, so consistent) | #4 |

### Failure classes dismissed
- **Compiled-behavior classes (FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-043, FC-045, FC-046):** the repair changes no file under `src/`; the evidence of 09 and 14 stands byte-identical. I also ran the members below on HEAD and main: identical, stable on a second pass, LF and CRLF the same, the `/* c */` comment kept on its line.
- **FC-001, FC-002, FC-016 (enumerated by cause, check 3):** the class is a line break inside the judged span that the accessor pass removes after the judgment. Its axes and members:
  - removal: `SingleLine` placement of a parameter-layout list; merge of same-target lists;
  - target: `param:`; `typevar:`; an unrecognized specifier, which takes `SeparateLine` on an accessor and so removes nothing;
  - token behind the list: the accessor keyword; a modifier; another list of the same target; another list of a declaration-layout target;
  - owner: property; indexer (event accessors always have bodies, so they never reach the second sentence);
  - accessor: `get`, `set`, `init`;
  - trivia in the gap: none; a `/* */` comment, which keeps the line break.

  On top of 14's and 16's members, I ran `[param: A]⏎private set;`, `[param: A]⏎[return: B]⏎set;`, `[return: B]⏎[param: A] set;`, `[param: A] /* c */⏎set;`, `[A]⏎[B] get;`, the indexer `[param: A]⏎[param: B] set;`, `[param: A, B]⏎set;`, and `[param: A] [typevar: T]⏎set;`. Each is laid out, as the restated second bullet says. The only oddity, the `return:` list's line in the second member, is pre-existing and outside the run (follow-up candidate under #2059).
- **FC-003:** both sides are pinned (nine laid-out cases and `ParamListOfTheSetterOnTheLineKeepsTheListOnItsLine`; the one-line merge is pinned by `NoElasticPhaseOutputTests`).
- **FC-017:** `AssertRuleResult` checks exact output under LF and CRLF, a second pass, and phase stability.
- **FC-031:** #4.
- **FC-032:** no compiled change after the roles' runs; the cleaner's Release build (17) is on the same `src/`.
- **FC-033, FC-034:** the tests use the change doc's own `U` and `V` and 14's members verbatim, under LF and CRLF.
- **FC-035:** the expected values are main's output, which neither main nor HEAD changes and which decision 15 keeps; no value comes from a patched build.
- **FC-037:** no comment-only claim about `src/` in this repair.
- **FC-044:** the repair ends the prediction question by refusing by cause; nothing models a later step.

Check 8: no `TODO`, no tracker reference in the added test code. Check 9: lane check confirmed; nothing outside the run's scope. Check 11: no production code added.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
See thoenissen/Reihitsu#2059.

### Checks run
- `scripts/format.sh`, two passes, on HEAD over one fixture of eight members (LF and a CRLF copy), and once on a temporary 42be213 worktree: identical output, stable.
- `scripts/lane-check.sh behavior-change`: confirmed.
- No `build.sh` or `test.sh`. The worktree and fixtures are deleted.
