Role: spec checker
Commit: a842020
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `line-breaks-lists-expressions.md`, FMT-BREAK-016 `Why:` | "RH5111 reports an `=` below its target and a value below its `=` for a simple assignment, ..." is not true of a simple assignment that is the whole value of a declarator's initializer (the analyzer returns early when the parent is an `EqualsValueClauseSyntax`). In `var a = b⏎= 5;` and `var c = b =⏎6;` RH5111 reports nothing (LF and CRLF); the formatter writes `var a = b = 5;` and `var c = b = 6;`. The statement `a = b⏎= 7;` in the same file is reported. | spec author |
| 2 | 2 | `line-breaks-attributes-accessors.md`, FMT-BREAK-024 `Why:` | "one with a comment or a directive inside its initializer ...; the formatter puts the accessor list of such a property and of an indexer on one line nonetheless". With a multi-line list and `} = // c⏎1;` or `} =⏎#pragma warning disable⏎1;`, RH5408 is silent, but the formatter refuses the input (comment or directive behind the `=`, FMT-UNSUP-020) and leaves the list on several lines. | spec author |
| 3 | 2 | same `Why:` | "RH5408 reports a property ... whose accessors are all auto accessors without attributes when its declaration spans several lines, so it reports a list written over several lines". For `int P⏎{⏎get; // c⏎set;⏎}` RH5408 reports nothing (RH5408-003: comment inside the accessor list), and the formatter keeps the list on several lines. The exceptions the `Why:` then lists do not include this case. | spec author |
| 4 | 2 | `line-breaks-attributes-accessors.md`, FMT-BREAK-027 `Why:` | "the formatter ... starts a declaration's line behind such a comment" holds for no field or event field: `[A] /* c */ int _x;` is refused and left unchanged (FMT-UNSUP-004). SHARED-ATTR-005's `Why:`, changed by this run, states that exception. | spec author |
| 5 | 2 | same `Why:` | "an accessor's list in a property that the author wrapped in front of its accessor list is reported, although the formatter joins the property and keeps the list on its line" is not true of a wrap the formatter keeps: for `(int X,⏎ int Y) W { [A] get; set; }` RH5530 reports, and the formatter keeps the tuple type wrapped and lays the accessor list out over several lines, with `[A]` on its own line. | spec author |

## Checked
1. Change doc: ok; only `Why:` text and `Uses` rows changed, none required.
2. Specs match the diff: findings 1 to 5.
3. IDs: ok; none added, changed, or removed.
4. Code owners: ok; no owner changed (covered by the architecture run).
5. User documentation: ok; no rule page, resource, or `helpLinkUri` affected.
6. Open questions: ok; the handovers hold no output question. The RH5111-001 candidate of `01` is under `Follow-up candidates` of `00-lead.md`. Finding 1's rule behavior is a separate case, listed below.
7. Coverage and consistency: ok; `scripts/test.sh --project architecture`: "Passed!  - Failed: 0, Passed: 331, Skipped: 0, Total: 331". No new requirement. `scripts/lane-check.sh docs`: confirmed.
8. Test tags: ok; no test in the diff.
9. Left behind: ok; `sdd/work/` holds only this run's folder.

## Statements run and read

Run (`scripts/apply-fix.sh --diagnostics-only` and `scripts/format.sh` on fixtures under `/tmp`, removed afterwards):
- RH5111 on nested simple assignments (finding 1).
- RH5408 on comment or directive behind `=`, comment in front of `;`, comment in the accessor list, an indexer written over several lines; the formatter on the same (findings 2, 3; the indexer's list is joined, as stated).
- The formatter on `[A] /* c */` in front of a field (finding 4) and of an inline accessor (breaks behind the comment, as SHARED-ATTR-005 states).
- RH5530 and the formatter on a tuple-typed property (finding 5).

Read only, against analyzer source and rule specs: FMT-BREAK-009 (RH5113), FMT-BREAK-011 (RH5105, RH5106, RH5107 with `ParameterListParentPolicy`, RH5419), FMT-BREAK-017 (RH5302), FMT-BREAK-023 (RH5110), FMT-BREAK-026 (RH5401, RH5419), FMT-BREAK-069 (SHARED-ATTR-004), FMT-STRUCT-001 (RH5405, RH5406, RH5407). No mismatch found; what the formatter does in these statements was not re-run.

## Follow-up candidates

- RH5111 does not report a simple assignment that is the whole value of a declarator's initializer: input `var a = b⏎= 5;`, no diagnostic; the formatter writes `var a = b = 5;`. RH5111-001 does not name this form (rule's own gap, P11). Nothing is damaged; corpus not searched.
