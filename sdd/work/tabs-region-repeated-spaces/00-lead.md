# Lead — tabs-region-repeated-spaces

- Issues: thoenissen/Reihitsu#1444 (`agent-filed`: its goals are proposals)
- Branch: `claude/magical-ramanujan-hfb4q7` · Draft PR: thoenissen/Reihitsu#2508
- Lane: behavior-change — requested new behavior of five analyzer rules (RH5601, RH6004, RH6005, RH6021, RH7302), each excluded or left open by its spec today.
- Roles: all of the lane; none skipped. Issue manager when there are candidates.

## Intake check (`main` 09564af0, `scripts/apply-fix.sh`)

No goal holds yet:

- RH5601: tabs in front of a second and later `///` line — no diagnostic.
- RH6004: `    # region spaced` and `    # endregion` — reported and moved to column 0.
- RH6005: `operator  -(S a)` — no diagnostic.
- RH6021: `class E  :  B` and `class F→ : B` — no diagnostic.
- RH7302: `# region spaced` — reported and capitalized, but the result `# region Spaced` is reported again without a fix.

## Maintainer's earlier decisions

The closed issues #1038 (Q3), #1043 (Q1), #1044 (Q1), and #1174 (Q1) record, in comments with the agent footer, that the maintainer decided each case as #1444 proposes. Such a comment is a proposal, not a clarification (`sdd/policy.md`, *Issue intake*). The RH6021 case (#987) is only described by an agent as the same shape as RH6005; no decision is recorded there.

## Maintainer answers

First batch (2026-12-27), answered "as recommended", so option A for every question:

1. RH5601, a tab in front of a later line of a `///` comment — **1A**: the tab is reported and its fix writes four spaces; as with every reported tab, no other fix is offered in the file until it is replaced, also where RH5601 is turned off. This replaces the December 2026 answers in `sdd/changes/2026-12/tabs-withhold-fixes.md`, sections 6 (for `///` lines) and 8 (RH8304, RH8305, RH8307 copy the tab). Tabs in a comment's text, and at the start of a later line of a `/* */` or `/** */` comment, stay unreported and withhold nothing.
2. RH6005 — **2A**: more than one space and a tab behind `operator` are both reported; the fix leaves exactly one space, for the tab once the RH5601 fix has replaced it. One space, a line break, and a comment behind the keyword (`operator  /* c */ -`) stay unreported.
3. RH6021 — **3A**: more than one space, or a tab anywhere in the gap, is reported on each side; the fix leaves one space on each wrong side, where a tab is involved once the RH5601 fix has replaced it. A side with a line break or with a comment next to the colon is neither reported nor changed.
4. RH6004 — **4A**: `# region` and `# endregion` are not reported, like `#region` and `#endregion`; every other directive with a gap (`# pragma`) still is.
5. RH7302 — **5A**: the description is read after the keyword; `# region members` is reported and its fix keeps the gap after `#` (`# region Members`, `# endregion // Members`), whose result is not reported; `# region Fields` is not reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Audited SHA: —
- Last step: spec author returned `shape question` (01-spec-author.md). First batch asked: 1 RH5601, 2 RH6005, 3 RH6021 as in the handover (2 gained option C, unchanged from today, and covers two spaces too); 4 RH6004 and 5 RH7302 `# region` (A as the issue proposes, B unchanged), asked now to save a stop. Answered: all A. Next: the spec author for the full draft, then the skeptic.
