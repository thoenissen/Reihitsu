Role: auditor
Commit: 6778bf267080599b4c48a0586c07aaa2fab0fefb
Verdict: pass

## Scope
Repair delta against f48a93f99aa1e5b65ed7348fde31ed0cc7406ce7, rounds 1 and 2. Head 6778bf267080599b4c48a0586c07aaa2fab0fefb, base 2ad336e23ba83049e94fafbe83ddb0c38e549046 (`git ls-remote origin refs/heads/main`, merged by f8cd1811). The scope grew since the first audit: RH8203's reading of parts is changed, and RH8203-004 is new. So the production diff, the specs, and the change doc were read in full against the base, not only the delta. The prompt carried no intended fix, suspected cause, or hoped-for verdict. `scripts/lane-check.sh behavior-change`: confirmed.

Method, besides static tracing: a disposable program outside the repository (Roslyn 5.13.0) ran the Release analyzers of this head: RH8017, RH8018, RH8020 to RH8025, RH8028, RH8029, RH8101, RH8105, RH8108, and RH8203. The oracle is the statement of SHARED-DOC-020 and RH8203-004: each part has the same diagnostics, at the same places, as a declaration in one part with the same leading trivia, except the defining part of a constructor, which has none. Varied:

- 4034 comment shapes: 14 elements (complete, `<remarks>`, `<inheritdoc>` with and without `cref`, six `<include>` forms with nested and malformed files among them, an `<include>` inside `<remarks>`, malformed XML, `/** */`, an empty comment), alone, in pairs, and in triples, with 17 separators in front, between, and behind (none, blank line, `//`, `/* */` once and twice, `////`, `#pragma`, `#region`, `#if` with and without disabled text, a disabled documentation comment, `#nullable`, `#warning`, and `#line` in three forms, one of which names a file in another folder that has a different `docs.xml`);
- 5 comments on the other part; either part first in the file; `Parse` with LF and `Diagnose` with CRLF;
- 17 member kinds, in classes, a struct, a record, and an interface. Among them, for the merged thoenissen/Reihitsu#2461: constructors with a matching, an inaccessible, and a `ref`-different base constructor.

Result: 80,680 parts with all shapes on one kind and 274,380 parts with every fifth shape on all 17 kinds; no difference to the oracle and no `AD0001`. The fixture of the override kind had a compile error of its own (no parameterless base constructor), which touches no documentation. Control: the same program on a build of `main` reports 940 of 10,560 parts as different, on both parts for RH8203, so it can fail.

### Findings of 08-auditor.md
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Implementing parts are read from their symbol again; for the defining part, the compiler chooses the comments. Every separator, side, part, and rule that the finding listed holds, and so do the separators above that it did not list. RH8203's outputs are the maintainer's answer of batch 2 |
| 2 | closed | The `<remarks>` now names the defining part without a comment, whose symbol carries the implementing part's documentation |
| 3 | closed | RH8101-001 and RH8108-001 say "both", and the judgment per part is covered as far as SHARED-DOC-020 covers it |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The defining part is expanded on its own (`GetExpandedDocumentation`) | It is the defining part, and both parts have a documentation comment in their leading trivia | The compiler gives a defining part's symbol the implementing part's documentation when that part has a comment | Agrees; where only one part has a comment, the symbol holds the comment of the judged part, because every caller returns early for a part without one | holds |
| What stands in for the trivia between comments (`GetExpandedDocumentationOfDefiningPart`) | Every leading trivia except documentation comments, white space, and line breaks becomes `//` | The compiler passes over white space and line breaks, and stops at everything else | Agrees for every separator run | holds |
| Which `<inheritdoc>` RH8203 judges | The first one in the first comment's syntax, and the first one of the expanded documentation | The same two reads for a declaration in one part; there is no branch for parts any more | Same code | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whose documentation a part is judged by | `XmlDocumentationExpander.GetExpandedDocumentation`; every other hit is a caller. RH8203's own reading is gone | one owner |
| Which comments the compiler attaches | the compiler, for both parts | one owner |
| Whether two nodes are the same declaration | `PartialMemberUtilities.IsSameDeclaration` | one owner |
| A part gets the verdict of a declaration in one part (spec) | SHARED-DOC-020 for rules that miss an element, RH8203-004 for RH8203, whose verdict includes the place and which reports a present element | two statements with disjoint subjects; both held in the same run |

## Assertion adequacy
Every row compares the exact diagnostics and their places under LF and CRLF.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The separator tests of `PartialMemberDocumentationTests` | Only the comments behind the last separator count, on either part | A part that differs from the one-part declaration in the same source | `VerifyRule`, with `docs.xml` where included | adequate; 49 rows failed before the repair |
| `PartialMemberInheritdocTests` | RH8203 on a part equals one part: separators, several `<inheritdoc>`, malformed XML, constructors, other tag forms | A missing or extra mark on a part, or a mark on the name instead of the element | `VerifyRule` | adequate; both sides of each condition are present |
| `PartialMemberOpenDocumentationTests` | The same for malformed XML, other forms of names and tags, and a malformed included file | A verdict that follows the partner, which always has the opposite one | `VerifyRule` | adequate; expected values come from declarations in one part on `main`, not from the head (FC-035) |
| The split into three classes and a base | No test lost | Different test lists before and after | list comparison in `17-test-implementer.md` | adequate |

## Failure classes dismissed
- FC-001, FC-002, FC-003 — traced in the guard table; both sides of each condition are tested and run.
- FC-004 to FC-014, FC-018, FC-019, FC-021 to FC-023, FC-025 to FC-030, FC-036, FC-038 to FC-043, FC-045 — the run rewrites nothing and changes no code fix, formatter code, unsupported shape, or expression type; the formatter and code-fix changes since the last audit are `main`'s.
- FC-015, FC-044 — the private reading in RH8203 is deleted, and the compiler computes the result for both parts.
- FC-016 — every rule that calls the owner was run, except RH8032 and RH8033, whose extension declarations have no `partial` modifier.
- FC-017, FC-033 to FC-035 — see the assertion table.
- FC-020 — directives and disabled text were run as separators in front, between, and behind.
- FC-024 — partial types keep the joined documentation; partial members are the subject.
- FC-031 — the changed summaries and remarks describe the new code; no reference to the deleted methods is left. No `TODO`, commented-out code, or tracker number in the diff.
- FC-032, FC-037 — the cleaner built after the last compiled change; no text-only claim is made.
- FC-046 — linear. A class with 200, 1000, and 4000 partial methods, both parts commented: RH8203 takes 192, 302, and 975 ms on the head and 162, 215, and 617 ms on `main`; RH8101 113, 331, and 889 ms against 90, 277, and 798 ms.
- Class matrices — none applies: no token is removed, no node type is newly handled, and which `<inheritdoc>` is picked (one, two, three; the same one twice) is the unchanged one-part code, run and tested on both parts.

Merge (checks 5 and 9): f8cd1811 resolves one shared file, `sdd/specs/shared/diagnostics.md`, and keeps both sides. RH8306's reports per part follow the same principle. RH8203-003 decides what a constructor inherits, by the symbol; that is independent of which comment counts, and both were run together. The run changes no file outside its scope.

Visible output (check 10): the new expected values follow answers 1A and 2A, the batch 2 answer, or the recorded decisions 11, 16, 18, and 19, and the change doc shows each class as Before and After. No existing test and no rule page changed.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None._ The two candidates in `00-lead.md` stay as they are.
