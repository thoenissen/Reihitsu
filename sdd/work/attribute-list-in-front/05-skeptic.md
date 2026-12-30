Role: skeptic
Commit: 5bb1a9f (production code as on `b670827`)
Verdict: proceed

Second pass: the formatter change behind an empty statement, the rules and fixes that read or write the same layout, and decisions 3 to 5. The parts of 03-skeptic.md are not repeated. I raise no new output question; the one of 04-spec-author.md is sound and still has to be asked. Three wording corrections put nothing visible in question (*Internal choices*).

## Premise

Real, and reached by the CLI and whole-document formatting (`scripts/format.sh`), and by every code fix that formats a node with a `;` inside it. The maintainer decided it (second batch, answers 3 and 4). It is no regression: FMT-BREAK-006 on `main` asks for the old layout.

How the outputs below were made: "today" is `scripts/format.sh` and `scripts/apply-fix.sh` on the branch. "New" is a throwaway clone outside the repository in which the two line-break rewriters no longer skip the element behind an empty statement; nothing of it is committed, and it is no proposal. It is my own, not the spec author's prototype.

- **26 fixtures, about 200 semicolons that stand alone or start a line, formatted twice** (25 with LF, one with CRLF and a tab): the new output is stable for every file. Today two of them need a second run, both for `; { if … }`, one in top-level code and one in a block.
- **124 rules (RH50xx to RH54xx, RH60xx) with `--diagnostics-only` over 24 formatted files:** only RH5104 reports, for the comments I wrote behind code. No layout rule reports the new layout (FC-013 holds).
- **The removed exception of SHARED-DIAG-010 is right.** RH5103 reports nothing in the formatted files. The one place where the formatter still keeps `i--;; i++;` on a line is an interpolation of `$"` before C# 11 (FMT-BREAK-044), and RH5103-006 exempts exactly that.

## Mechanism and candidates

_N/A_ as a bug. The decision has two places in the code: the statement lists (`EnsureStatementsStartOnSeparateLines`, called for `BlockSyntax` and `SwitchSectionSyntax`) and the member list (`EnsureMembersStartOnSeparateLines`, where only a compilation unit can hold an empty `GlobalStatementSyntax`). The candidates are every owner of such a list and every kind of element behind the `;`.

| Behind the `;` | New output |
|---|---|
| expression, `goto`-labeled statement, `unsafe` block, local function with and without a list | own line, no blank line |
| block | own line for every content |
| `if`, `while`, `for`, `foreach`, `using`, `lock`, `checked`, `switch`, `try`, `return`, `goto`, `throw`, local declaration, deconstruction | own line with a blank line, unchanged from today |
| class, record, enum, interface, delegate, namespace, with and without a list | own line with a blank line (FMT-BLANK-021) |
| empty statement | today's line; the open question |

## Breaking inputs

Failure classes that reach the change: FC-004, FC-010, FC-012, FC-013, FC-015, FC-019, FC-021, FC-027, FC-031, FC-032. No cell fails. "None found" means that no test in `tests/Reihitsu.Formatter.Test` or `tests/Reihitsu.Analyzer.Test` holds the input.

