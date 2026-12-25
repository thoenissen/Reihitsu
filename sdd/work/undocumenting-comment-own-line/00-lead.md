# Lead — thoenissen/Reihitsu#1077

- Slug: `undocumenting-comment-own-line`
- Branch: `claude/magical-lovelace-5ww026`; pull request thoenissen/Reihitsu#2486 (draft)
- Issue: thoenissen/Reihitsu#1077, `agent-filed`; its goals are proposals. Every comment on it carries the agent footer, so none is a maintainer clarification by itself.
- Lane: behavior-change. Reason: the open part changes formatter output and diagnostics that specs state today (for example FMT-BLANK-018, FMT-DOC-004), which puts visible outputs in question.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator, issue manager when there are candidates. None skipped.

## Intake check

Each input was run on `main` (c0c1e29) next to its twin written with `/* */` or `//`, through `scripts/format.sh` and `scripts/apply-fix.sh` (diagnostics, and fixes for RH6023, RH6024, RH5114).

Already holds — same result as the twin:

- RH6001, RH6005, RH6009, RH6011: neither twin is reported (`if/** c */ (`, `operator/** c */ -(`, `new int[]/** y */{ 1 }`, `List /** c */ <int> a`). RH6023 and RH6024: same report, same fix.
- RH5104 `void N() { } /** tail */`, RH5033 behind an attribute list, RH8204, RH3201: same as the twin (RH8204 reports neither).
- Formatter: `new int[]/** y */{ 1 }`, `case/** d */"x":`, `class C:/** x */B`, `1 /** w */+ 2`, `var x = 1; ///stray`: same layout as the twin.
- Formatter: `List /** c */ <int> a`, `operator/** c */ -(`, `int _d  /** v */;`: both twins are refused as unsupported syntax.

Does not hold:

1. RH5114: `using System; /** first */ using System.Linq;` is reported and gets no fix; the `/* first */` twin is split onto two lines. The test `FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective` pins the missing fix. RH5114-003 names no exception. thoenissen/Reihitsu#1122 (closed) records it as decided by principle P6.
2. A `/** */` or `///` comment that documents nothing and starts its own line, such as in front of a statement in a method body or behind an attribute list, is not treated like its twin:
   - `a++;⏎/** x */ a--;`: the formatter inserts a blank line above; the twin `/* x */ a--;` gets none (FMT-BLANK-018 states this).
   - `/** y */⏎⏎a--;`: the formatter removes the blank line and RH8302 reports it; the twin keeps it and is not reported.
   - `///<summary>Local.</summary>` in front of a statement: expanded to three lines, and RH8305 reports it; the twin keeps its text. The same behind an attribute list. `///w` becomes `/// w`.
   - `///w⏎⏎a--;`: the blank line is removed; the `//` twin keeps it.

## Principle the issue rests on

