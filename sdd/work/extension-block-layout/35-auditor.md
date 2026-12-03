Role: auditor
Commit: 9ad64c9beb5e107d3978c2b457825f506a0eb294
Verdict: #1785: pass; #1636: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It passed on lead decision 22 only as the round's subject. I audited the round against the specs, the code, and the handovers.

## Scope

- Head `9ad64c9` is checked out on `claude/sharp-ptolemy-emr8ah` with a clean tree. `origin/main` is `2cd52bd` (`git fetch` now). It is the claim commit's parent and an ancestor of the head, so it is merged.
- This is the delta of the architecture round for finding 6, against `d176143` (the commit of `32-auditor.md`). The delta matches `33-spec-author.md` and `34-spec-checker.md`:
  - `sdd/specs/analyzer/RH5110.md`: RH5110-006 has a restated fix paragraph, a reworded reported-side bullet, and a restated *Why*. RH3202-002 and RH5417-003 are added to `Uses`.
  - `sdd/changes/2026-12/extension-block-layout.md`: one *Decisions* paragraph is restated, and one sentence explains why the spec cites the rule.
  - Handovers and `00-lead.md`.
- The scope did not grow: no code, no test, no rule page, no other spec. `scripts/verify-text-only.sh --base d176143 --head HEAD`: `TEXT-ONLY PROOF: PASS` (5 files, all non-compiled). `scripts/lane-check.sh behavior-change`: confirmed.
- My fixtures are in `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/au35/`.

## thoenissen/Reihitsu#1785

Nothing in this round reaches #1785. Verdict: pass, unchanged since `28-auditor.md`.

## thoenissen/Reihitsu#1636

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Closed in `19-auditor.md`. No code changed since. |
| 2 | closed | Closed in `28-auditor.md`. No code changed since. |
| 3 | closed | Closed in `28-auditor.md`. |
| 4 | closed | Closed in `32-auditor.md`. The new text claims the split by the helper's own condition, so every #4 member still agrees with it. |
| 5 | closed | Closed in `32-auditor.md`. No code changed since. |
| 6 | closed | No token list remains on either side of the split: not in the fix paragraph, not in the *Why*, and not in the change doc's sentence on the fix's result. The paragraph now states the helper's condition: the declaration is a member, it shares its line with another member of its list, and that line begins with a member as RH3202-002 and RH5417-003 define it. It also says that a top-level statement is a member of the file's list.<br>Each #6 member holds against that text, and the code is unchanged since `32` (text-only proof):<br>• Cells (a) to (c), a type or delegate behind one or two top-level statements: split, as the text says.<br>• A namespace's, property's, or enum's `}`: split, as the text says.<br>• A top-level local function: in place, because it is not a member.<br>• A line that begins with a comment and then a member: split.<br>• A line that begins with a comment tail: in place, because that line does not begin with a member.<br>`33-spec-author.md` re-ran all of these (`sa33`, 28 `fixed (1 iteration)`). I reuse that evidence because the code is byte-identical.<br>My own extra cells agree:<br>• `a4_after`: a member on both sides with whitespace gaps. Both are split.<br>• `a3_using`: behind a using directive. In place, because the line begins with no member. |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | None | – |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| When the RH5110 fix gives the declaration a line of its own (RH5110-006 fix paragraph; the round changes no guard in code) | `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`: (1) `lineBeginsWithMember`, which is `StartsLineBehindComments` on the line's first token, and that token is the first token of a member with `Parent == member.Parent`; (2) `SharesLineWithSiblingMember` on the gap in front of and behind the member, which requires a sibling with the same parent and a whitespace-only gap. The RH5110 provider routes only a `MemberDeclarationSyntax` there | RH5110-006: "a member that shares its line with another member of the same member list" + "the line … begins with a member of that list, as [RH3202-002, RH5417-003] define it" + "also a namespace's or a file's [list], and a top-level statement is a member of the file's list" | **In front:** they agree. On RH5110's reported side the gap in front is always whitespace only, because comment text there is refused by RH5110-006 (a).<br>**Line definition:** it agrees, including the multi-line-literal and comment-tail cases.<br>**Parent equality:** this is any list, so the namespace, file, and global-statement cases agree.<br>**Behind:** with a whitespace gap they agree (`a4_after`). Across a comment gap they disagree, but that is the cited rule's own pre-existing mismatch, not RH5110-006's. See *Follow-up candidates* | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Shared-line split of a fix (SHARED-FIX-007, *Shared line*; "line begins with a member") | **Code:** one owner, `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`. Its callers are RH5110, RH5404, RH5417, RH3202, RH3203, RH5401, RH5408, RH5419, RH5111, RH5113, RH2001, and the get-only, target-attribute, and empty-type bases (`rg -n FormatMemberOnLinesOfItsOwnAsync src`).<br>**Spec:** `rg -l "begins with a member" sdd/specs documentation` finds RH3202-002 and RH5417-003, which state the rule, and SHARED-GETONLY and RH5110-006, which now cite them. RH5110-006 holds no restatement or token list. The `Uses` row names both requirements | One code owner. The spec statement is cited, not restated, so the architecture finding behind #6 is resolved |

