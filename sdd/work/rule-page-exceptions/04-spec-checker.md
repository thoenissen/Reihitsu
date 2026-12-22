Role: spec checker
Commit: 95b04ead4d7251b848184598c39bc66f2d6d47a7
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 | `documentation/rules/RH5030.md:12` (answered text) | "A `break` directly under its `case` or `default` label needs none." The exempt `break` is any one the section owns directly (SHARED-BLANK-004, RH5030-001), and in this rule it always follows a closing brace, so it never stands textually directly under the label. `case 1: if (x > 0) { x++; } break;` written over several lines is not reported (run: no-diagnostic, LF and CRLF), while the page reads as if it needs a blank line. The removed text also said "A `break` written inside a nested block still needs the blank line", which gave "directly under the label" its meaning. Text that fits: "The `break` that ends a `case` or `default` section needs none, unless it stands inside a block." | spec author (answered text: lead decides) |
| 2 | 5 | `documentation/rules/RH5020.md:12` (answered text) | "a comment directly below another comment need none." RH5020-003: a trailing comment does not exempt the comment below it. `var x = 1; // trailing` followed by `// below a comment` is reported on the second comment (run: 1 diagnostic, LF and CRLF). Text that fits: "... and a comment directly below another comment line need none." | spec author (answered text: lead decides) |
| 3 | 5 | `documentation/rules/RH8201.md:19` (unchanged page) | "A member of a base class is not reported just because a derived type lists an interface that the member happens to satisfy." A rule-specific corner case of what is reported (stated by RH8201-002). It has no row in the inventory of `01-spec-author.md`, so no answer keeps it; under the answered rule for question 5 (a rare case goes) it would be removed. The sentence before it, "only counts as an implementation when its own type implements the interface", is its lead-in. | spec author |
| 4 | 5 | `documentation/rules/general-notes.md` (answered text), minor | "rules about blank lines, tabs, and spaces do not report anything in it" has two exceptions outside `RH8###`: RH5601 reports a tab in a `//` comment on a directive line (RH5601-002; run: `#endif //<tab>DEBUG` reported), and RH5202 reports a tab in front of a raw string's closing quotes (RH5202-009; named in `03-spec-author.md`, edge 1; not run). Both are corner cases; keeping the sentence is defensible, the lead decides. | spec author (answered text: lead decides) |

Not findings:
- `RH1002.md`: "checked only as LINQ methods on in-memory collections" is a necessary condition and holds (RH1002-001, RH1002-003).
- `RH5038.md`: a comment in an argument list nested inside the lambda's block is still reported, which the page's first sentence says.

## Checked
1. ok: no requirement added, changed, or retired; no change doc needed.
2. ok: no spec in the diff. The requirements behind the removed passages were read in `sdd/specs/analyzer/` and `sdd/specs/shared/`; each removed statement is stated by one. The two gaps of `01-spec-author.md` concern text that stays on RH5530 and RH5531.
3. ok: no ID touched.
4. ok: no spec header touched.
5. findings 1 to 4. No example of a remaining `### Correction` changed; `RuleDocumentation` tests: Passed, 5 of 5. No page keeps an *Exceptions*, *Exclusions*, or *Exemptions* heading; the removed lines of the diff match the answers, and no kept sentence was lost.
6. ok: output questions 1 to 10 and the wording question are answered; follow-ups are listed in `00-lead.md`.
7. ok: `sdd/specs/` not touched. `scripts/lane-check.sh docs`: `LANE CHECK: confirmed — claimed docs, diff needs docs`.
8. ok: no test in the diff.
9. ok: only `sdd/work/rule-page-exceptions/`.