P6 (comment on thoenissen/Reihitsu#912): a `/** */` comment that does not precede a documentable declaration is an ordinary block comment, for analyzer and formatter alike. It names `/** */` only. The change doc `sdd/changes/2026-12/documentation-comments-behind-code.md` decided comments written behind code; it did not ask about comments that start their own line.

## Maintainer answers

Batch 1 (questions 1 to 5 of `01-spec-author.md`), answered "as recommended":

1. 1A: the blank line below a comment that documents nothing stays, for `///` and `/** */` alike, collapsed to one; RH8302 does not report it. Directly in front of a closing brace it goes, as below a `//` comment.
2. 2A: the blank line above a `/** */` that documents nothing and shares its line with the code behind it is decided as for `/* */`.
3. 3A: the text of a `///` on its own line that documents nothing stays as written, also when sorting moves it above its using directive; RH8301, RH8304, RH8305, and RH8307 do not report it. RH8401 is unchanged.
4. 4A: RH5020 reports such a comment wherever it reports a `//` or `/* */` comment; RH8303 reports only a comment that documents a declaration.
5. 5A: RH3201 reports an empty `///` or `/** */` that documents nothing, on its own line and behind code; not one that documents a declaration.

Each answer holds for every position in which the comment documents nothing.

Batch 2 (questions as asked in the chat; inputs and outputs in `02-spec-author.md` for 1 to 4 and `03-skeptic.md` for 5 and 6), answered "as recommended":

1. 1A: RH8308 reports only a comment that documents a declaration. A `/** */` comment is never reported by it, as today.
2. 2A: RH5020 does not report a comment that documents a declaration in any documentation mode; one that documents nothing is reported in every mode.
3. 3A: RH5020 never reports a later line of a `///` comment that starts behind code. In `a++; // three` with `/// four` on the next line, `/// four` is a comment of its own and is reported.
4. 4A: RH5306 does not report a list pattern with a `///` or `/** */` comment inside, as with a `//` comment.
5. 5A: the RH5203 fix moves a `///` or `/** */` line above the argument with it. A comment behind the comma stays there.
6. 6A: the RH5030 and RH3208 fixes keep a `///` or `/** */` comment behind the closing brace on the brace's line, with the blank line below it. A comment on its own line below the brace stays directly above the statement, with the blank line above it. The two rules are the complete list for this question.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Does the missing RH5114 fix need a question? | No; it is a bug against RH5114-003, whose example gets the `/** */` case | The requirement names no exception and gives exactly one output | An unchanged requirement demands the output | 6b71e8c |
| 2 | Spec author | Change doc | One, for questions 1 to 5 | They share one cause | Internal | 6b71e8c |
| 3 | Spec author | State FMT-DOC-003, FMT-DOC-014, FMT-BLANK-018 by the comment's cause instead of its place | Yes, as far as the answers allow | One statement instead of two sets | Internal wording | 6b71e8c |
| 4 | Skeptic | Statement blank-line fixes (RH5001 to RH5010, RH5012 to RH5019, RH5021, RH5029) and RH5405 to RH5407 tear a comment that documents nothing off its line | Repaired in this run; the change doc's entry 6 names them by cause | They are part of the cause, and the text on `main` is misplaced | Bugs against SHARED-STMT-004 and SHARED-BRACE-002, both unchanged | 6b71e8c |
| 5 | Skeptic | Fixes withheld for such a comment although the `//` twin gets one: RH5101, RH5102, RH5107, RH5108, RH5109, RH7004, RH3103, RH7102, and RH3102 for `{ /// c` above `;` | They stay withheld; each spec states it | A rare class, nothing is damaged (`sdd/policy.md`, *Code-fix coverage*) | Withholding a fix for a rare class puts nothing in question; name the class in the PR's `Review notes` | 6b71e8c |
| 6 | Skeptic | RH3102 offers its fix for `; /// done` | Withheld | RH3102-004 demands it | Bug against an unchanged requirement | 6b71e8c |
| 7 | Skeptic | RH5114 with several such comments in the gap, or one that spans lines | Fixed like the twin (extends decision 1) | RH5114-003 names no exception | Unchanged requirement | 6b71e8c |
| 8 | Spec author | RH5306: a comment on its own line in front of `[`, or behind `]` on its line | Not reported either | RH5306-001 names both positions for every comment; answer 2.4A's reason gives the same | Unchanged requirement and answered pattern (batch 2, answer 4) | 6b71e8c |
| 9 | Spec author | RH5203, RH5030, RH3208 fixes: later `///` lines of a comment behind the comma or brace | They stay with that comment | One comment, as in batch 2, answer 3; the formatter keeps it so | Answered pattern (batch 2, answer 3) | 6b71e8c |
| 10 | Spec author | RH7004 with such a comment behind a declaration that ends its block | Withheld; extends decision 5 | `main` puts the comment behind the new `}`, against RH7004-004 | Withheld fix for a rare class; name it in `Review notes` | 6b71e8c |
| 11 | Spec author | Where the refusal of member and accessor moves is stated | SHARED-ORDER-009, so for RH7103, RH7107, RH7108, RH7109 too | All are withheld on `main` already | No output changes | 6b71e8c |
| 12 | Spec author | New requirement SHARED-COMMENT-013 for the cause | Yes | One statement instead of one per spec | Internal | 6b71e8c |
| 13 | Test implementer | Do the fixes of decisions 5, 10, and 11 also have to be withheld in documentation mode `None`? | No. The specs limit the withholding to the modes `Parse` and `Diagnose`; in `None` the fix is offered as for the `//` or `/* */` twin. Where the twin is withheld too, such as RH3102 `; // done`, it is withheld in every mode | In `None` the comment is trailing trivia of the token in front, so the reason for withholding does not exist, and the twin's output is right | The output in `None` stays as on `main`; withholding in the parsing modes is the rare class of decision 5 | e57cb45 |
| 14 | Implementer | `UsingDirectiveHeaderBlankLineTests.LineOfSpacesBelowDocumentationCommentEndsTheHeader` expects no blank line below `/// Doc` | The test is wrong; it expects one blank line there, like its sibling with an empty line | FMT-BLANK-010 | Batch 1, answer 1 decides the output | cc97634 |
| 15 | Implementer | `RH5020...DocumentationOfADeclarationIsNotReported` holds an unmarked `// note` directly below a field | The fixture is wrong; it gets a blank line above `// note` | RH5020-001 reports an ordinary comment there on `main` too | Unchanged requirement | cc97634 |
| 16 | Merge, spec author | RH3201-009: an empty `///` or `/** */` between an older detached comment and a declaration's documentation | Reported, no fix, like the empty `//` there | main's requirement reads so already; the fix would turn a remark into documentation | Withheld fix for a rare class; name it in `Review notes` | cc97634 |
| 17 | Merge, spec author | RH3201-009: the older comment is itself empty | Only its own fix is offered at first; the separator's follows once it is gone | Same cause as 16, no extra code | Withheld fix for a rare class; name it in `Review notes` | cc97634 |
| 18 | Second merge, spec author | Entry 9 of main's `documentation-element-tags-and-inline-elements.md` and the RH5205 test `FixLaysOutTheDocumentationElementsInsideTheLambda` lay out a comment in front of a local function | Its text stays as written; the test changes. Name it in `Review notes` | The comment documents nothing. That doc decided the element layout, not whether it holds for such a comment: no decision or question of that run names the case | Batch 1, answer 3 names every position in which the comment documents nothing | merge 2 |

If a repair under 4 needs more than a small change per place, the implementer reports it instead of building machinery.

## Follow-up candidates

1. RH7108: moving `/* c */ add { ... }` above `remove` writes the accessor in column 1. Ordinary comment, outside the issue; text kept, no corpus hit. Mark (issue, register, or drop) before publishing.
2. RH3103: no fix for a field without a modifier (`Nullable<int> _a;`), or a parameter, below a comment line of any kind; no requirement says so (`04-spec-author.md`, `06-spec-author.md`). Damages nothing, no hit in `src/`. Mark before publishing.
3. RH3102: the fix joins two lines when `/* a */` stands in front of the `;`: `O(); /* a */ ;` with `O();` below becomes `O(); /* a */         O();` (`06-spec-author.md`). With a directive on the next line the result does not compile (`N(); /* h */ ;` above `#region R`; `scripts/apply-fix.sh` reports `invalid-result`, `05-test-implementer.md`). Damages user code: yes. No hit in `src/`. Mark: issue.

Before publishing, follow *Deferred register* in `08-spec-author.md` (`rh5403-doc-comment-between-header-and-brace.md` and `doc-comment-between-property-name-and-accessors.md` are out of date; `rh3201-fix-joins-detached-doc-comment.md` is decided on main), and *Deferred register* in `12-spec-author.md` (`doc-comments-separated-by-blank-line-at-end-of-file.md` is partly out of date), and re-check the seven deferred-register entries `03-skeptic.md` lists under *Follow-up candidates*.

## Next step

The cleaner found nothing to change (`11-cleaner.md`). `origin/main` moved again: 738d9ca, thoenissen/Reihitsu#2490 (documentation elements laid out completely, inline elements kept as written). It conflicts in the specs RH8304, RH8305, RH8307, and FMT-DOC; the code `DocumentationCommentUtilities` and `DocumentationCommentFormattingPhase`; and the tests of RH8305 and RH8307. Same procedure as for the first merge, open in the working tree: spec author (`12-spec-author.md`), test implementer (`13-test-implementer.md`), implementer (`14-implementer.md`), who concludes the merge commit.

Then cleaner, spec checker, auditor (full), validator, issue manager (candidate 3; mark candidates 1 and 2 first).

For the auditor's attention: `DocumentingCommentUtilities.IsDocumentingComment` now also counts, in mode `None`, a comment written behind one member as documentation of the next (SHARED-COMMENT-001); every rule that uses it is affected.
