Role: auditor
Commit: 1026652aec801839e710f2a651fb9edfda2eeb1e
Verdict: pass, text cleanup

## Scope
Head `1026652aec801839e710f2a651fb9edfda2eeb1e`, base `3073d7483c247b3fdc46809c88408133c2da2836` (`origin/main` and `git ls-remote` agree; it is the merge base). Full audit. Changed paths: `.claude/commands/create-rule-doc.md` (one line added) and this run's `sdd/work/` files, as the handovers describe. `scripts/lane-check.sh tooling`: confirmed.

Requirement (thoenissen/Reihitsu#2430, "Done when"): met. The list in *Rule page vs. general notes* names the text of strings and comments, with the same rule groups (blank lines, tabs, spaces) and the same `RH8###` exclusion as `documentation/rules/general-notes.md`, and in the position the statement has there.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `.claude/commands/create-rule-doc.md`, *Repository-specific guidance*, second bullet (line 117) | FC-015, FC-016 | – | PR-introduced | The bullet lists the same shared behaviors in parentheses: "comments and preprocessor directives blocking a report or a fix, inactive `#if` code, generated code, diagnostics without a fix, suppression". On `main` these five matched the five bullets of *Rule page vs. general notes* one to one. The list now has six, so the file states the set twice with different contents, and the second statement omits the behavior the issue is about. | Drop the parenthetical and point to *Rule page vs. general notes*, or add the text of strings and comments to it. |

Text cleanup: finding 1 is confined to a Markdown instruction file. No build, test, analyzer, or rule metadata reads it (`rg "create-rule-doc" tests src` has no hit that reads the file).

Class of finding 1, every place that enumerates the shared behaviors (`rg -i "general-notes|general notes"`):

- `create-rule-doc.md` line 117: fails.
- `create-rule-doc.md` lines 35, 105, 127: hold; they point to the general notes or the list without enumerating.
- The rule-page footer (`create-rule-doc.md`, `RuleDocumentationConventionTests`) and `src/Reihitsu.Analyzer.Package/README.MD`: hold; they name three topics for a reader and never listed all behaviors (inactive `#if` code and diagnostics without a fix are absent on `main` too).
- `sdd/policy.md`, `squad/roles/spec-author.md`, `squad/roles/spec-checker.md`: hold; no enumeration.

## Guard scope
_N/A — the diff changes no predicate, guard, or exemption._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Rules on blank lines, tabs, and spaces report nothing in the text of a string or comment, `RH8###` excepted | `documentation/rules/general-notes.md`, *Comments, preprocessor directives, and excluded code* | one owner; the new bullet names it as the owner, like its neighbours |
| Which behaviors the general notes own | `create-rule-doc.md`, *Rule page vs. general notes*, and the parenthetical at line 117 | two statements that now differ: finding 1 |

## Assertion adequacy
_N/A — the diff adds or changes no test, and no test covers the content of the command file._

## Failure classes dismissed
- FC-001 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046, and every class matrix: they live in compiled behavior; the diff changes no file under `src/` or `tests/` and no build file.
- FC-017, FC-033, FC-034, FC-035: no test or reproduction in the diff.
- FC-031: no code comment changed.
- FC-032: no compiled change after the recorded results.
- FC-037: no comment-only claim is made for a C# file.

## Architecture findings
_None._ Finding 1 is a second statement of one list inside one file; the suggested pointer removes it.

## Hints
_None._

## Follow-up candidates
_None._
