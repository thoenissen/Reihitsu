Role: spec author
Commit: c3a803f (production code as on `main`)
Verdict: change doc written

Answers 14 to 18 are carried out. `sdd/changes/2026-12/comments-withhold-fixes.md` is `Status: Accepted`; no output question is open. This handover replaces `04-spec-author.md` for later roles.

"Prototype" is a throwaway copy outside the repository that carries the drafted requirements. It is never evidence for what `main` does.

## Changed requirements

Against `main`:

- **SHARED-FIX-017 — A comment that shares a line with code withholds the fixes that change that line** — added; unchanged since `04`.
- **RH5104-010 — The comment goes above the whole code it stands behind** — added. The one statement of the comment's place (8C, 9A, 14A to 17A).
- **RH5104-004** — changed: introduces the *target line*, which RH5104-010 can name.
- **RH5104-005** — wording: "target line".
- **RH5104-006** — changed: judged at the target line, and also withheld directly behind the literal in which the comment's line begins (17A and its boundary).
- **RH5104-007** — changed, new title: also withheld for a comment or directive anywhere between the target line and the comment, and where other code stands in front of the member on the target line (18A).
- **RH5104-008** — changed: judged at the target line, also when the comment starts its own line but not the target line.
- **RH5104-011** — removed from the spec and the ledger. It was new in this branch and never on `main`; RH5104-010 and RH5104-007 state its content.

The change doc has the new entries 14 to 18 and the answers under *Decisions*. The page `RH5104.md` is unchanged: what is reported and how to fix it stay the same.

## Cases that follow an answer

"Above X" names the line the RH5104 fix puts the comment above. "Today" is `main`. "Refused" means `reihitsu-format` then refuses the file.

| Follows | Input | Today | Now |
|---|---|---|---|
| 8C | `using Text =` / `System.String; // alias` | above `System.String;`, refused | above `using Text =` |
| 8C | enum member `A =` / `1, // first` | above `1,`, refused | above `A =` |
| 8C | `int _b =` / `1; /* two */ int _c;` | above `1;`, refused | above `int _b =` |
| 8C | `void M()` / `{ _b = 1; } // c` | above `{` | above `void M()` |
| 8C | `});` or `}; // body` at the end of a statement | above that line | the same |
| 8C, 14A | `[Obsolete(` / `"x")] // c` | above `"x")]` | above `[Obsolete(` |
| 9A | documented enum member `A, // first` | between documentation and `A` | above the documentation |
| 9A | documented type, `class D` / `: B // base` | above `: B`, refused | above the documentation |
| 9A | attributed local function, `void L() { } // l` | between attribute and function | above the attribute |
| 15A | attributed local function, `void L() // header` | between attribute and function | above the attribute |
| 15A | `[Obsolete]` / `/* c */ void M()`, or `public /* c */ void M()` | between attribute and method | above `[Obsolete]` |
| 15A | documentation above `int _s; int _t; // t` | between documentation and `_s` | above the documentation |
| 15A | parameter: `[In]` / `int a // p` on lines of their own | above `int a` | above `[In]` |
| 15A | `[assembly: B] // c` below `[assembly: A]` | above `[assembly: B]` | the same: RH5033 does not report there |
| 16A | `catch { } // c`; `{ a++; } // c` below `finally`, `checked`, or `unsafe` | above the comment's line | the same |
| 17A | list element `"""` … `""", // c` | no fix | above the line on which the element starts |
| 17A | last list element `"""` … `""" /* c */)` | no fix | the same: the comment stands directly behind the string, in front of the last token |
| 18A | `[Obsolete]` / `void M() { } /// tail` | offered, below the attribute | no fix: it would document `M` |
| 18A | `[Obsolete]` / `/** c */ void M()`, or `public /** c */ void M()` | offered, below the attribute | no fix, for the same reason |
| 18A | `int _x = 1,` / `_y = 2; /// declarator` | offered, above `_y` | no fix, for the same reason |
| 18A | `int _a; int _b =` / `1; // c`; `int _c; [Obsolete]` / `int _d; // c` | offered, above the comment's line | no fix: it would stand with `_a` or `_c` |
| 18A | `int _a; /// Number of items.` / `int _b; // items` | between documentation and `_b` | no fix: it would stand with `_a` |
| 18A | `M(a, // first` / `b); // second` | offered for both | `// second` only after `// first` has moved; both then stand above `M` in their order |
| 18A | `M(a,` / `// about b` / `b); // end` | offered | no fix for `// end` |
| 18A | a directive between the target line and the comment | offered | no fix |

The row `catch` and `finally` rests on the reason of 16A, that the comment stays with the branch it was written in. The words of 8C alone would name the line of `try`. The output there is that of `main`, and the formatter accepts it.

## Examples for the tests

- RH5104-004 to RH5104-008, RH5104-010, and SHARED-FIX-017.
- The rows above that no spec example shows.
- RH5604 (10A): a line that ends in `// c` with another line break; `apply-fix.sh` cannot show it. `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests` already pins a case.
- The RH4001 fix for `class Other // note` in `A.cs` is offered (decision 3); it has no requirement text.
- Two existing tests in `RH5104CommentsMustBeOnTheirOwnLineCommentKindTests` pin outputs the answers change: `CommentsAreMovedWhereTheirLineDoesNotStartADeclaration` (`/// behind the attribute list`) and `CommentsOnALaterLineOfADeclarationAreMoved` (`/** modifier */`, `/// declarator`). They fail on the prototype in the modes `Parse` and `Diagnose`; the other RH5104 tests pass.

## Examples checked

- **RH5104, every before/after pair** (`apply-fix.sh RH5104`, prototype, LF and CRLF): the result equals the spec's second block. The two steps of RH5104-007 were run with `--max-iterations 1`. RH5104-001 to RH5104-003 show diagnostics only.
- **RH5104, "no code fix is offered" blocks**: unchanged, `no-fix-offered`.
- **Change doc, entries 10 to 12 and 14 to 17**: *before* equals `main`, *after* equals the prototype.
- **`format.sh` on the results of RH5104-010**: accepted, except `/* one */` in front of the `;`, which 14A leaves as it is today.
- **`compile-fixture.sh`**: every block of `RH5104.md` compiles, except the two with top-level statements in RH5104-008 (CS8805, unchanged by this run). In the change doc, the fragment of entry 3 (CS8805) and the second file of entry 7 (CS0246 for `A`, declared in the first file) are parsed only.
- **`scripts/test.sh --project architecture`**: 367 of 368 pass. `EveryRequirementOfAnEnforcedSpecIsCovered` fails for RH5104-010 and SHARED-FIX-017 until tests cover them.
- **SHARED-FIX-017 and entries 1 to 9 and 13**: unchanged since `04`, not run again.

## Output questions

_None._

## Internal choices

- **One requirement for the place** instead of one per answer: every case has the same reason, the way back to the other fixes. Alternative: RH5104-011 kept for documentation and attributes.
- **The innermost code decides** when several end at the same token, instead of a list of the statements 16A names. The bodies of members, accessors, local functions, and anonymous functions are left out, so a method goes on deciding for its own body.
- **A last list element counts only in front of the list's closing bracket**, so `1 /* one */;` and the last type of a base list keep the outputs 14A and 8C give them.
- **The code behind a multi-line comment** that holds the only line break, `1; /* a` / `b */ M();`, keeps the indentation of the comment's line, as today; no requirement states it.

## Follow-up candidates

_None._
