# Lead — kept-part-leading-comments (post-publish merge)

- Issue: thoenissen/Reihitsu#2181 (agent-filed). PR #2277 (published, CI green on dd0ddcb). Branch `claude/determined-planck-f2dywb`. Lane: behavior-change.
- The run's record is `squad/notes/2026-12-12-kept-part-leading-comments.md`; the accepted change doc is `sdd/changes/2026-12/kept-part-leading-comments.md`.

## Maintainer answers

- Batch 1: 1A (comment lines above a kept part keep text and move with the part; column-0 line stays), 2A (directive lines above a member likewise; `#region` moves, other directives keep column).
- Batch 2: 1A (RH5303/RH5304 lay out lines above an element as before), 2A (a line above a part that would land left of the construct's line is laid out as before; the part keeps its code).
- 2026-12-13: the maintainer asked in the chat to resolve the merge conflicts with `main`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | merge | `origin/main` 94398a0 (#2296 RH5105/RH5106/RH5108 fixes lay out the whole parameter list; #2278 declaration-head comments/directives unsupported) conflicts in `sdd/specs/formatter/indentation.md`, `sdd/specs/shared/code-fixes.md`, RH5107 and RH5109 code-fix providers | Merge (no rebase); owners resolve in sequence: spec author (specs), implementer (src, new callers, tests, commits the merge), cleaner, auditor on the merge only, validator | lead.md sections 6 and 9; the merge changes code this PR changes | merge keeps both sides | — |
| 2 | merge | Spec author named RH5105/RH5106/RH5108 in the accepted change doc as not reaching the case | Accept (record correction of this PR's own change doc) | keeps the doc's rule list complete after #2296 | their fixes are withheld for any trivia in the list | — |
| 3 | merge | FMT-PIPE-037's "no caller … joins a part onto the line in front of it" vs RH5101/RH5107 first part behind `(` | Leave unchanged | only a blank line can stand above that part; the requirement concerns text lines; wording question outside this merge | internal spec wording | — |

## Follow-up candidates

(none)

## State

- Merge committed 37add79 (spec author 01, implementer 02); all projects green Debug; RH5105–RH5109 pass `keepsLinesAboveParts: true` through main's shared `MayLayOutParameterList`/`GetParameterParts`.
- Cleaner 03: clean (82306aa).
- Auditor 04: pass, text cleanup (a3a02202). **Audited SHA: 756deed321abc938afb3e50b3f591b1ce250f98a.** Finding #1 (low, spec text): FMT-PIPE-037 premise sentence; supersedes decision 3 → route to spec author.
- Spec author 05: FMT-PIPE-037 wording repaired (9d7a1bcc); verify-text-only vs 756deed: see run.
- Next: validator (06); delete sdd/work; push without [skip ci].
- Old: auditor on the merge (04), validator (05), delete sdd/work, push without [skip ci].
- Spec author 01: specs resolved, staged.
- Next (was): spec author (01) resolves the two spec files; implementer (02) resolves src, checks every new caller of the kept-parts utilities whose signature this PR changed (`FormatAroundPartsAsync`, `HoldsTabInFrontOfALineOfAPart`) and every interaction with #2296/#2278, builds, tests, commits the merge.
