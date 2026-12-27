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

Second batch (2026-12-27), answered "as recommended", so option A for every question:

6. RH5601 and the formatter, a tab in front of a later line of a `///` comment that starts behind code and documents nothing — **A**: RH5601 always reports the tab, whatever the project's documentation mode, so it also withholds the other fixes; its fix and the formatter both write four spaces.
7. RH6005 rule page, *How to fix it* — **A**: "Leave exactly one space between the `operator` keyword and the operator symbol. The code fix applies this change automatically."
8. RH6005 title and message — **A**: `Operator keyword must be followed by exactly one space`, for every report, with the rule-page heading and the package README row. RH6021's text stays.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | RH8304 writes one space instead of a copied tab for a new `///` line below a line such as `→*/ /// …` | Take it | The unchanged main sentence of SHARED-FIX-016 and the recorded answer "A fix writes a copied tab as one space" give exactly this output | Decided by a recorded maintainer answer; listed in the PR | 69d065f |
| 2 | spec | Does "exactly one space" of RH6005 cover other whitespace, such as a no-break space? | Yes | Answer 2A leaves only exactly one space, a line break, or a comment unreported; RH6021 judges it the same way | Follows answer 2A; listed in the PR | 69d065f |
| 3 | spec | Continue or respawn the spec author for the full draft | Fresh | Its context had grown by 163k tokens | Internal | — |
| 4 | skeptic | Architecture finding: RH7302's analyzer cuts the region description at a fixed offset while its fix and the other region rules read `RegionDirectiveUtilities.GetRegionDescription` | Change the structure in this run: the analyzer reads the shared helper | It is the cause of the issue's RH7302 part, removes a copy, and is smaller than repairing the offset | The output is answer 5A | — |
| 5 | skeptic | RH6004: identify a region directive by its kind or by its text | By its kind | They differ only for text that does not compile | Internal | — |
| 6 | skeptic | Ask the second batch before the skeptic's spec amendment is written | Yes; one spec author carries out the amendment and the answers together | Saves a spawn; the findings are wording of decided outputs | Internal | — |
| 7 | implementer | Scope: four new public members in `Reihitsu.Core` | Accept | Analyzer, code fix, and formatter share the decisions; a private copy per consumer would drift | Internal | 907d38b |
| 8 | implementer | Adjacent fix: a later `///` line keeps a wrong column when an attribute value breaks across lines at its first space | Not in this run; register | A different component (`GetContinuationExteriorMarkers`), a rare shape, no user code damaged | The run does not change this output | — |
| 9 | publish | `main` moved by #2512 and #2513 after the audit; both touch files this PR changes, and two spec files conflict | Merge; the spec author resolves the conflicts keeping both sides, the cleaner builds and runs focused tests, CI runs the full set; no second audit | In `DocumentationCommentUtilities.cs`, the code fix spec, and the two test classes both sides add separate parts; the changes decide different things (names and namespaces of elements; tabs in front of `///`) | Both sides' outputs are decided and pinned by tests | merge commit |

## Follow-up candidates

- 02-spec-author.md: the formatter reports `startIndex cannot be larger than length of string` for a two-line `///` comment behind code in a raw-string hole; file unchanged, no corpus hit — `register` (sighting of `doc-comment-in-lambda-in-nested-interpolation-hole.md`).
- 06-implementer.md: the formatter leaves a later `///` line in its wrong column when an attribute value breaks across lines at its first space (FMT-INDENT-008); damages no user code, no hit in `src/`, Scruffy not searched — `register`.
- 08-spec-checker.md: RH8305-005 and RH8307-005 say the fix is withheld when the first `///` follows a token; both fixes also withhold it behind `*/`. Predates the run, no output wrong for a user, no corpus hit named — `register`.

## State

- Audited SHA: 0ead4c4ad3b4a3481fa81f6ca69ae056e2439d0a (full audit, pass)
- Last step: validator (10-validator.md, pass on 7fa4fba); register inputs run (RH8305, RH8307 no-fix-offered behind `*/`; `/// B"` stays in column 2). Next: merge of origin/main by the spec author (11), cleaner (12), then publish.
