Role: auditor
Commit: df658984cf1fb71749e973a4f016b52316b4a2f8
Verdict: #1440: pass; #2179: pass; #2153: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `df658984cf1fb71749e973a4f016b52316b4a2f8`, clean working tree. Base `origin/main` `681eb32c2a25c6f0650c016882e94a6d05779b12`: `git ls-remote` gives the same SHA, and it is an ancestor of HEAD.
- Repair delta against `c2a030ba46895e924d07d6a3bd29f9d9becf7350`, the commit audited in `12-auditor.md`. The repair diff matches handovers 13 to 17:
  - `ArgumentListSpacingRule` now decides through `AttachedPartGapUtilities.StartsAttachedPart`;
  - `RangeOperatorSpacingRule` replaces `IsSpreadOperator` with `TouchesWithADot`;
  - five new test methods in `RangeOperatorSpacingTests`;
  - FMT-SPACE-024, 031, 032 and 040, the `Uses` row, and the change doc;
  - the handovers.
- Scope did not grow. No new requirement, surface, or component was added.
- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.
- I ran no test script. The fixtures ran through the CLI (`scripts/format.sh`), first at HEAD and then at `681eb32` in a temporary worktree, which I have removed. All fixtures are in `/tmp/aud18/`, outside the repository. I also ran `scripts/compile-fixture.sh` and `scripts/trace.sh`.

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member the finding listed now holds on one line, both passes stable. CLI at HEAD on `/tmp/aud18/Dots.cs`: `a[.. ..]`, `a[1.. ..2]`, `a[.. ..2]`, `a[1.. .5]`, `a[i.. .5e-1]`, `a[i.. .5d]`, `a[.. .. ..]`, `a[(..).. .5]`, `$"{1.. .5}"`. On the decided side the gap is still removed: `a[0.5..1.5]`, `a[.5..i]`, `..5`, `i..`, `k => ..k`, `[.. a, .. ..5]`, `[.. ..i]`. `compile-fixture.sh` on the output: only CS0029 and CS9212 (semantic), with no CS8635 and no syntax error. The guard is now stated by the cause, as asked. A joined-line member fails, but it fails in the line-break join and fails the same way on `main`. It is not this rule and not a repeat (see *Hints* and *Follow-up candidates*) |
| 2 | closed | `ArgumentListSpacingRule` decides through the shared owner, restricted to a `(` or `[` on the right. The owner's set covers the old private set (`BaseObjectCreationExpressionSyntax` is the owner's object creation plus implicit object creation) plus `WithElementSyntax`. The summary states parity for the extra members: `KeywordSpacingRule.GetNewKeywordSpacing` returns 0 for an implicit `new (`, and `WithSpacingRule` returns 0 behind a `with` element keyword. Both come earlier in `SpacingPolicy`. CLI: `B (a)`, `this (0)`, `new D ()`, `new ()`, `s [0]`, `n? [0]`, `n! [0]`, `f (1)` give `B(a)`, `this(0)`, `new D()`, `new()`, `s[0]`, `n?[0]`, `n![0]`, `f(1)` |
| 3 | closed | Lines 1372, 1906, 2045, and 2063 now name FMT-SPACE-034 or FMT-SPACE-035. `rg` over the spec for the remaining "keep(s) its/their gap" sentences found none about a gap that FMT-SPACE-034, 035, or 040 decides |

## thoenissen/Reihitsu#1440

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| FMT-SPACE-034: `(` or `[` attached to the token in front | `right` is `(` or `[` and `AttachedPartGapUtilities.StartsAttachedPart(right)` | `StartsAttachedPart` itself (line-break join FMT-BREAK-039/040, precheck FMT-UNSUP-014, attached-part code fixes) | One predicate. The owner's `?` and `!` members are excluded by the kind check, and are decided by `NoSpaceSpacingRule` as before. `with(` and an implicit `new(` are decided earlier with the same 0 | agree |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which `(` and `[` belong tight to the token in front | `rg "ElementAccessExpressionSyntax\|InvocationExpressionSyntax\|ObjectCreationExpressionSyntax\|ConstructorInitializerSyntax\|PrimaryConstructorBaseTypeSyntax\|StartsAttachedPart" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing` finds only `ArgumentListSpacingRule` → `StartsAttachedPart`. The other hits decide other gaps: `KeywordSpacingRule.cs:60` (`new`), and `SingleSpaceSpacingRule.cs:65` (the ctor initializer's `:`) | one owner |

### Assertion adequacy
_N/A — the repair added no #1440 test. The finding-2 repair changes no output, and `14-test-implementer.md` lists the existing tests that pin every cell where the private set and the owner differ. I checked that list against the owner's switch, and it is complete._

