# Lead — type-closing-brace-semicolon

- Issue: thoenissen/Reihitsu#2064, `agent-filed` (its goals are proposals).
- Branch: `claude/issue-2064-type-closing-brace-semicolon`, created from `origin/main` at 92b97ee.
- Intake check: none. The issue asks for a new rule, so no repository script runs its input through the surface it names.
- Lane: behavior-change, because the issue asks for a new rule.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped. Issue manager when there are candidates.
- Maintainer clarifications: none. The one comment on the issue carries the agent footer and only concerns the milestone.
- Started by another session through `/squad`; `@parent` may be the coordinator that assigns rule IDs.

## Maintainer answers

Batch 1 (`01-spec-author.md`, questions 1 to 5): every question answered as recommended.

1. 1A — a new Clarity rule (provisional `RH3108`), warning, on by default, with the proposed title, message, and fix title, for the complete list of declarations in the question. This answers escalation 5.
2. 2A — the semicolon of an empty type is reported beside the RH5412-family diagnostic; the new fix removes only the semicolon.
3. 3A — a semicolon the formatter keeps for another build is not reported.
4. 4A — a comment or directive between brace and semicolon: reported, no code fix offered.
5. 5A — the fix leaves a following declaration on its line; this departs from the issue's goal that the fix equals whole-document formatting.

Batch 2 (`03-skeptic.md`, output question 1): answered as recommended.

6. B — when the semicolon starts its line and something stands behind it on that line, what follows stays on its own line, in the semicolon's column. A semicolon alone on its line goes with its line.

## Numbers

The coordinator assigned `RH3108` to this run. No other open run holds a lower number of the range and there is no merge to wait for. Tell the coordinator if the number is not used.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | F1: another build can read an extension block and its semicolon as the tail of `new extension(C) { };` | Adjacent fix in this run: keep the semicolon of an extension block with a conditional directive in front of its first token, as one cheap condition in the helper that owns FMT-STRUCT-031's boundary, with the requirement and its reason corrected | The new rule refers to that boundary and would otherwise ship a fix that breaks another build | Leaving a construct as written for a rare input class is no output question (`sdd/policy.md`); no corpus file holds it. Declaring it unsupported deletes no special case, so it is no option | 69cb7cf, bf34ef5 |
| 2 | Skeptic | `}; }` with the enclosing brace on the same line | Gives `} }` | Follows answer 5A | Answered pattern: what shared the brace's line stays there; SHARED-FIX-007 agrees | 419a845 |
| 3 | Skeptic | RH3108-002 speaks only of empty declarations | Requirement stays; one added test for `class C { int _x; };`, which RH5404 reports too | RH3108-001 decides it | Same output | df1a7ee |
| 4 | Skeptic | The issue's goal that the fix result equals whole-document formatting | Dropped; the PR says so | Answers 2A, 4A, 5A | Answered by the maintainer | pending |
| 5 | Spec author | Blank lines above a semicolon that starts its line with something behind it | They stay | SHARED-FIX-006, unchanged | An unchanged requirement decides it | 69cb7cf |
| 6 | Spec author | Whitespace behind the removed semicolon; conditional directives in attribute lists of an extension block | As drafted in `04-spec-author.md`, internal choices 2 and 3 | Smallest edit; cheap check | Whitespace behind an untouched brace stays as written; rare input class | 69cb7cf |
| 7 | Spec author | Accept the change doc | Accepted | Every visible change is answered or decided by the rare-class rule | As stated in the rows above | 69cb7cf |
| 8 | Test implementer | RH3108-003's reason says it holds in every build, but class `V` of the third example is reported only in the build without `X` | The normative sentence stays; the spec author corrects the reason | The requirement already decides by the analyzed build's syntax tree, as the formatter does | Answer 3A: reported is exactly what formatting removes in the analyzed build | 5993356 |
| 9 | Test implementer | No test for the cost on deeply nested types | Accepted | The compiler's own analysis is already quadratic there, measured in `05-test-implementer.md` | Cost is no visible output | df1a7ee |
| 10 | Spec author | SHARED-DIAG-008 does not allow a silence whose reason holds in only some builds | It gains the sentence `06-spec-author.md` proposes | The silence protects another build, which the analyzed build cannot rule out | Answer 3A decides the report; no report or output changes | 59a3355 |
| 11 | Spec checker | The change doc misses the changed RH5110 fix result of decision 1 | Listed with the RH5404 one, as blocks; repair round 1, without the cleaner when only Markdown changes | `sdd/README.md`, *Change docs* | Same rare class and refusal as decision 1 | 4fe5d0d |
| 12 | Spec author | No test pins the changed RH5110 result, nor the RH5404 result on a class around the extension block | Both get a test in repair round 1, unless an existing test pins the value | The run changed the clause of RH5110-003; tests are cheap | Same outputs as decision 1 | faf2e0b |
| 13 | Auditor | Findings 1 and 2 and the hint on the reason of FMT-STRUCT-031 | All repaired in repair round 2; no extra test for the U+FEFF input | Same change, a few lines; the shared helper owns the whitespace decision and has its own tests | Finding 1 brings the fix back to RH3108-005; the others are text | 40533e6, e56536e |
| 14 | Publishing | `main` moved to 0b87500 (thoenissen/Reihitsu#2574, SHARED-FIX-021) after the audit and the full test run | Merged without a conflict; the cleaner runs, then CI decides; no second audit and no second full local run | The only file both sides change is the requirement-ID ledger. The RH3108 fix derives from the base class that holds the new check, and its diagnostic is on a token, where the new requirement withholds nothing | No output of this run changes | merge commit |

## Follow-up candidates

None yet.

## Next step

Audited SHA: 56f7b21 (pass). Full local test run passed at 3b9c7c2, before the merge of `main` 0b87500. Cleaner on the merged tree (`21-cleaner.md`), then publishing (`squad/lead.md`, section 8). No follow-up candidates, so no issue manager; no open escalation 10.
