Role: auditor
Commit: 679a3b6368ac2e883154389f3dc8846ba68f037f
Verdict: pass

My prompt held only facts: the issue, slug, lane, branch, head, and base; the previous audit; which handovers and decisions make up the change; that handover 35 names one effect to probe; and that the run's three repair rounds are used up. It held no intended fix, no suspected cause, and no hoped-for verdict. It did say that a further member of the class of #1, #6, and #8 is resolved by refusing the class. I did not treat that as a reason to soften anything. Every member I constructed is listed below with its result.

## Scope
- **Head:** 679a3b6368ac2e883154389f3dc8846ba68f037f, the checkout. The working tree is clean.
- **Base:** `origin/main` 179e7fbb35da28aa26518c56419a2a5f668d2c4b. `git ls-remote` gives this SHA, and `git merge-base --is-ancestor` confirms it is merged.
- **Audit kind:** architecture-finding delta against 9a52835f (audit 32). It covers handovers 33–37 and `00-lead.md` decisions 35 and 36.
- **The diff matches the handovers.** `git diff --stat 9a52835f HEAD` shows:
  - production: `KeptParts.cs` (35), plus a one-line doc comment in `KeptPartLayout.cs` (36);
  - spec: `pipeline.md` FMT-PIPE-035 and the change doc (33);
  - tests: `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.cs`, with 5 new tests (34);
  - handovers 32–37 and `00-lead.md`.
- **Scope did not grow.** `scripts/lane-check.sh behavior-change` reports `confirmed`.
- **How I checked:**
  - `scripts/build.sh` on the head: 0 warnings, 0 errors.
  - Fixtures are under `/tmp/au38/<dir>` and ran through `scripts/apply-fix.sh` (RH5403, RH5101).
  - Every arm was fixed in 1 iteration. The LF and CRLF diffs are identical in every run (compared with CR stripped).
  - `scripts/format.sh` over copies gave the formatter's own layout (`/tmp/au38/fmt`, `fmt2`).
  - `--diagnostics-only` over every RH5/RH6 rule-page ID ran on the chain fixtures, to judge rarity (`/tmp/au38/rar.txt`).

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 8 | closed | All four failing members of #8 are now kept as written: the binary operator, the pattern combinator, the leading comma, and the conditional. The four new RH5403 tests pin them, and 34 showed they fail on 9a52835f. The RH5101 conditional member (`/tmp/au38/r5101/a.cs`, from `/tmp/au32/r5101`) is kept and moved by the part's shift (+5): `F(a ?⏎s.Length :⏎c,⏎1+2)`. So is the RH5101 binary member (`r5101/b.cs`). The members #8 listed as holding still hold: the `?.`, `!.`, and `.` tests pass (35: RH5403 98/98). |
| 9 | closed | `PlaceCommentLines` `keepsColumn` now reads "outside every raw string literal of the part". `verify-text-only.sh` passed in 36. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._ The delta changes one outcome. A removed line break with a one-token gain on one side and a gain of two or more tokens on the other side used to be refused (laid out as on `main`). It is now kept as written, apart from the joins (`MarkJoinedGaps`, `previousDistance == 1 || nextDistance == 1` first). I enumerated every way the line-break rewriters can produce that cell. Every member meets FMT-PIPE-035 *Joins inside a part* as it now reads (cases 1–3) and converges:

