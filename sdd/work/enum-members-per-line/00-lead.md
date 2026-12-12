# Lead — enum-members-per-line

- Issue: thoenissen/Reihitsu#2178 — formatter: enum members one per line. Label `agent-filed` (goals are proposals). Milestone 1.9.0.
- Slug: `enum-members-per-line`
- Branch: `claude/exciting-noether-l12eth` (session-designated). Draft PR: #2281.
- Lane: **behavior change** — requested changed formatter output; `sdd/specs/formatter/line-breaks.md` (now split into a core spec and area specs) names the enum member list as a non-goal, so a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist.

## Intake check

`scripts/format.sh` on `enum E{A,B,C}` (fixture in /tmp) on `main` gives:

```csharp
enum E
{
    A, B, C
}
```

The goal (every member on its own line) does not hold yet; the run goes on.

## Clarifications

- The issue offers three options (A: every member on its own line always; B: one per line only past the line-length limit; C: as today).
- An issue comment under the maintainer's account records "1.9.0 question round, question 5, answer A": every enum member on its own line, always, whatever the line length; no blank line inserted between enum members. The comment carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text — a proposal, not a confirmed maintainer clarification. The layout is still confirmed with the maintainer in the output-question batch before the test implementer.

## Maintainer answers

Batch 1 (before the test implementer), answered 1A, 2A, 3A, 4A, 5A, 6A:
1. Every enum member on its own line, always, no blank line added (option A of the issue) — confirmed.
2. Values, attribute lists, comments: comma and trailing comment stay at the end of the member's line; attribute list on its own line — as recommended.
3. Comma-first: comma moves behind the member before it — as recommended.
4. Member behind a multi-line comment gets its own line; a member behind a comment that starts its line keeps it — as recommended.
5. RH5404 and RH5110 fixes put each enum member on its own line; RH5404 keeps an attribute list on its member's line — as recommended.
6. RH5404 rule page sentence replaced as proposed — as recommended.
The maintainer added that no further questions should be needed; cases an answer's reason covers are decided as answered patterns.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Take the skeptic's two boundary cases into the change doc | Yes, fresh spec-author agent for the amendment | Unchanged requirements decide them; recording them keeps the doc's claims exact | Outputs follow from unchanged requirements (RH5404-003, documentation/blank-line phases) | `50f68d5` |
| 2 | Implementer | Disputed CRLF row of `VerifyFixPutsEachEnumMemberOnItsOwnLineAndKeepsTheCommentBehindTheComma` (input without any line break) | Test is wrong; route to a fresh test implementer to give the input a line break as the other RH5404 tests do | FMT-PIPE-007 falls back to `Environment.NewLine` for input without a line break, so LF and CRLF rows cannot both pass | The asserted line ending follows from the unchanged FMT-PIPE-007; the layout asserted is unchanged | `10da333` |
| 3 | Spec checker | Finding 1: RH5404 page's corner-case sentence "Enum members that share a line ... are not reported by this rule." | Keep it | The maintainer approved this exact sentence in answer 6A; removing it would overrule an answer on a rule page | Kept exactly as the maintainer answered | `6a2a653` |
| 4 | Auditor (round 1) | Finding #1: FMT-BREAK-065 sentence and change-doc bullet read as breaking `A,⏎/* x⏎y */ B` behind `*/`; the code keeps `y */ B` | Answered pattern of answer 4: the comment starts its line, so `B` keeps that line (same as `main`). Repair round 1: spec author narrows the sentence and the change-doc bullet to a comment that starts on the comma's line; test implementer pins the keep side | Answer 4's reason gives exactly one output | Covered by answer 4 as a pattern; output equals `main`; listed in the PR | `1542189`, `7829a1a` |
| 5 | Auditor (round 1) | Hints: `StartLineOfToken` name; duplicate end-of-line field in `MemberLineStartRewriter` | Not taken | Non-blocking naming/style hints; no defect | Internal | – |
| 6 | Auditor (round 1) | Hint: `E, /* x⏎y */ /* u⏎v */ F` (comment starting on the last line of an earlier multi-line comment) pinned only by the normative sentence | No new test | Non-blocking; output agrees with the spec; rare shape | Output follows the unchanged normative sentence | – |

## Follow-up candidates

1. Type members behind a multi-line comment stay on the comment's line on `main` (`int _a; /* x⏎y */ int _b;`), unlike switch arms and now enum members; carries an output question (01-spec-author.md).
2. New-rule candidate (P11): no analyzer reports enum members sharing a line (01-spec-author.md; skeptic agrees).
   - Item 1 also names the structural cause the skeptic found: two line-start helpers in the line-break phase count a line break inside a comment differently (02-skeptic.md).
3. RH5517 fix on `A, [X] B, C` leaves `B, C` together (SHARED-FIX-007: the enum comma belongs to no member); carries an output question, skeptic recommends keeping the output (02-skeptic.md).
5. `LineBreakInitializerRewriter.VisitSwitchExpression` calls `EnsureTokenStartsLine` (a `ReplaceToken`) once per arm; cost likely quadratic in the arm count, unmeasured; could reuse `StartLineOfToken` in one walk (06-implementer.md).
4. RH5404 fix treats a delimited doc comment behind a member differently by member kind (enum: blank line; class: none), contradicting RH5404-003's "no blank line" sentence; exists on `main`; carries an output question (03-spec-author.md).

## Worklist / next step

- Done: spec author (01, `1d05a2d`): change doc `sdd/changes/2026-12/enum-members-per-line.md` (Draft), FMT-BREAK-065 added, FMT-BREAK-038 and RH5404-003 changed, RH5404 rule page edited. Lane check confirmed.
- Done: skeptic (02, `3028485`): proceed; no shape question, no architecture finding for the run. Recommends two boundary cases for the change doc (RH5404 with an attribute list behind a comma; `/** d */` member in Parse mode keeps the blank line, so narrow "No blank line is inserted").
- Done: spec author amendment (03, `50f68d5`): two boundary cases added; doc stays Draft.
- Done: output-question batch 1 answered (all A).
- Done: spec author (04, `9c41d9d`): answers recorded, change doc Accepted.
- Done: test implementer (05, `9700b87`): 23 formatter test methods in EnumMemberLineStartTests plus cost, RH5404, RH5110 tests; existing enum tests rewritten; new-output tests fail on unchanged code only on enum member line starts.
- Done: implementer (06, `a626b43`): FMT-BREAK-065 in `MemberLineStartRewriter`, `TokenGapNormalizer.StartLineOfToken` extracted; all tests pass except one disputed CRLF row.
- Done: test implementer (07, `10da333`): disputed row fixed, RH5404 tests 198/198.
- Done: cleaner (08, `b88295f`): clean, Release build 0 warnings.
- Done: spec checker (09, `6a2a653`): one finding, decided (decision 3); no repair.
- Done: main not behind; build green; auditor (10, `27d41bf`) on base `dc12bb47`: one medium finding (decision 4).
- Done: spec author (11, `1542189`): FMT-BREAK-065 and change doc narrowed; example gains member D.
- Done: test implementer (12, `7829a1a`): keep side pinned in the FMT-BREAK-065 example test.
- Done: cleaner (13, `6fd5ca6`): clean.
- Done: spec checker (14, `748112c`): consistent.
- Done: auditor (15, `a67f8a9`): pass. **Audited SHA: `f9da316`** (base `dc12bb47`).
- Done: validator (16, `8158111`): pass (full default set, line-count rows).
- Next: publish (lane check, issue manager with follow-ups 1–5, note, delete sdd/work, trigger commit, PR body, ready).