| Candidate | New output | Existing test |
|---|---|---|
| `; i++;`, `i++; ; i--;` in a block and in top-level code | split behind the `;` | the tests 04-spec-author.md lists; they assert the old output |
| `; [A] void L()`, `; void L()` | `;`, then the list and the function on their own lines | none found |
| `; { i--; }`, `; { if (…) { … } }`, `; { switch … }` | `{` on its own line, one run | `SwitchSectionBlockBehindCommentTests` pins stability only |
| `case 1: ; break;` in an unbraced switch | `case 1: ;` / `break;`, no braces | `SwitchSectionLineStartTests` (old output) |
| `case 1: ; i++; break;`, `case 1: ; { i++; } break;` | braces as today, each statement on its own line in them | none found |
| `case 1: { i++; } ; break;` | `}`, blank line, `;`, `break;` | none found |
| the owners: accessor, constructor, finalizer, operator, event accessor, lambda and anonymous method, `try`/`catch`/`finally`, `do`, a block in an object, array, or anonymous-object initializer and in a switch arm | split | none found |
| `y: ; ; i++;`, `while (b) ; ; i++;` | `y: ;;` / `i++;` | none found |
| lambda block in `$"{…}"`, C# 10: `{ ; i++; return 1; }` | stays on one line (FMT-BREAK-044) | none found with a `;` |
| the same in `$@"`, `$"""`, and in `$"` from C# 11 | split | none found |
| `; /* c */ i++;`, `; /** d */ void Q()`, `; /* d */ [A] void S()` | the comment stays behind the `;` | none found |
| `; /* c */ class C`, and `; /** <summary>…</summary> */ class C` in top-level code | `/* c */` stays behind the `;`; the documentation comment goes with the type | none found |
| `; // c` above a type or a statement | unchanged | none found |
| a `;` inside a disabled `#if` branch | unchanged | none found |
| `using System; ; class C { … }`, `extern alias X; ; class C { … }` | `using System;;`, blank line, `class C` | none found |
| `[assembly: …] ; class C { … }` | three lines of code, a blank line above the type | none found |
| `; i++;` on a line indented with a tab, CRLF | split, only CRLF | none found |

**Code fixes.** The fixes of 53 rules of RH2001, RH30xx to RH32xx, RH50xx to RH54xx, RH5513, RH6003, RH7101, and RH8303 were run on both versions over 26 fixtures with violations behind a `;`, and 15 of the rules that format code also over one fixture with a `;` inside the formatted node, LF and CRLF. Results differ for RH3202, RH3208, RH5111, RH5207, RH5403, and RH5417, only by the line behind a `;` inside the formatted code. That is what visible output change 10 says. A statement that stands behind a `;` outside the formatted node stays on that line. No run gave `invalid-result` or `no-progress`; the status of every run is the same in both versions, also of the few that reached the iteration cap of 10, which end with a higher cap. Not compared: RH3103, RH3107, RH5003, RH5010 (their runs were cut off), and RH3202 only on the one fixture.

