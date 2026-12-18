Role: auditor
Commit: f40618c
Verdict: #1552: pass; #2059: findings (whole run: findings)

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I set nothing aside.

State verified: the checkout is f40618c3527c1e3a7a4fcb83e671cf3839eb786a. `git ls-remote origin refs/heads/main` gives 42be21379268ba5f995a65504f63407942e1c3a2, as the prompt says, and it is an ancestor of HEAD. `git diff d5d0dfd..HEAD` is what 10–13 describe: the FMT-BREAK-024 bullets, the change doc (*What*, *What stays*, the new *Visible output changes* subsection, the 2A paragraph), one summary comment in `AttributeTargetFormattingRewriter.cs`, one new formatter test file (6 tests), one RH5530 analyzer test, one RH5530 formatter test, and `sdd/work/`. `scripts/lane-check.sh behavior-change`: confirmed. The commit the change doc cites (6713546) exists.

Scope: repair delta against d5d0dfd. The repair did not grow into another surface; production code differs from d5d0dfd only in one summary comment (12-cleaner.md: `verify-text-only.sh` PASS), so the 09 evidence on compiled behavior is reused byte-identical. I audited the changed spec statements against the code, the counterparts they reach, and the new tests.

Method: static tracing, then `scripts/format.sh` twice over fixtures under `/tmp/aud14/` (now deleted), on HEAD and on a temporary worktree of 42be213 (removed), LF and one CRLF fixture. No `build.sh` or `test.sh` run, so the timing log has no line from me.

## thoenissen/Reihitsu#1552

### Scope
Repair delta against d5d0dfd. The repair touches no #1552 statement or cell (10-spec-author.md); the one #1552-shaped fixture I re-ran (`int D1 { [A] get; set; } = new[] { 1,⏎2 }.Length;`) still gives the 09 output, on the line, initializer as without the attribute.

### Findings
_None._

### Guard scope
_N/A — the repair changes no guard; see Whole run._

