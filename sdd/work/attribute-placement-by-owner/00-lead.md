Role: lead
Commit: 62a95635
Verdict: repair round 3 (self-hosting compile error in a test file)

# Run

- Issue: thoenissen/Reihitsu#1445 (`agent-filed`, no comments). thoenissen/Reihitsu#1033 (`agent-filed`) left the run by answer 1A; nothing is written for it.
- Slug: `attribute-placement-by-owner`; branch `claude/hopeful-meitner-wgobf9`; pull request thoenissen/Reihitsu#2479 (draft).
- Lane: behavior change. #1445 asks for changed diagnostics; #1033 asks for a wider code fix. Both change the shared attribute-placement components. Roles: all of the lane; none skipped.

## Intake check

- **#1445 — holds in part.** Run on `main` with `scripts/apply-fix.sh`, LF and CRLF:
  - Already holds: RH5523 and RH5524 do not report a `param:` list on a setter or method, RH5529 no `typevar:` list on a method, and the formatter puts such lists on their own line (SHARED-ATTR-028, change doc `2026-12/param-typevar-lists-on-declarations.md`). RH5528 no longer splits a list on an inline auto-property (SHARED-ATTR-014).
  - Does not hold: `[typevar: A] void N<T>() { }` and `[param: A] set;` are reported by no rule; `int Q { [A] get => 1; }` is not reported by RH5530 while RH5527 reports the `[return: A]` variant; for `[A] [B] get => 1;` RH5531 asks for a merge while the formatter splits; `[return: A] [return: B] get;` and `[param: A] [param: B] set;` on an inline auto-property are reported by no rule while the formatter merges them.
- **#1033 — already holds and is pinned.** `HasUnusableEnclosingScope` counts only braces that enclose the list. Pinned by `FixIsOfferedWhenThe<Kind>OwningTheListIsMissingIts…Brace` in the test classes of RH5505 (class closing and opening, record), RH5507 (struct), RH5509 (enum closing and opening), and RH5521 (interface); all pass on `main`. `scripts/apply-fix.sh` does not run it (parse error).

## Maintainer answers

All four answered as recommended (2026-12-24). The inputs and outputs shown to the maintainer are summarized here completely.