**Decision 5, a later list of a member behind another member** (RH5513, today's output, which has to stay):

| Input | Today |
|---|---|
| `int _a; [return: A] [A] int M() => 0;` | `int _a;` / `[return: A] [A]` / `int M() => 0;` |
| `int _a; [return: A]⏎[A] int M() => 0;` | `int _a;` / `[return: A]` / `[A]` / `int M() => 0;` |
| `int _a; /* c */ [return: A]⏎[A] int M() => 0;` | no fix |
| `int _a; [return: A] // c⏎[A] int M() => 0;` | no fix |
| `int _a; /** c */ [return: A] [A] int M() => 0;` | `/** c */` starts the new line with the first list |

No existing test was found for rows two to four.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `LineBreakBlockRewriter` and `MemberLineStartRewriter` | must change; both XML summaries and the remark in `VisitSwitchSection` about a brace "behind an empty statement" describe the old rule (FC-031) |
| Formatter, other phases | must stay; the switch-brace, blank-line, spacing, and indentation phases read the broken lines like authored ones |
| RH5103, its fix, RH3102, RH6003 | must stay |
| Analyzer and fix of the twelve attribute rules | must change (first pass) |
| Code fixes that format a node | no change of their own; their results change |
| `sdd/formatter-architecture.md` | not involved: it does not mention the empty statement |
| Rule pages, resources, CLI, Playground | not involved |

## Refuse option

Leave the construct as written: no cost, but the maintainer decided against it. The change removes two conditions and adds none, so there is no cheaper option. Declaring a shape unsupported would delete nothing.

## Output questions

_None_ of mine. The question of 04-spec-author.md (an empty statement behind an empty statement) is needed: "everything behind an empty statement" and "an empty statement behind another statement stays" both cover the input, and no example decides it. I ran its input: *Before* is today's output, and *After, A* is the output of my clone. It can be posted as written.

Cases I checked against the recorded answers and do not raise, because they are decided:

- The blank line above a type behind the `;`: the unchanged FMT-BLANK-021 demands it.
- `; /* c */ class C` keeps the comment on the line of the `;`: the unchanged second sentence of FMT-BREAK-007.
- `case 1: ; break;`: answer 4 moves the `break`, and FMT-BREAK-035 keeps the `;`.
- `; M();` stays unreported by RH5103, although the formatter now splits it: the unchanged example of RH5103-001 shows it. By P11 this is a gap inside the rule's own construct, which that requirement keeps on purpose; no follow-up.

## Internal choices

- **FMT-BREAK-006 and FMT-BREAK-007 demand a line the formatter does not write.** For an empty statement that is the first top-level statement, as in `using System; ;`, FMT-BREAK-007 points to FMT-BREAK-006, whose last sentence points back: "the first top-level statement starts its line as every member of the compilation unit does". Read together they ask for `;` on its own line; the formatter writes `using System;;`, today and after the change. 04-spec-author.md calls the case unspecified, but the text decides it, and the wrong way. The loop is older than this run; the amendment rewrote both sentences. Recommended: say "the first top-level statement that is not empty". Alternative: leave it, and an auditor can read the kept output as a defect.
- **SHARED-ATTR-032, comments, for a later list.** The paragraph names the lines on which a comment withholds the fix: that of the reported list's `[`, and that of its `]`. The fix of a later list also breaks the line in front of the member's first list, which can be another line (rows three and four of the table above); that line is missing. SHARED-FIX-017 covers it and the output is today's. Recommended: name the line of the first list's `[` as well, and add row three as an example, because the code gets a new owner for this gap.
- **SHARED-ATTR-032, skipped text, for a later list.** "The gap in front of the list" is the gap in front of the reported list. By reading `BreakGaps`, not by a run: for a later list, the separation in front of the first list keeps the trivia of the gap, so nothing is lost. When one owner takes over both gaps, it must not drop skipped text there. Recommended: withhold for both gaps; the input has a syntax error and is rare. Alternative: keep the text as today.
- **Decision 3 is carried out as decided.** SHARED-ATTR-031 states the cause with two exceptions (another list's `]`, a labeled statement's colon) and the exempted lists; I found no token in front that the text decides differently from the answers. RH5501 and RH5503 stay as the pinned test asserts.
- **Decision 4 is carried out as decided.** SHARED-ATTR-033 refuses by the cause and covers a second list, a second list on its own line, and the `goto` label.
- **Decision 5 is carried out as decided:** SHARED-ATTR-032 owns the gap in front, SHARED-ATTR-026 the one behind, and no other spec still points to SHARED-ATTR-026 for the gap in front.

## Issue goals

Nothing new: the goal "formatter output is not reported by the rules" now holds without an exception for the empty statement.

## Architecture findings

_None._ The empty-statement condition stands in both line-break rewriters, as before; the change makes both shorter, and the spec states the rule once (FMT-BREAK-006), to which FMT-BREAK-007 refers.

## Follow-up candidates

- **RH3102's fix drops the indentation of the statement behind the `;`.** `scripts/apply-fix.sh RH3102` on `        ; i++;` writes `i++;` in the first column; RH3102-003 does not decide it. Only whitespace is lost, so no user code is damaged, and there is no corpus hit: `register`. It becomes rarer with this change, because the formatter no longer leaves the shape.
- The register entries named in 04-spec-author.md: I agree that `block-behind-empty-statement-on-its-line.md` is solved, and that `member-behind-empty-top-level-statement-or-directive.md` keeps only its second input.

## Commands

`scripts/build.sh` ran once, in the clone outside the repository and without the timing-log variables, so `timing.log` holds no entry of this role; `scripts/test.sh` was not run. Fixtures and clone are deleted.
