Role: spec author
Commit: c843d4d
Verdict: spec written

This round carries out lead decision 22 (`00-lead.md`) on the architecture finding behind auditor finding 6 (`32-auditor.md`). It is text only and is not a repair round. My prompt passed on the lead's decision and nothing else. It carried no suspected cause and no hoped-for verdict to set aside.

## thoenissen/Reihitsu#1785

Nothing to do.

## thoenissen/Reihitsu#1636

### Changed requirements

- RH5110-006 — *A declaration directly behind comment text or its own label on its line is not reported* — clarified (text only; what is reported is unchanged):
  - **Fix paragraph.** It no longer restates the shared-line split rule and lists no token kinds on either side. It states the condition by reference: the fix gives the declaration a line of its own only where the declaration is a member that shares its line with another member of the same member list. Its result is then the one SHARED-FIX-007 (*Shared line*) states, under the line condition RH3202-002 and RH5417-003 set and define. One RH5110-specific sentence applies that rule to the member list that holds the declaration, including a namespace's or a file's, and says that a top-level statement is a member of the file's list. RH3202 and RH5417 fix only type members, so without this sentence the citation would not reach RH5110's top-level declarations (finding 6, cells a to c). "In every other case" covers the in-place result, with a local function as its only example because it is not a member. The convergence decision (decision 19) is kept word for word.
  - **Reported-side bullet.** "the fix's result depends on that token" now reads "the paragraph below the list states whether the fix gives the declaration a line of its own", because the result depends on the line as well as on the token.
  - **Why.** The SHARED-FIX-007 clause now cites RH3202-002 and RH5417-003 and states the same condition. "Behind any other token" now reads "In every other case", and the parenthetical list "a statement, a using directive, a namespace header, an opening brace, or a label" is dropped. That list is where finding 6's "statement" error was.
  - **Uses row.** RH3202-002 and RH5417-003 are added. `SpecStructureTests.UsesListsExactlyTheReferencedRequirements` requires them. This also corrects `29-spec-author.md`, which said an analyzer ID cannot be a `Uses` row; RH5027, RH7004, RH8203, and others list one.
- Change doc `sdd/changes/2026-12/extension-block-layout.md`, *Decisions*, *RH5110 does not report a declaration behind comment text or its label on its line*: the sentence on the fix's result is restated in the same terms as the spec and cites SHARED-FIX-007, RH3202-002, and RH5417-003. A new sentence records why RH5110-006 cites the rule instead of listing tokens. The earlier paragraph ("A comment between the first token and a token that formatting breaks away …") is about what formatting the document does, not about the fix's split, so it is unchanged. The *What* bullet is unchanged.
- The rule page is unchanged, because what is reported did not change.

**References checked against the code.** `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` breaks the gap in front when two things hold:
- `lineBeginsWithMember`: `StartsLineBehindComments` (no earlier token reaches into the line, and only whitespace and comments whose text starts on that line stand in front), and the line's first token is the first token of a member with the same parent.
- `SharesLineWithSiblingMember`: the token in front belongs to another member with the same parent, and the gap is whitespace only.

RH3202-002 and RH5417-003 state exactly the line definition, including the multi-line-literal and comment-tail cases. SHARED-FIX-007 (*Shared line*) states "shares its line with another member", and that includes the split behind the member. On RH5110's reported side the gap is always whitespace only, because a comment there is refused by RH5110-006. The code checks only `Parent` equality, so it works for any member list. A top-level statement is a `GlobalStatementSyntax : MemberDeclarationSyntax`, which the RH5110-specific sentence states.

### Examples for the tests

None new. No example was added or changed.

### Examples checked

I ran `scripts/apply-fix.sh RH5110` on `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/sa33/`. That is the auditor's `au32/fx` (9) plus `sa29` `asm`, `enum`, `hdr`, `nsbrace`, `top`. It reported 28 `fixed (1 iteration)` over LF and CRLF, and each result agrees with the new text:
- **Split (member, sibling on the line, line begins with a member):** `t1_topclass`, `t2_topdelegate`, `t9_toptwo` (top-level statement in the file's list), `t4_nsclose` (namespace in the file's list), `t5_propclose`, `t6_enumclose`, `sa29_enum`, `t7_commentline` (line begins with a same-line comment, then a member).
- **In place:**
  - `t3_toplocal` and `sa29_top`: not a member.
  - `sa29_asm`: an assembly attribute list is not a member.
  - `sa29_nsbrace`: no sibling on the line.
  - `sa29_hdr`: the line begins with the type header.
  - `t8_mltail`: the line begins with a comment tail.

`scripts/test.sh --project architecture`: 282 passed. `scripts/lane-check.sh behavior-change`: confirmed.

### Output questions

_None._ Nothing visible changes.

### Internal choices

- **Top-level sentence.** I kept one RH5110-specific sentence that applies the cited rule to a namespace's or a file's member list and counts a top-level statement as a member. This is not a token list. Without it, citing RH3202-002 and RH5417-003, which are phrased for "that type", would not reach finding 6's cells a to c. The alternative, citing alone, leaves those cells unstated.
- **Placement of RH3202-002 / RH5417-003 in `Uses`.** I put them in sorted order between FMT and SHARED. SHARED-GETONLY appends them at the end instead. Neither placement is enforced.

### Follow-up candidates

_None._