1. **1A — close #1033.** It leaves the run; its behavior and tests already exist. The run covers #1445 alone.
2. **2A — RH5530 and RH5531 on a one-line property, indexer, or event whose accessor has a body or expression body: the same verdict as `[return: ...]` gets there.** For `int Q { [A] get => 1; }`, `int R { [A, B] get => 1; }`, `int S { [A] [B] get => 1; }`: RH5530 reports every list of `Q`, `R`, and `S`, and its fix gives the layout RH5527's fix gives today (the token behind the list on a new line, one level in, the rest unchanged). RH5531 reports `[A, B]` on `R` without offering a fix, and no longer reports `S`. A one-line event (`event Action E { [A] add { } remove { } }`) follows the same answer. `int P { [A] get; set; }` stays unreported. Reason: the same layout gets the same verdict, and RH5531 no longer asks for a merge the formatter splits again.
3. **3A — RH5531 reports the second and further lists of one target on an accessor of a one-line auto-property, whatever the target.** `int T { [return: A] [return: B] get; set; }` reports `[return: B]`, `int U { get; [param: A] [param: B] set; }` reports `[param: B]`; the fix merges to `[return: A, B]` and `[param: A, B]`. Lists of different targets (`[A] [return: B] get;`) stay unreported. Reason: the target no longer decides whether the layout is reported.
4. **4A — a `param:` or `typevar:` list on a declaration or a multi-line accessor is checked by the declaration's own rules.** `[typevar: A] void N<T>() { }` is reported by RH5513, `[param: A, B]` above a method by RH5514, `[param: AllowNull] set => ...` in a multi-line property by RH5530; the fixes place and split as those rules do for any list. The same holds for class, struct, enum, interface, delegate, constructor, property, field, and event; the maintainer was told that this list is complete. Unchanged: lists on parameters, type parameters, and lambdas; `int P { get; [param: A] set; }` on one line; `return:`, `field:`, and other named targets, which keep their own rules. Reason: the issue asks for it, and on a declaration the target does not matter for the layout. The new warnings on existing code are accepted.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Ask the shape questions the intake check already shows before the spec author runs? | Yes, together with escalation 4 | One stop instead of two; every shown output was run or is that of the sibling rule | Asks, decides nothing | – |
| 2 | Spec author | `int U { [A] get; /* c */ set; }`: a comment in a one-line accessor list | RH5530 reports `[A]`; RH5531 reports `[A, B]` there and no longer `[A] [B]` | Answered pattern of 2A: the `[return: ...]` variant is reported there today (SHARED-ATTR-006) | Covered by answer 2A | 3725b49 |
| 3 | Spec author | `int T { get => 1; [param: A] set { } }`: a `param:` list on a one-line property whose accessor has a body | RH5530 reports it; `int P { get; [param: A] set; }` stays unreported | Answered pattern of 2A and 4A | Covered by answers 2A and 4A | 3725b49 |
| 4 | Spec author | SHARED-ATTR-028 changed in place or retired; where the examples stand; which rule pages change | Changed in place; examples once in the shared spec; only the RH5530 and RH5531 pages | Recommended; the other pages stay true in the normal case | Spec structure only | 3725b49 |
| 5 | Skeptic | One Fix All leaves an interleaved second merge group unmerged (SHARED-FIX-002): repair RH5531 alone or the shared shape base? | The shared base, so RH5524 and RH5529 converge too | Same component, unchanged requirement SHARED-FIX-002 | Brings the fix back to an unchanged requirement | – |
| 6 | Skeptic | SHARED-ATTR-006 omits the one-line event without accessor bodies, which code, tests, and formatter exempt | Write "property, indexer, or event" | Answer 2A; today's output stays | No output changes | – |
| 7 | Skeptic | SHARED-ATTR-014, RH5530-001, and the `Why:` of RH5531-001 repeat the boundary of SHARED-ATTR-006 as a list | State the cause: SHARED-ATTR-006 does not exempt the list | One statement of the rule | Spec wording | – |
| 8 | Skeptic | Stale `Why:` of FMT-BREAK-027 ("while its property stands on one line") | Corrected to the inline auto-property | True statement | Spec wording | – |
| 9 | Skeptic | Architecture finding: the scope check and the mode resolution stand in the analyzer bases, both code-fix bases, and RH5530/RH5531 on both sides | Change the structure in this run: each decision gets one shared owner that analyzer and code fix both call; the deferred entry `attribute-list-in-scope-check-three-copies.md` is deleted | The run alters every copy anyway, and a missed copy is a diagnostic without a fix. Report back before building when it needs a new type or more than about 100 production lines (escalation 9) | Internal structure | – |
| 10 | Skeptic | Issue goals that already hold on `main` (RH5523 join, RH5524/RH5529 merge on declarations, RH5528/RH5518 split) and the issue's list of requirements to change | Dropped; the spec author's list replaces it | `agent-filed`; proven by the intake check and the skeptic | They already hold | – |
| 11 | Implementer | The shared owner of decision 9 holds about 165 added production lines and was built without reporting back; is it escalation 9? | Accepted, not escalated | Escalation 9 limits growth: the run's production code shrinks by 263 lines (302 added, 565 removed) and gains no type; the added lines replace the copies. The PR names the size | Internal structure | f47a271 |
| 12 | Implementer | Decision 5 by a dedicated one-pass Fix All in the shape base instead of `DocumentOrderFixAllProvider` | Accepted | Same text as the single fixes in order on six fixtures; the swap cost 68.9 s against 0.6 s for 2,000 splits. The two-list merge is about 30 % slower at 2,000 diagnostics, accepted | Brings the fix back to SHARED-FIX-002 | f47a271 |
| 13 | Implementer | Delete the two deferred entries whose behavior this run changes? | Not deleted: the register lets only the maintainer drop an entry. Their `Output today` and `Sightings` are corrected with the run's note, and the maintainer is asked in the final message | `squad/deferred/README.md`, *Rules* | Register only | – |
| 14 | Spec checker | Repair round 1: one wrong sentence of the change doc (RH5524 and RH5529 Fix All results change too) | Routed to the spec author; the cleaner is skipped (no C# file changes), and the repeated spec check runs next to the auditor | One Markdown sentence | SHARED-FIX-002, unchanged, demands the Fix All result | – |
| 15 | Spec author | Is the changed Fix All result of RH5524 and RH5529 (change doc, section 6) an output question? | No; the PR names it | SHARED-FIX-002 is unchanged and gives exactly this output | Resolved by an unchanged requirement | 41faa80 |
| 16 | Auditor (59d5656c) | Repair round 2, worklist: finding 1 (split fix without effect on a statement's list), finding 2 (Fix All differs from the single fixes behind an earlier split list), finding 3 (Fix All scopes lost) | All three are repaired: tests by the test implementer, code by the implementer, then cleaner, spec checker, auditor on the repair | PR-introduced or the same requirement | SHARED-FIX-002 and SHARED-FIX-005 are unchanged | – |
| 17 | Auditor | Finding 3: keep or drop the scopes "containing member" and "containing type"? | Keep: the shape rules offer every scope they offer on `main` | No change of the scopes was asked for | Output of `main` stays | – |
| 18 | Implementer (repair round 2) | Finding 2 is repaired by `GetIndentationBehindSplits`, a recursive helper of about 30 lines for a shape people seldom write (a list that starts on a line beginning inside an earlier list with several attributes, `[A,⏎     B] [C, D] get => _v;`). Keep it, or refuse the class? | Refuse the class: the split fix is withheld for such a list by a cheap syntactic check on that cause, and the helper is removed. The diagnostic stays. Once the earlier list is split, the list starts behind a line that no longer begins inside such a list, and its fix is offered. Spec author, test implementer, implementer; uses up no repair round | `sdd/policy.md`, *Special cases do not grow the source*: a rare class never justifies more reasoning in a code fix; the shape already violates the shape rules. SHARED-FIX-002 does not cover a fix a guard withholds on the starting code | Withholding a fix for a rare class; the PR names it | – |
| 19 | Spec author | SHARED-ATTR-030 also withholds the split where it would be safe (the line begins inside the other list's last attribute; the other list belongs to another rule; its own fix is withheld). Narrow it? | No: the check on the cause stays as written | Every member is as rare as the class; narrowing needs further conditions for a rare class | Withholding a fix for a rare class; the PR names it | af00635 |
| 20 | Merge | Run the cleaner again after the conflict in one test helper file? | No | The test implementer ran the formatter on the file (no change) and the Release build (0 warnings) on the merged tree | Process only | 4eac5bc |
| 21 | Spec checker (18), auditor (19, pass) | The reason given for SHARED-ATTR-030 in the 14 split-rule requirements, the change doc, and one code summary is untrue for some withheld lines | Text repair after a passing audit: spec author for the Markdown, cleaner for the code comment; proven with `scripts/verify-text-only.sh --base 320dc340`, no second audit | `lead.md`, section 7 | Text only | – |
| 22 | Validator | `roles/validator.md` says never to split the default run | Split by project into two streams on one build: `analyzer` in one, every other project of the default set in the other | The session's instruction to run slow suites in parallel parts wins; each project runs whole and with the same filter, two streams on four cores | Process only | – |
| 23 | Validator | Repair round 3: the line-count rows RH2008 and RH2111 fail, because the self-hosting compilation reports CS8795 in `tests/Reihitsu.Analyzer.Test/Formatting/ParamAndTypevarAttributeListSources.cs:305` | Routed to the test implementer, the owner of the file; then the auditor on the repair and the validator | PR-introduced | Test code only | – |

## Follow-up candidates

None. (The one-line event candidate is resolved by decision 6.)

## Notes for the run

- Deferred entries about these shapes: `accessor-attribute-on-one-line-owner-with-accessor-body.md`, `param-typevar-list-sharing-a-declaration-line-unreported.md`.
- Slow commands: split independent ones and run them at the same time; never skip a check (maintainer's session instruction).

## Next step

Audited and passed: 320dc340; text-only since at 1371c8b. Repair round 3: test implementer (24), auditor on it (25), validator (26). Then publish (section 8). With the note: update the deferred entries of decision 13.