| Member (what lies two or more tokens away) | Fixture | Result | Verdict |
|---|---|---|---|
| The next line break of the construct, moved across a longer operand (#8's class) | 34's four tests; `r5101/a.cs`, `b.cs` | Kept. In RH5101 the part moves by its shift | holds (case 1) |
| A line break the rule only inserts in front of the next operator of a wrapped construct: `o is int or⏎System.String or long`, `s.Length +⏎s.Length + c`, `a ?⏎s.Length : c`, `F(s.Length⏎, s.Length, c)` | `/tmp/au38/s/c_…`–`f_…` | Kept as written. The inserted line break is not written | holds (case 1, and "a line break the phase would write into a part … is not written") |
| The destination of the removed line break itself, behind a `?.`, `!.`, or `!?.` link. The link's one-token name is directly followed by a link that the chain layout breaks in front of, one token away: `.FirstOrDefault()?.⏎Length.ToString()`, and likewise `!.`, `!?.`, and `!⏎.Length` | `/tmp/au38/w/a,b,c`, `w2/b2`, `r5101/c.cs`, `anc/c3.cs`, `anc2/a2.cs` | Kept as written, with the chain's root join made. Before the delta, these parts were laid out as on `main` | holds (case 1 decides it; see *Visible output is decided* and *Hints*) |
| A `?.`/`!.`/`!?.` link whose name is followed by an attached part (`?.⏎ToString()`, `?.⏎Trim().ToString()`) | the `?.`/`!.`/`!?.` tests; `w/d`, `w/e` | Laid out as on `main` | holds (case 3) |

The kept chain members put each later line where FMT-PIPE-035 puts it, judged by the anchor the indentation phase records:
- In RH5403, `Length` after `?.` continues the member binding that starts on the `.FirstOrDefault()?.` line, so it follows that line (`anc2/a2.cs`: column 21 with `.FirstOrDefault`).
- In RH5403, `Length` after `!.` or `.` continues a member access that starts on the `var` line, so it moves by the part's shift (`w/b`, `anc2/t2.cs`). This matches the pinned trailing-dot test `FixKeepsTheLineBreakBehindTheDotOfAChainLinkInAStatement`.
- In RH5101, `ArgumentAlignmentContributor` takes the line over and anchors it to the argument's first token, so it moves by the part's shift (`anc/c3.cs`). The non-delta trailing-dot case (`anc/t1_dot.cs`) behaves the same.
- A chain-link line inside the argument follows the joined `.Where` (`anc/t2_qdot_attached.cs`: +2).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Move, join, or refuse for a line break removed inside a part (`MarkJoinedGaps`, `GetDistanceToAddedLineBreak`) | **Span:** from the removed gap outward on each side, to the nearest gap of the part that held or holds a line break, before and after one rewriter.<br>**Order:** a gain one token away on either side is a move; otherwise no gain on either side is a join; otherwise the part is refused | **Counterpart:** the rewriters `BinaryOperatorLineBreakRewriter`, `LineBreakListRewriter`, `TernaryLineBreakRewriter`, and `ChainLineBreakRewriter`. Each moves or inserts several line breaks of one construct in a single pass, and the chain rewriter also joins a dot and its name (FMT-BREAK-020) while it inserts line breaks in front of later links.<br>**Spec:** FMT-PIPE-035 cases 1–3 | **Agree with the spec.** The guard still counts a one-token gain on either side as a move, even when the rewriter inserted that line break for another link rather than moving this one there (the chain member in the table above). Case 1's wording ("on either side … whatever the rule writes on the other side") decides exactly that. Round 3 already treated the trailing-dot reading the same way | ok |
| Whether a removed line break counts as joined (`part.Joined`) | Only gaps where both distances are 0 | `CollectRestoredTokens` keeps a joined gap's trivia from the rewriter and restores every other gap, including the one-token-gain gap of a move and any gap two or more tokens away that gained a line break | Agree. A kept move writes back the trivia as written, so no comment or directive can be dropped. The trivia evidence of audit 32 is unchanged | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Move, join, or refuse for a removed line break inside a part | `rg -n "MarkJoinedGaps\|GetDistanceToAddedLineBreak\|MarkFailed" src`: `KeptParts` decides. `KeptPartLayout` calls `MarkFailed` only for *cannot keep its lines* | one owner |
| Column of a later line in a part | `KeptPartLayout` reads `LayoutModel` anchors. Unchanged since audit 32 | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5403 `FixKeepsTheLineBreaksBehindBinaryOperatorsWithAMultiTokenOperandBetweenThemInAStatement`, `…PatternCombinators…`, `…LeadingCommas…`, `…TokensOfAConditional…` | A one-token move on one side decides over a gain of two or more tokens on the other side. The statement stays as written, and no blank line goes in front of `return  r;` | The round-3 fallback: the part laid out as on `main`, plus a blank line. All 8 runs failed on 16aeaeb2 (34) | `VerifyCodeFixWithEndOfLine`: exact text, LF and CRLF, re-analysis | Adequate. They place the multi-token run on the later side (binary, combinator, conditional) and on the earlier side (leading comma), so both sides of the `== 1` check are exercised |
| RH5403 `FixLaysOutAStatementWhoseLineBreakBehindANullForgivingConditionalAccessLinkMovesAsTheFormatterDoes` (`!?.`) | A three-token link move with no one-token gain on either side is refused | The statement kept, or the link collapsed | same | Adequate. The expected value comes from `scripts/format.sh`, not from the fix under test (34) |

## Visible output is decided
- **The four new keep tests.** FMT-PIPE-035 case 1 decides them. That is the kept move of answer 1A, already in the spec since decision 22, with its precedence stated under decision 35. The new FMT-PIPE-035 example is the binary test's input and output.
- **The `!?.` test.** Decisions 31 and 34 decide it: a rare class, laid out as on `main`.
- **The inserted-line-break members.** These are kept as written. FMT-PIPE-035 case 1 decides them, together with "a line break the phase would write into a part … is not written". No test pins them, and they take the same branch as the four keep tests.
- **The `?.`/`!.`/`!?.` link members whose name is directly followed by a link.** These are kept as written. FMT-PIPE-035 case 1 decides them, and the later-line columns follow the pattern of the pinned trailing-dot test. The class is rare by definition: on `a_qdot_prop.cs`, `b_bang_prop.cs`, and `b2_bang_noprop.cs`, RH5201 reports the `?.Length`/`!.Length` link and the following `.ToString`, and RH5112 reports the wrapped root (`/tmp/au38/rar.txt`). Keeping the construct as written is a refusal the policy allows for a rare class. No test pins them.

## Failure classes dismissed
- **FC-004, FC-005, FC-019–FC-021:** the delta changes only which branch a removed gap takes. Kept gaps get their trivia back as written, and joined gaps are unchanged. The precheck refuses trivia inside link operators and between a dot and its name (FMT-UNSUP-015, FMT-UNSUP-016), and between a binary operator and its right operand (FMT-UNSUP-011).
- **FC-006, FC-022:** no literal or token is rewritten. Every fixture compiled (`invalid-result` 0).
- **FC-007, FC-009–FC-011:** every arm was fixed in 1 iteration. `MarkFailed` only adds to a set.
- **FC-008:** no Fix All change. `GetFixAllScenario` is unchanged and passes (35).
- **FC-012:** parts are still put back after each rewriter.
- **FC-013, FC-014:** no rule is changed. The kept chain members are reported by RH5201/RH5112 before and after the fix, as kept parts are by design (SHARED-FIX-013).
- **FC-015:** see *Policy ownership*.
- **FC-016:** the sibling shapes are enumerated under *Findings*.
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-023–FC-027, FC-029, FC-030, FC-036, FC-045:** no rename, identifier, type reading, or fix target is touched.
- **FC-028, FC-041:** the node-level entry points are unchanged.
- **FC-031:** the summaries of `KeepAfterLineBreakRewriter` and `MarkJoinedGaps` state the new order, and #9's comment is fixed. No `TODO`. No tracker number in the added lines (`rg` over the `src` and `tests` diff).
- **FC-032:** every fixture ran on the head build.
- **FC-033–FC-035:** the expected values come from FMT-PIPE-035 and audit 32's measured round-2 output, not from the patched code. LF and CRLF both ran.
- **FC-037:** #9 was proven by `verify-text-only.sh` (36).
- **FC-038–FC-043:** no shape is declared.
- **FC-044:** the guard still reads only the rewriter's before and after line-break state. It models no token kinds.
- **FC-046:** the per-gap scan is unchanged and stays linear (audit 32).

## Architecture findings
_None._ A″ is carried out inside `KeptParts` as decision 35 states. No further member of the class fails.

## Hints
- Decision 35's parenthetical "(still refuses `?.`, `!.`, `!?.`)" is true only when the link's name is followed by an attached part or by nothing. When a one-token name is directly followed by a link that the chain layout breaks in front of, as in `.FirstOrDefault()?.⏎Length.ToString()`, case 1 keeps the part as written (see *Findings*). FMT-PIPE-035 case 3 and the change doc are worded precisely ("across one token on neither side"). Only the decision row and any PR text copied from it overstate the refusal.

## Follow-up candidates
_None._
