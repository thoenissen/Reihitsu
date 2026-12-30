# Lead state

- Issue: thoenissen/Reihitsu#2484 (`agent-filed`; its goals are proposals). Both comments on it are agent text.
- Slug: `rh2009-syntax-only`; branch `claude/magical-cannon-vq4ghu`; draft PR thoenissen/Reihitsu#2550; base `b670827`.
- Lane: behavior-change. Reason: the issue asks to change what RH2009 counts, and names two output questions. Runs every role; skips none.
- Predecessor: PR #2481 is merged, so the Playground code the issue names is on `main`.

## Intake check

Run with `scripts/apply-fix.sh --diagnostics-only RH2009`, limit 1; every method nests a `while` in an `if` (3) and holds the case, so 4 means +1.

- The goal does not hold on `main`: the count uses the semantic model. `a & b` on `bool` +1; `(x & y) != 0` on an enum 0; `a && b & c` +2; `a && (b | c) && a` +3.
- Recursion counts today: `M(…)`, `this.M(…)`, `C.M(…)` binding to the member, `Left.M(…)`, `Left?.M(…)`, `M<T>(…)`. It does not: a method of the same name on another type, `base.M(…)`, another overload (same or other number of arguments), a local function or a delegate parameter of the same name, and a call by the simple name in an explicit interface implementation.
- **The goal contradicts an accepted change doc**, `sdd/changes/2026-11/method-complexity-rule.md`, *What scores, and how*: the maintainer decided that `&`, `|`, `^` on `bool` and `bool?` count (superseding an earlier answer that they score nothing), and that a call on any receiver that binds to the member is recursion. That is escalation 4.

## Maintainer answers

The maintainer took the recommended option of all four questions (2026-12-30). They supersede the two decisions of `method-complexity-rule.md` named above.

1. **1A** (escalation 4) — go on: RH2009 counts without type information. The Playground's line about unknown types goes with it; the type download goes too if the `[GeneratedCode]` handling allows it. The maintainer was told they are asked again if removing the download would change what the page shows for `[GeneratedCode]`.
2. **2A** — `&`, `|`, and `^` never count, whatever their operands. Points shown: `a & b` 0; `(x & y) != 0` 0; `a && b & c` +1; `a && (b | c) && a` +1. `&&` and `||` count as before; `&=`, `|=`, `^=` still score nothing. Reason given: flag and mask code is not a decision the reader has to follow.
3. **3A** — recursion is a call by the member's own name with no receiver or with `this.`, whatever the number of arguments; +1 once per member. Shown for `void Save(int n)` of `Node`: `Save(n - 1)`, `this.Save(n - 1)` +1; `Left.Save(…)`, `Left?.Save(…)` on another `Node` 0; `Node.Save(…)` with a static `Save` 0; `_store.Save(n)` on another type 0; `base.Save(n)` 0; `Save("x")` and `Save(n, true)`, other overloads, +1; `Save(n)` where a local function or delegate parameter is also named `Save` +1. Reason given: the simplest rule that rarely charges a wrapper or an override for passing a call on.
4. **4A** — a call by the same name in an explicit interface implementation scores 0, as today. Reason given: it can never be recursion, and the declaration shows that without type information.

5. **5A** — `(this).M(…)`, `this!.M(…)`, `this?.M(…)`, and `(this.M)(…)` keep the recursion point; `((C)this).M(…)` and `(this as C).M(…)` lose it. Reason given: parentheses, `!`, and `?.` do not change what is called, a cast makes a different receiver.
6. **6A** — the Playground drops the type download. The one shape that changes: `[GeneratedCode]` only on the bodiless part of a `partial` member whose parts write a parameter's .NET type differently (method, constructor, expression-bodied indexer) shows the notes of the part with the body. Reason given: only this rare shape changes, while the download costs every visitor.

The maintainer was also told that the accessor defect (decision 5 below) is fixed in this run.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Ask the counting questions together with escalation 4, or after it through the spec author? | Together | The issue names both questions, and the outputs on `main` are known from the intake check, so the maintainer is stopped once | Only the time of asking changes | – |
| 2 | Spec author | `this.Save(n)` in a local function `Save` | Scores 0, as on `main` | Answered pattern: the reason of answer 4 (can never be recursion, the declaration shows it) gives exactly this output. List it in the PR | Covered by answer 4 | 36baaf8 |
| 3 | Spec author | Independence from types as a requirement of its own (RH2009-008) | Yes | It has its own reason and the Playground refers to it | Spec structure | 36baaf8 |
| 4 | Skeptic | `(a && b) & (b && c)`, 6 to 5 in the change doc's table | Two sequences | The unchanged tree rule of RH2009-003: any other expression between two operators starts a new tree | An unchanged requirement gives exactly this output | 36baaf8 |
| 5 | Skeptic, S1 | Playground notes on accessor bodies of a marked property, indexer, or event, a defect on `main` | Adjacent fix in this run, one test per failing row of `02-skeptic.md` | The run edits that counter and requirement; small | PLAY-021 on `main` already demands no notes | – |
| 6 | Skeptic, S2 to S4 | Restate by the causes the skeptic names | Yes; S3 follows the answer to question 5 | Wording by cause, not by list | No output changes | – |
| 7 | Skeptic | Amend the draft before the output questions, or after them in one pass? | After, in one pass with the answers, by a fresh spec author | Neither question depends on the amendment, and S3 depends on an answer | Order of work only | – |
| 8 | Spec author (03) | `partial` indexer with accessor bodies, marked only on the bodiless part, parts write a parameter's .NET type in two ways | Its accessors keep showing notes, as on `main` | Answered pattern: answer 6's reason (a rare shape does not justify the download) gives exactly this output. List it in the PR | Covered by answer 6 | 50b5a6e |
| 9 | Test implementer | Notes of a member whose RH2009 diagnostic the pasted code suppresses | Unchanged: it keeps its notes, pinned by the untagged `SuppressedMemberKeepsItsNotes` | The run does not change it; RH2009 judges a suppressed member, and PLAY-021 puts notes where RH2009 judges | Output stays as on `main` | e5bc80b |
| 10 | Test implementer | No test that the published site no longer holds the types file | Accept; the auditor reads the project file | A build artifact, not testable in the focused suite | Internal | – |
| 11 | Implementer | `FluentChainAnalysisHelper.GetConditionalAccess` made internal and widened to a member binding, a file no handover names | Accept | Reuse instead of a second copy; body unchanged; the 16 rules that use its caller pass | Those rules' outputs are unchanged | 03034b1 |
| 12 | Implementer | With the internal callback constructor, RH2009 reports a diagnostic on every judged member | Accept; the auditor judges the design | The compiler's own filter then says what is generated, as PLAY-021 asks | Only the Playground uses that constructor | 03034b1 |
| 13 | Spec checker | Repair round 1: two spec sentences (07) | Same requirement; both to the spec author. No cleaner run after it when the repair changes Markdown only | Nothing to format or build | Wording only | – |

No output question is open.

## Follow-up candidates

None for the tracker. Cleanup of this run's own commit in section 8: the deferred entries `playground-unknown-name-in-lambda-rejected-as-a-whole.md` and `bool-or-nullable-bool-check-copies.md` lose (part of) their subject; check and delete or amend them once the implementation is done.

## Next step

Audited SHA d0f09f3adb5569022dc404633e8ccbc48296ad73: pass, text cleanup (10; one low finding, two test summaries). Cleaner (11) fixes them; then `scripts/verify-text-only.sh --base d0f09f3 --head worktree`; a pass needs no second audit. Then the validator (12) and section 8. Decision 10 settled: the published page holds no types file.