## thoenissen/Reihitsu#2179

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| FMT-SPACE-040: a gap beside a range's `..` is 0 unless the token on the other side touches it with a dot | `left` is a range `..` and `right.Text` starts with `.`, or `right` is a range `..` and `left.Text` ends with `.`. Evaluated only when one side is a range `..` | The C# lexer, for which three adjacent dots read as `...` (CS8635) | The tokens whose text starts or ends with `.` next to a range `..` are another `..` (range or spread) and a real literal without an integer part (`.5`, `.5f`, `.5m`, `.5d`, `.5e1`). A `.` token cannot neighbour a range `..` in parseable code, and C# has no `5.` literal. Each clause can be falsified on its own: the left clause alone by the spread row (`[.. ..5]`), the right clause alone by the `.5` rows | agree |
| FMT-SPACE-040 versus FMT-SPACE-039 | `r.End.. switch` | `SwitchExpressionKeywordSpacingRule`, earlier | unchanged | agree |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a gap beside a range's `..` may be emptied | `rg 'StartsWith\("\.\|EndsWith\("\.\|DotDotToken' src`: `RangeOperatorSpacingRule.TouchesWithADot` only (`RH3002ReadingChangeUtilities` checks a `..` token kind for an analyzer decision) | one owner of this rule's boundary |
| Whether two tokens written without a gap read back as the same two tokens | `rg "TokenSeparationUtilities\|WouldMerge" src`: `Reihitsu.Core/TokenSeparationUtilities.WouldMergeIntoOneToken`, used by `LineBreakTriviaUtilities.CreateJoinSeparator`, `ExpressionBodyToBlockConverter`, and RH3002. The range rule does not use it | The two decide different gaps: the join's minimal separator, and one rule's boundary. `TouchesWithADot` is the cheap cause check finding #1 asked for. They disagree on `..` + `..`: the shared predicate finds no merge, and the parser rejects `....`. The shared predicate is the one in error, and it was already in error on `main` (see *Follow-up candidates*). The rule's check is correct, so this is no PR defect. Accepted |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleGapNextToADotIsKept` | The third FMT-SPACE-040 example, verbatim | `....`, `...5`, or a kept gap on the range's other side | `AssertRuleResult`: exact output, second pass, per-phase parse-back, LF and CRLF | adequate |
| `GapBetweenARangeAndADotKeepsItsSpacing` (11 rows) | The dot gap keeps one space, collapsed from a run or a tab. The other gap is removed. Covers both sides, all real-literal suffixes, and an index operand | A glued dot (fails parse-back), an uncollapsed run, or a kept other gap | `AssertRuleResult` | adequate |
| `DotInsideANeighbourDoesNotKeepTheGap` (4 rows) | The other side of the boundary: a dot inside the neighbour (`0.5`, `5.0`, member access on either side) does not keep the gap | A kept space, which would expose a `Contains(".")` or token-kind guard | `AssertRuleResult` | adequate |
| `CommentBetweenARangeAndADotKeepsItsPlace` | A comment in the dot gap keeps its place, and the dot gap keeps its space behind the comment | `/* c */.5`, or a moved comment | `AssertRuleResult` | adequate |
| `LineBreakBetweenARangeAndADotDoesNotGlueTheDots` | A joined `..`⏎`.5` keeps the join's separator, and a directive line break is kept | `arr[i...5]`, or a lost directive | `AssertRuleResult`. The directive row's column 20 is `main`'s layout: the CLI at `681eb32` gives the same column | adequate for `.5`. The `..`⏎`..` join is not covered; it fails on `main` too, in the line-break phase (*Hints*) |

## thoenissen/Reihitsu#2153

No change in the repair. The verdict of `12-auditor.md` stands.

## Whole run

### Checks
- **Check 1.** FMT-SPACE-040 as amended holds for every example and every cell listed under finding #1. Every other requirement the run names is unchanged by the repair, and the evidence in `12-auditor.md` still holds for it. FMT-SPACE-034's outputs did not change (CLI above).
- **Check 7.** `TouchesWithADot` is evaluated only behind the range check, so it costs O(1) per pair. The summaries of both changed rules describe the new code. Removing the unused `Microsoft.CodeAnalysis.CSharp.Syntax` using from `ArgumentListSpacingRule` is correct, and the cleaner's build reports 0 warnings.
- **Check 8.** No `TODO`, no commented-out code, and no tracker number in the changed source or test lines. The changed summaries are accurate.
- **Check 9.** The repair touches only the two rules, one test file, the spec, the change doc, and `sdd/work`.
- **Check 10.** Every new expected value is decided by one of these:
  - FMT-SPACE-040's statement and third example;
  - FMT-SPACE-002's collapse (the run and tab rows);
  - leaving the dot gap as written for a rare, non-compiling class. That is a refusal under `sdd/policy.md`, *Code-fix coverage*, and not an output question;
  - `main`'s unchanged line layout (the directive row, checked at `681eb32`).

  `[.. ..5]`, the one compiling member, keeps the output recorded in decision 7.
- **Check 11.** The guard is a cheap check on the cause, and it serves no declared unsupported shape. Its deletion of `IsSpreadOperator` is recorded.

### Failure classes dismissed
- FC-001, FC-002, FC-003: guard-scope tables above. Both sides of the dot boundary are tested on each side of the `..`.
- FC-004, FC-005, FC-019, FC-020, FC-021: the rules change no trivia. Comment and directive cells are tested for the dot gap. A plain `//` comment puts a line break in the gap, which FMT-SPACE-001 leaves alone.
- FC-006: the range's dot cells parse at HEAD (`compile-fixture.sh`: no CS8635). FMT-SPACE-034's outputs are unchanged.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix changed.
- FC-010, FC-011, FC-012, FC-017: every fixture is stable on a second CLI pass, and `AssertRuleResult` checks LF, CRLF, a second pass, and per-phase stability. FC-012 is not reached: the join's `....` happens before the spacing phase and is the same on `main`.
- FC-013, FC-014: no analyzer changed; the repair changes no output RH6xxx reads.
- FC-015, FC-016: policy tables above. The sibling shapes of finding #1 are covered by the cause check.
- FC-022: literal text is only read (`StartsWith`), never changed.
- FC-023 to FC-029, FC-036, FC-045: not reached by a dot or argument-list boundary. `FormatNode` reaches the same rules through the same policy.
- FC-031: the changed summaries are accurate. Two imprecise texts are in *Hints*.
- FC-032: no result from before the repair is reused for the changed rules. The implementer ran the RH3202 tests after the change.
- FC-033, FC-034, FC-035: the tests use finding #1's own inputs. The expected values come from the spec example and FMT-SPACE-002, and the one CLI-derived layout is `main`'s.
- FC-037: not a text-only change.
- FC-038 to FC-042: no shape is declared unsupported.
- FC-044: the guard reads token text only and models no computed result.
- FC-046: O(1) per token pair.

### Architecture findings
_None._ The `..` + `..` disagreement between `TokenSeparationUtilities.WouldMergeIntoOneToken` and the parser is pre-existing and fails identically on `main`. It is a follow-up candidate that names its structural cause, not an architecture finding of the run.

### Hints
- **Joined `..`⏎`..` glues the dots (pre-existing).** `var q = a[1 ..⏎..2];` becomes `a[1....2];`, and `var r = a[..⏎..];` becomes `a[....];`. The CLI writes the file, and a second run skips it as a syntax error.
  - `scripts/trace.sh` shows the dots are glued by `LineBreakPhase`: `a[1 ....2]`. The spacing phase then only removes the gap in front of the outer `..`.
  - On `main` (`681eb32`) the CLI gives `a[1 ....2]` and `a[....]`, which is the same defect.
  - This is the joined-line axis of finding #1's class, but the failing component is the join's separator, not FMT-SPACE-040. It is neither PR-caused nor a repeat of #1, and the repair's join test covers only `..`⏎`.5`, which holds.
  - Only non-compiling inputs reach it: a spread in front of a range is not joined (`LineBreakBetweenASpreadAndARangeIsKept`).
- FMT-SPACE-040's *Why* says a dot gap "stays as written". The statement it explains says the gap "keeps the author's spacing, collapsed" (`[..  .. n]` → `[.. ..n]`). This is imprecise rationale text, and no output differs.
- The `SpreadInFrontOfARangeKeepsItsGap` summary still speaks of "the boundary the rule states for a spread element". The rule now states the boundary by the dot. The summary is still true for its cells.

### Follow-up candidates
- **Line-break join writes no separator between two `..` tokens.**
  - Input: a line break between a range's `..` and an inner range's `..` (`a[1 ..⏎..2]`, `a[..⏎..]`).
  - Output: `a[1....2]` and `a[....]`, at HEAD and on `main` alike.
  - Damage: a file that parses is written so that it no longer parses (CS8635). This breaks FMT-PIPE-021 and FMT-BREAK-031's minimal-separator promise. Only inputs that do not compile reach it.
  - Corpus: no hit in `src/` (`rg '\.\.\s*$'` finds only spreads with no `..` neighbour). `thoenissen/Scruffy` is not available here.
  - Structural cause: `TokenSeparationUtilities.WouldMergeIntoOneToken` compares only the kinds and texts of the lexed concatenation. For `..` + `..` it reports no merge (`CreateJoinSeparator` wrote none), although the parser rejects the result. `RangeOperatorSpacingRule.TouchesWithADot` makes the same fusion decision separately and correctly, so once the shared predicate is repaired, the two are a cleanup candidate.
- F1 to F5 of `00-lead.md` stand.