### Assertion adequacy

_N/A — the round adds and changes no test. It adds no example, so no test is required._

### Visible output (check 10)

No test expectation and no rule page changed. The paragraph states the fix's existing result, and decision 19 covers it. No `undecided output`.

### Scope, comments, cost (checks 7 to 9, 11)

- No edit outside the run.
- No source comment changed. The changed spec and change-doc text names no tracker number. Its "two audits found" is not a tracker reference.
- No production code, so check 11 has nothing to weigh.

## Failure classes dismissed

- FC-001 to FC-027, FC-029 to FC-044: the round changes no compiled code, as the text-only proof shows. No guard, rewrite, trivia handling, formatter phase, fix, or test can be reached. The FC matrices do not apply for the same reason.
- FC-028 (spec statement of a fix's result against the code): checked above. It holds for RH5110-006. The cited rule's pre-existing mismatch is recorded under *Follow-up candidates*.

## Architecture findings

_None._ The architecture finding behind #6 is resolved. RH5110-006 had restated the shared-line split as token lists. It now cites the one spec statement (RH3202-002 / RH5417-003 under SHARED-FIX-007), as SHARED-GETONLY does. A citation cannot drift from its owner.

## Hints

- The change doc's *Decisions* paragraph restated this round (line 336) still has a reported-side sentence that the round left unchanged: "A declaration directly behind another token on its line keeps the report: the end of another member or statement, an opening brace, or a `case` label …". The general claim ("directly behind another token") is right. The list after the colon can be read as exhaustive, but it omits shapes RH5110-006's bullet names or implies with "such as": a using directive, a file-scoped namespace header, and an assembly attribute list. For example, `using System; internal class C<T> where T : class { … }` is reported and fixed (`au35/fx/a3_using`). Line 309 has the same list. This describes what is reported, not the split. A "such as" would remove the ambiguity. It is not a finding, because the general statement is correct.

## Follow-up candidates

- **The shared-line helper leaves a sibling member behind a comment on the changed member's last line.** This goes against SHARED-FIX-007 (*Shared line*) and against RH3202-002 / RH5417-003 as written. It is pre-existing on `main`: neither the helper nor the RH3202 or RH5110 provider changed in this run.
  - RH5110, `private int _a; internal class C<T> where T : class { private int _x; } /* c */ private int _b;` in a class body, ends with `    } /* c */ private int _b;` (`au35/fx/a1_aftercomment`, LF and CRLF, `fixed (1 iteration)`).
  - The declaration starting its own line behaves the same (`a2_startaftercomment`).
  - RH3202, `private int _a; internal int M() => 1; /* c */ private int _b;`, ends with `    } /* c */ private int _b;` (`au35/rh3202/b1`).
  - Each result converges, and each input is rare.
  - Structural cause: the decision "shares its line with another member" has more than one owner, and the spec states neither of the gap conditions the owners use:
    - `SharesLineWithSiblingMember` splits only across a whitespace-only gap.
    - The comment-gap case is decided separately: `SharesLineWithSiblingMemberAcrossComment` withholds the get-only fixes (SHARED-GETONLY-008), and RH7101-004 states its own handling ("a comment between them stays behind the code in front of it", and the member starts the next line).
  - Either SHARED-FIX-007 / RH3202-002 / RH5417-003 state the comment gap as an exception, or the helper splits behind the comment as RH7101 does.

## Commands run

- `scripts/apply-fix.sh RH5110` on `au35/fx` (4 fixtures × LF/CRLF, 8 `fixed (1 iteration)`).
- `scripts/apply-fix.sh RH3202` on `au35/rh3202` (2 `fixed (1 iteration)`).
- `scripts/verify-text-only.sh --base d176143 --head HEAD`: PASS.
- `scripts/lane-check.sh behavior-change`: confirmed.
- I re-ran no test. The round changes no test and no compiled code. `34-spec-checker.md` ran the architecture project (282 passed).
