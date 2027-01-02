Role: spec checker
Commit: 8e09985
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 | `documentation/rules/RH5127.md`, *How to fix it*, last sentence | It is a corner-case note, which a rule page does not carry (`create-rule-doc`), and it is wrong as worded. It says that when the only line breaks inside the arguments are ones that formatting removes, the fix keeps the list on one line. In `[A(int⏎.MaxValue, 1,⏎2)]` that holds, and the fix writes one argument per line (`apply-fix.sh RH5127`, LF and CRLF). The page's own violation, with no line break inside any argument, also meets the wording and gets one argument per line. RH5127-004 decides on the line breaks left between or inside the arguments after the joins | spec author |
| 2 | 2 | `sdd/specs/formatter/line-breaks-lists-expressions.md`, `Why` of FMT-BREAK-061, sentence added by the diff | "RH5127 reports an attribute argument list that only such a line break wraps, and its fix joins it". A list with one argument, `[A(int⏎.MaxValue)]`, is such a list and is not reported (`apply-fix.sh --diagnostics-only RH5127`). RH5127-001 needs two neighbouring arguments that share a line | spec author |
| 3 | 2 | same file, `Why` of FMT-BREAK-012, sentence edited by the diff | "RH5102, RH5109, and RH5127 do not report such a list when its elements all start on one line". `[A( // c⏎1, new[]⏎{⏎2⏎})]` has both elements starting on one line and RH5127 reports it (`apply-fix.sh --diagnostics-only RH5127`), as RH5127-001 and RH5127-002 require. The condition for RH5127 is that the arguments all stand on one line, no line break inside one included. The wording for RH5102 and RH5109 was already on `main` | spec author |

## Checked
1. ok — `sdd/changes/2027-01/attribute-argument-lines.md` is `Accepted`, has `Visible output changes` and no plan. The shape and output answers stand under `Decisions`. The `for` header and tuple layout has no entry of its own; FMT-BREAK-099 and FMT-BREAK-100, unchanged, decide it.
2. Findings 2 and 3. The two new specs match the analyzers, providers, and resources as read; requirement format is followed.
3. ok — RH5126-001 to -006 and RH5127-001 to -006 are new, sorted in the ledger, and no line was removed or moved.
4. ok — code owners exist (architecture run below), and `sdd/specs/README.md` lists both specs with matching owners.
5. Finding 1. The RH5126 page is consistent; both help-link pages exist, the IDs fit Layout, and the package README rows match the titles.
6. ok — every output question is answered or decided by an answer (`00-lead.md`, decision 5), and the open questions outside the issue are under `Follow-up candidates`.
7. ok — `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375, Duration: 1 m 13 s - Reihitsu.ArchitectureTests.dll (net11.0)`. Every new requirement has a tagged test.
8. ok — the `[Requirement]` tags of the added tests equal the `Tests` table of `05-test-implementer.md` (compared by script), and every requirement under `Examples for the tests` is tagged.
9. ok — the only folder under `sdd/work/` is `attribute-argument-lines`.
