Role: lead
Commit: 62a95635
Verdict: waiting for the maintainer (escalation 4 and the first output-question batch)

# Run

- Issues: thoenissen/Reihitsu#1445 (`agent-filed`), thoenissen/Reihitsu#1033 (`agent-filed`). No comments on either.
- Slug: `attribute-placement-by-owner`; branch `claude/hopeful-meitner-wgobf9`; pull request thoenissen/Reihitsu#2479 (draft).
- Lane: behavior change. #1445 asks for changed diagnostics; #1033 asks for a wider code fix. Both change the shared attribute-placement components. Roles: all of the lane; none skipped.

## Intake check

- **#1445 — holds in part.** Run on `main` with `scripts/apply-fix.sh`, LF and CRLF:
  - Already holds: RH5523 and RH5524 do not report a `param:` list on a setter or method, RH5529 no `typevar:` list on a method, and the formatter puts such lists on their own line (SHARED-ATTR-028, change doc `2026-12/param-typevar-lists-on-declarations.md`). RH5528 no longer splits a list on an inline auto-property (SHARED-ATTR-014).
  - Does not hold: `[typevar: A] void N<T>() { }` and `[param: A] set;` are reported by no rule; `int Q { [A] get => 1; }` is not reported by RH5530 while RH5527 reports the `[return: A]` variant; for `[A] [B] get => 1;` RH5531 asks for a merge while the formatter splits; `[return: A] [return: B] get;` and `[param: A] [param: B] set;` on an inline auto-property are reported by no rule while the formatter merges them.
- **#1033 — already holds and is pinned.** `HasUnusableEnclosingScope` counts only braces that enclose the list. Pinned by `FixIsOfferedWhenThe<Kind>OwningTheListIsMissingIts…Brace` in the test classes of RH5505 (class closing and opening, record), RH5507 (struct), RH5509 (enum closing and opening), and RH5521 (interface); all pass on `main`. `scripts/apply-fix.sh` does not run it (parse error).

## Maintainer answers

None yet. Asked: 1 close #1033; 2 RH5530/RH5531 on a one-line accessor list with a body; 3 RH5531 on several lists of a target other than the accessor's own on an inline auto-property; 4 `param:`/`typevar:` lists on a declaration or accessor checked by the owner's rules.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Ask the shape questions the intake check already shows before the spec author runs? | Yes, together with escalation 4 | One stop instead of two; every shown output was run or is that of the sibling rule | Asks, decides nothing | – |

## Follow-up candidates

None.

## Notes for the run

- Deferred entries about these shapes: `accessor-attribute-on-one-line-owner-with-accessor-body.md`, `param-typevar-list-sharing-a-declaration-line-unreported.md`.
- Slow commands: split independent ones and run them at the same time; never skip a check (maintainer's session instruction).

## Next step

Record the answers, then spawn the spec author.
