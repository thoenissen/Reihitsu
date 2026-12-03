Role: auditor
Commit: dae4061f42f409635bb7b74d9adee2ec9ed0bb8d
Verdict: #1785: pass; #1636: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I audited the round against the specs, the code, and the handovers. I read `00-lead.md` decisions 17, 19, 20, and 21 as the lead's record, not as the expected result.

## Scope

- Head `dae4061` (checked out, clean tree) on `claude/sharp-ptolemy-emr8ah`. `origin/main` is `2cd52bd` (`git fetch` now). It is the claim commit's parent and an ancestor of the head, so it is merged.
- This is the repair delta of round 3 against `0589720`, the commit of `28-auditor.md`. The delta matches the handovers:
  - `sdd/specs/analyzer/RH5110.md`: RH5110-006 has a restated reported-side bullet, a new paragraph on the fix's result, and a restated *Why* (`29-spec-author.md`).
  - `sdd/changes/2026-12/extension-block-layout.md`: one *Decisions* paragraph is restated (`29`).
  - `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.TryGetCommentDecision`: the summary only changed (`30-cleaner.md`).
  - Handovers and `00-lead.md`.
- The scope did not grow. No test, no rule page, and no compiled code changed. `scripts/verify-text-only.sh --base 0589720 --head HEAD`: `TEXT-ONLY PROOF: PASS` (7 files, 6 non-compiled, 1 C# documentation-only). `scripts/lane-check.sh behavior-change`: confirmed.
- My fixtures are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/au32/`.

## thoenissen/Reihitsu#1785

Nothing in this round reaches #1785. Verdict: pass, unchanged since `28-auditor.md`.

## thoenissen/Reihitsu#1636

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Closed in `19-auditor.md`. No code changed since. |
| 2 | closed | Closed in `28-auditor.md`. No code changed since. |
| 3 | closed | Closed in `28-auditor.md`. |
| 4 | closed | The bullet no longer claims SHARED-FIX-007 for every token in front. The new paragraph states the in-place result for every member #4 listed as failing: a statement in front of a local function (`a3_stmt`), a using directive, a file-scoped namespace header, a type's, block's, or lambda's `{`, and `case`/`default`. It claims the split for every member #4 listed as holding. The code of `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` agrees with each of them. A member #4 did not name now fails. That is #6. |
| 5 | closed | The summary now names the exclusion and matches the `IsCommentTrivia(trivia) && EndsLine(trivia) == false` condition. The text-only proof passes. |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 6 | medium | `sdd/specs/analyzer/RH5110.md`, RH5110-006, the new paragraph: the in-place sentence "That holds behind the end of a statement, …" and the split condition's list "— a field's or a delegate's `;`, or the `}` of a method, a constructor, a type, or an extension block —". Also the same claim in the *Why* ("a declaration on one line with a statement, …") and in the change doc's restated *Decisions* paragraph ("behind every other token, the fix keeps the declaration on its line", after naming "the end of another member or statement"). Counterpart: `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` (`lineBeginsWithMember`, `SharesLineWithSiblingMember`, `IsGapToSiblingMember`), which the RH5110 fix calls for every `MemberDeclarationSyntax` | FC-028 (the spec's statement of the fix's result against the code) | #4 | PR-introduced (the paragraph is this round's) | The paragraph says that behind the end of a statement the fix keeps the declaration on its line. The code splits the line whenever the token in front and the line's first token belong to `MemberDeclarationSyntax` siblings of the declaration. A top-level statement is a `GlobalStatementSyntax`, which is such a sibling of a type or delegate declaration in the compilation unit. **Failing members** (`au32/fx`, `apply-fix.sh RH5110`, LF and CRLF, `fixed (1 iteration)`): (a) a class behind a top-level statement, `var x = 1; internal class C<T> where T : class { }`, becomes `var x = 1;` ⏎ `internal class C<T>` ⏎ `    where T : class;` (`t1_topclass`). (b) A delegate behind a top-level statement becomes `var x = 1;` ⏎ `internal delegate void D<T>()` ⏎ `    where T : class;` (`t2_topdelegate`). (c) A class behind two top-level statements is split behind the second one (`t9_toptwo`). The same holds for every type kind RH5110 names at the top level, by the same code path. **Members that contradict the dash list, if it is read as exhaustive** (all split, as the code's condition demands): a namespace's `}` (`t4_nsclose`), a property's `}` (`t5_propclose`), and an enum's `}` (`t6_enumclose`, also `29-spec-author.md`'s `sa29/enum`). **Members that hold**: a top-level statement in front of a local function is kept in place (`t3_toplocal`). A line that begins with a same-line comment and then a member splits (`t7_commentline`). A line that begins with the tail of a multi-line comment keeps the declaration in place (`t8_mltail`). These match the paragraph's line definition. So do every cell of #4 and `sa29`. No loop occurs: after `format.sh`, the split results of (a) and (b) give `no-diagnostic` (`au32/res`). The behavior predates the run. Only the spec's statement of it is wrong, and all members are rare inputs | The paragraph enumerates the cells of the helper's condition, and the next unlisted cell contradicts it (see *Architecture findings*). State the split by the condition the helper checks, citing the existing statement of the line rule: RH3202-002 and RH5417-003 define it, and SHARED-GETONLY already cites them. Say explicitly that a top-level statement counts as a member of the compilation unit's list. Mark the token lists as examples ("such as"), or drop them. Make "behind the end of a statement" read "behind the end of a statement inside a body, or of a top-level statement in front of a local function", and the same in the *Why* and the change doc. Text only, no code |

`Repeats` for #6: #4 and #6 are the same decision failing between the same components. Both concern which token in front makes the RH5110 fix give the declaration its own line, and both fail between the statement of that decision in RH5110-006 and `FormatMemberOnLinesOfItsOwnAsync`. #4's enumeration did not name the top-level statement in front of a type or delegate, and `29-spec-author.md` probed it only in front of a local function. Under `findings.md`, *A repeated class is an architecture signal*, the lead handles #6 as an architecture finding, not as another repair round.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The round adds and changes no guard in code. The one decision the round restates is the RH5110-006 paragraph: when the fix splits the line in front of the declaration | Code: the declaration is a `MemberDeclarationSyntax`. The previous token's `FirstAncestorOrSelf<MemberDeclarationSyntax>` with the same parent is a different member. The gap between the two tokens is whitespace only. The line's first token (`GetLineStartToken`) starts the line behind whitespace and same-line comments (`StartsLineBehindComments`) and is the first token of a member with the same parent | RH5110-006's paragraph: "is a member", "the last token of another member of the same member list", "the line … begins with a member of that list", and the in-place list | The line definition and the member condition agree with the code, including the gap. On the reported side the gap is whitespace only, because a comment in the gap would be directly in front and is refused (RH5110-006 (a)). The in-place list's "end of a statement" disagrees for top-level statements, and the dash list disagrees if read as exhaustive | #6 |
| `TryGetCommentDecision` (summary only) | Unchanged | Unchanged | Summary now matches the code | holds (#5 closed) |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a fix splits a shared line in front of a member (SHARED-FIX-007, *Shared line*, "line begins with a member") | Code: one owner, `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`, called by RH5110, RH5404, RH3202 (through `ExpressionBodyToBlockCodeFixProviderBase`), get-only, target-attribute, and empty-type fixes (`rg -n FormatMemberOnLinesOfItsOwnAsync src`). Spec: RH3202-002 and RH5417-003 state the line rule in full, SHARED-GETONLY cites them (`rg -n "begins with a member" sdd/specs`), and RH5110-006 now restates it a further time, inline and shorter | One code owner. The spec statement is a new restatement that this round adds, and its drift from the code is #6 (see *Architecture findings*) |

### Assertion adequacy

_N/A — the round adds and changes no test. Decision 21 records that no example was added, so no test is required._

### Visible output (check 10)

No test expectation and no rule page changed. The new paragraph describes the fix's existing results. Decision 19 covers it as a decision of existing behavior on a rare input. No `undecided output`.

### Scope, comments, cost (checks 7 to 9, 11)

- No edit outside the run.
- The one changed comment names no tracker number and no `TODO`.
- No production code was added, so check 11 has nothing to weigh.

### Failure classes dismissed

- FC-001 to FC-027, FC-029, FC-030, FC-032 to FC-044: the round changes no compiled code. The text-only proof covers the one changed C# file, so no guard, rewrite, trivia, formatter phase, fix, or test can be reached. The FC matrices do not apply for the same reason.
- FC-028: this is #6, the spec's claim about the fix's result against the code.
- FC-031: the one changed summary (`TryGetCommentDecision`) describes its code. #5 is closed.

### Architecture findings

Components: the RH5110-006 paragraph and `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`, the code owner of the shared-line split. RH3202-002 and RH5417-003 are its existing full spec statements.

Shared decision: which token in front of a member, on which line, makes a fix give the member its own line.

How it shows: RH5110-006 states that decision again, by listing token kinds on each side instead of citing the existing statement or the condition the helper checks. #4 found the first drift (the split claimed for every token). #6 finds the next one: a top-level statement, which the helper treats as a member, is listed on the in-place side. The places that state the rule are `sdd/specs/analyzer/RH5110.md` (RH5110-006 paragraph and *Why*), `sdd/specs/analyzer/RH3202.md` (RH3202-002), `sdd/specs/analyzer/RH5417.md` (RH5417-003), and `sdd/specs/shared/get-only-expression-bodies.md`, which cites the other two.

### Hints

- `29-spec-author.md` gave this reason for not citing RH3202-002: "an analyzer requirement ID is not a `Uses` row". `sdd/specs/shared/get-only-expression-bodies.md` does cite RH3202-002 and RH5417-003 for the same definition in running text, so a citation is available.

### Follow-up candidates

_None._ The behavior #6 describes predates the run and converges. Decision 19 drops the class as a follow-up.

## Whole run

### Commands run

- `scripts/apply-fix.sh RH5110`, LF and CRLF: `au32/fx` (9 fixtures, 18 `fixed (1 iteration)`), and `au32/res` (4 `no-diagnostic`, after `format.sh`).
- `scripts/format.sh`: `au32/res`.
- `scripts/verify-text-only.sh --base 0589720 --head HEAD`: PASS.
- `scripts/lane-check.sh behavior-change`: confirmed.
- I re-ran no test. The round changes no test and no compiled code.