### Policy ownership
_N/A — unchanged from 09-auditor.md (production code byte-identical apart from one comment)._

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
Repair delta against d5d0dfd.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | high | `sdd/specs/formatter/line-breaks-attributes-accessors.md` FMT-BREAK-024, both bullets *A line break the phase joins does not count* and *A line break the phase keeps counts*; `sdd/changes/2026-12/attributed-accessor-list.md` *What* (second bullet's new paragraph, *What stays*) and *Decisions* (2A paragraph); `AttributeTargetFormattingRewriter.VisitPropertyDeclaration`/`VisitIndexerDeclaration` (layout decided) before `ShapeAccessorAttributeLists` and `ApplyPlacement` (merge and `SingleLine` placement of `param:`/`typevar:` lists); tests | FC-002, FC-016 | #1 | same requirement | The repaired spec states by cause that a line break the phase joins inside the list does not count, and lists "one between the list's braces, its accessors, and their attribute lists" as a line break the phase does *not* join. Both are false for a line break behind an accessor's `param:` (or `typevar:`) attribute list, or between two such lists: the accessor pass joins it (placement in parameter layout, FMT-BREAK-027 leaves it unspecified but the code collapses it; merge, FMT-BREAK-032), but only after `ApplyToAttributedAccessorList` has judged the declaration with the line break in it, so the list is laid out. Counterexample, `abstract class C { int P1 { get; [param: A]⏎set; } }`: HEAD (and main, identical) gives `int P1`, `{`, `get;`, `[param: A] set;`, `}` on separate lines, LF and CRLF, stable on a second pass. The joins bullet, and decision 12's recorded reason ("only a line break the phase keeps counts; the same declaration written without it keeps its list on its line"), give `int P1 { get; [param: A] set; }`, which is what the code gives for that declaration written on one line. The two bullets give different outputs for the same input, and the code follows neither consistently with the stated cause. This is a member of #1's class (a line break inside the attributed accessor list that the phase joins, judged against the point where the decision is taken) that #1's enumeration did not name; 09 listed `{ [A]⏎get; set; }` as kept, which holds only for a target in declaration layout. No damage; no corpus hit (`rg '\[param:' src` finds none on an accessor; Scruffy not checked), so a rare shape. Members below. | Repeat of #1: decided under `findings.md`, *A repeated class*. Refusing the class by its cause keeps main's output and needs no code: state in FMT-BREAK-024 and in the change doc that the declaration is judged on the lines the phase gives it before it shapes and places the accessors' attribute lists (FMT-BREAK-027, FMT-BREAK-032), so a line break between an accessor's attribute lists and its accessor, or between two of those lists, counts also where that placement or merge then removes it; record it beside decision 12 as a rare shape; add one test pinning `int P1 { get; [param: A]⏎set; }` laid out. Making the code follow 2A's reason here would mean placing `param:` lists before the layout decision, production growth for a rare shape (`sdd/policy.md`, *Special cases do not grow the source*), and is not suggested. |

Members of finding #3. The class is a line break inside the attributed accessor list that the accessor pass itself removes after the layout decision. Each was formatted on HEAD and on main, two passes; all outputs are stable and identical on HEAD and main.

- **Fail (laid out, the line break removed in the laid-out list; the stated cause gives the list on the line):**
  - property `int P1 { get; [param: A]⏎set; }` (also under CRLF);
  - with another attributed accessor `int P2 { [A] get; [param: A]⏎set; }`;
  - with an initializer `int P5 { get; [param: A]⏎set; } = 1;`;
  - indexer `public abstract int this[int a] { get; [param: A]⏎set; }`;
  - `init` in a record `public int I1 { get; [param: A]⏎init; }`;
  - merge across the line break `int M1 { get; [param: A]⏎[param: B] set; }` → `[param: A, B] set;`, and behind two lists `[param: A] [param: B]⏎set;`, and behind a merged list `[param: A, B]⏎set;`;
  - invalid targets that still compile (CS0658 is a warning): `[typevar: A]⏎set;`, `[param: A]⏎get;`.
- **Hold (line break kept, laid out, as the keeps bullet says):** `[method: A]⏎set;`; `[A]⏎get;` (`S`, tested); between accessors.

### Guard scope
_N/A — the repair changes no guard or predicate; the one decision whose statement it changed is in Whole run._

### Policy ownership
_N/A — unchanged from 09-auditor.md._

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AttributedAccessorListInsideJoinTests.PropertyWithMemberAccessWrappedBehindTheDotInAnAccessorAttributeArgumentKeepsTheListOnItsLine` (`P`) | Chain join inside the list does not count | List laid out (main's output, which fails) | `AssertRuleResult`: exact output, LF+CRLF, second pass, phase stability | adequate |
| `…SecondAccessorWithMemberAccessWrappedInFrontOfTheDotKeepsTheListOnThePropertyLineBehindAnInitializer` (`Q`) | Leading-dot join on the second accessor, with an initializer | List laid out | `AssertRuleResult` | adequate |
| `…IndexerWithMemberAccessWrappedInAnAccessorAttributeArgumentKeepsTheListOnItsLine` | Indexer sibling (FC-016) | List laid out | `AssertRuleResult` | adequate |
| `…QualifiedNameWrappedInAnAccessorAttributeArgumentBeforeTheLayoutKeepsTheListOnItsLine` (`R`) | A join before the old layout point stays on the line | List laid out | `AssertRuleResult` | adequate |
| `…LineBreakBetweenTheAccessorAttributeListAndItsAccessorLaysTheListOut` (`S`) | Kept side (FC-003), declaration-layout target | List on the line | `AssertRuleResult` | adequate; the `param:` side of the same gap is unpinned (#3) |
| `…KeptBinaryOperatorWrapInAnAccessorAttributeArgumentLaysTheListOut` (`T`) | Kept wrap inside the list lays it out | List on the line, or wrap joined | `AssertRuleResult` | adequate |
| `RH5530…AnalyzerTests.VerifyDiagnosticForAccessorAttributeWithMemberAccessWrappedInItsArgument` | Analyzer judges as written (SHARED-ATTR-006) | No diagnostic | `Verify` with markup | adequate |
| `RH5530…FormatterTests.VerifyFormatterJoinsMemberAccessWrappedInAccessorAttributeArgumentAndKeepsTheListOnItsLine` | Input reported; output exact and analyzer-clean (FC-013) | Diagnostic on output, other output | `VerifyFormatter(source, fixed, expected)`: LF+CRLF, analyzer on input/output/second pass, phase stability | adequate |

Check 10: the expected values of the changed cells (`P`, `Q`, the indexer) are decided by decision 12 (answered pattern of 2A, rare shape, listed for the PR Review notes); `R`, `S`, `T` equal main. The change doc's *After* was produced with the code, but every changed value is fully determined by the decided rule (list on the line, joined member access), so FC-035 does not apply. No `undecided output`.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None as a new structure._ #3 repeats #1's class; the lead decides it under `findings.md`, *A repeated class*.

### Hints
_None._

### Follow-up candidates
- A line break in front of an accessor's `;` inside a laid-out attributed list is kept as a continuation (`int B1 { [A] get⏎; set; }` → `get` then `;` indented on the next line), identical on main; so are line breaks inside the brackets of an accessor attribute list (`[⏎A]`, `[A⏎]`, `[return:⏎A]`). No damage (no token or trivia lost, stable), no corpus hit, so a rare shape: `register` under the follow-up filter. Unrelated to the run's change (identical on main).

## Whole run

### Previous findings
| # | Status | Why |
|---|---|---|
| 1 | closed | Every member 09 listed now agrees with the repaired spec and change doc: the chain-joined members are stated as changed and pinned (`P`, `Q`, indexer, plus RH5530 tests); the before-layout joins are stated as already on the line (`R` pinned); the kept members (`[A]⏎get;`, `[A(1⏎+ 2)]`, line break between accessors) are stated and pinned (`S`, `T`, existing `LineBreakInsideTheAttributedAccessorListLaysTheListOut`). I re-ran `[A(new[] { 1,⏎2 })]` and three other array-creation shapes, `[A(1⏎)]`, `[A(X =⏎1)]`, `[A(x:⏎1)]`, `[A(typeof(⏎int))]`, `[A(-⏎1)]`, `[A<int,⏎string>]`, `[A(b ? 1⏎: 2)]`, `[A(1, 2,⏎3)]`, `[A,⏎B]`, `[A]⏎[B]`, `private⏎set;`: each agrees with the repaired statement and equals main. The failing member outside its enumeration is #3. |
| 2 | closed | Summary of `StandsInOneLineProperty` updated (6296a0e); it now matches `IsSingleLineExcludingAttributeLists`; text-only proof PASS (12). |
| 09 hint (rewriter modes as nullness) | not a finding | Decision 14. |

### Findings
See #3 under thoenissen/Reihitsu#2059. No other finding.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Attributed list on one line | `ApplyToAttributedAccessorList` → `IsSingleLineExcludingAttributeLists` on the accessor pass's input tree, before that pass shapes and places the accessors' lists (unchanged since 09) | Repaired FMT-BREAK-024 text: "on the lines this phase gives it", a joined line break inside the list does not count, a line break between accessors and their attribute lists is not joined | Agree for every join made by an earlier rewriter; disagree for the line break the accessor pass itself removes behind a `param:`/`typevar:` list | #3 |

### Policy ownership
_N/A — no owner changed in the repair; 09's table stands (one owner)._

### Failure classes dismissed
- **Compiled-behavior classes (FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046):** the repair changes no compiled code (text-only proof, 12-cleaner.md); 09's evidence stands byte-identical.
- **FC-001, FC-002, FC-016:** checked against the repaired statement; the qualifier "between … their attribute lists … the phase does not join" fails for `param:`/`typevar:` lists (#3); the member-access join is covered on property and indexer.
- **FC-003:** joined side (`P`, `Q`, indexer, `R`) and kept side (`S`, `T`) are both pinned for declaration-layout targets; the parameter-layout side is #3.
- **FC-017:** new tests use `AssertRuleResult` and `VerifyFormatter` (LF+CRLF, second pass, phase stability).
- **FC-031:** #2 closed; the new test summaries describe what they assert.
- **FC-032:** no compiled change after the roles' runs.
- **FC-033, FC-034:** the tests use the change doc's own example shapes, under LF and CRLF.
- **FC-035:** dismissed under check 10 above.
- **FC-037:** the comment change was proven with `verify-text-only.sh`, not `grep`.

Check 8: no `TODO`, no tracker reference in the added source or tests. Check 9: lane check confirmed; nothing outside the run's scope. Check 11: no production code added.

### Architecture findings
_None new._ #3 repeats #1's class (`Repeats` column).

### Hints
_None._

### Follow-up candidates
See thoenissen/Reihitsu#2059.

### Checks run
- `scripts/format.sh`, two passes, on HEAD and on a temporary 42be213 worktree, over three fixtures (inside-list joins and keeps; `param:`/`typevar:`/`method:` accessor lists on properties, indexers, `init`, with an initializer; one CRLF fixture).
- `scripts/lane-check.sh behavior-change`: confirmed.
- No `build.sh` or `test.sh`. Worktree and fixtures deleted.
