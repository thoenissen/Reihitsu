Role: skeptic
Commit: a14baba4 (production code as on `main` at c0c1e29)
Verdict: proceed

The requested behavior, FMT-BREAK-103, and the three maintainer answers agree with each other and with the code. Nothing visible is left open. Three texts of the spec author's draft need a correction before the change doc is accepted (*Internal choices*, 1 to 3).

## Premise

Real, and reached by the CLI (`scripts/format.sh`) and by every code fix whose formatted node holds the switch.

- `main` decides the brace in `LineBreakBlockRewriter.VisitSwitchSection` through `BracePlacer.NormalizeContainedBlock` and `TokenGapNormalizer.PlaceTokenOnOwnLine`, which breaks the line only when `TokenGapUtilities.HasLineBreakBetween` finds no line break. That check counts a line break inside a comment's text.
- Any other first statement goes through `TokenGapNormalizer.EnsureTokenStartsLine`, which does not count it (SHARED-BLANK-008). `EnsureLabelsAndFirstStatementStartOnSeparateLines` excludes a block from it by name.
- The issue's two inputs give today what it reports, apart from the indentation of the block. Both outputs are kept (answers 1A and 3A). Only 2A changes output.
- The issue names the wrong file (`line-breaks.md`; it is `line-breaks-statements.md`) and expected no output change. 2A departs from that by a maintainer answer.

How the "after" was checked: in a throwaway worktree, now removed, a block was placed as any other first statement is. On all 9 fixtures below, LF and CRLF, the only difference from `main` is the line break in front of the brace where FMT-BREAK-103 asks for it; a second run changes nothing, and the output compiles (one fixture needs `/unsafe`). `scripts/test.sh --project formatter` over the line-break, switch, brace, comment, and documentation tests: 11001 passed, 0 failed, so no existing test pins the output that 2A changes. This is evidence about the spec, not a source of expected values.

## Mechanism and candidates

Mechanism: a block that is a section's first statement is placed by a check that takes a line break inside a comment's text for the end of the label's line, while the requirement asks for a line break outside it.

Dispatch: `SwitchSectionSyntax.Statements[0]`, three cases: `EmptyStatementSyntax` (left as written), `BlockSyntax` (this change), every other `StatementSyntax` (already placed). `checked { }`, `unsafe { }`, `l: { }`, and `if (…) { }` as the first statement are not a `BlockSyntax`; run, and they already start the line below the comment.

## Breaking inputs

Classes that reach the change: FC-003, FC-004, FC-005, FC-010, FC-013, FC-019, FC-020, FC-021, FC-027, FC-032. Of the matrices for every change, *Trivia in a gap* applies (gap between the last label's colon and the brace). *Picking the last element* applies to "the section's last label". The others do not: no token is removed, no declaration or attribute moves, no type is read, no walk is added.

Every row was run. "Moves" is red on `main`; "same" is green on `main`. No existing test puts the brace behind a comment on its own line; `BracedSwitchSectionCommentLayoutTests.AlreadyBracedSectionsWithTheseCommentLayoutsStayUnchanged` pins only the result of the one-line comment case (`case 2: /* p */ /* q */` above `{`).

| Gap between colon and `{` (`⏎` is a line break) | Result | Pinned by |
|---|---|---|
| nothing: `case 1: {` | same, own line | `LineBreakRequirementTests.SwitchStatementSectionBlockAndSwitchExpressionBracesStartTheirOwnLines` |
| `/* a */`, `/** a */`, several of them, on the label's line | same, own line | none found for the input form |
| `// c⏎`, `/// c⏎` | same, own line | none found for `///` |
| `/* a⏎b */`, `/** a⏎b */` | moves | none found |
| `/* a */ /* b⏎c */`, `/** a */ /* b⏎c */` | moves | none found |
| `/** a⏎b */ /** c⏎d */`, `/* a⏎b */ /* c */` | moves | none found |
| `/* a⏎b */ // c⏎` and `/* a⏎b */ /// c⏎` | same, own line | none found |
| `⏎/* a */`, `⏎/** a */`, `⏎/* a⏎b */`, `⏎/* a⏎b */ /* c */`, `⏎/* a */ /* b⏎c */` | same, stays behind | none found |
| `/// t⏎/* c */`, `/* a⏎b */⏎/* c */`, `/* a⏎b */⏎⏎/* c */` | same, stays behind; the blank line goes | none found |
| `⏎/** a */⏎`, `/* a⏎b */⏎⏎` | same, own line | none found |
| `/* a⏎b */⏎#pragma …⏎` | same, own line | none found |
| `/* a⏎b */⏎#if false … #endif⏎/* c */` | same, stays behind | none found |
| `⏎#if NOPE … #else⏎/* a⏎b */`, the block in the active branch | same, stays behind; the inactive branch is kept as written | none found |

Further shapes, all run:

- Labels: `case 1: case 2: /* a⏎b */ {`, `default: /* c⏎d */ {`, a pattern label with `when` — moves when the comment is behind the last label. A comment behind an earlier label (`case 3: /* a⏎b */ case 4: {`) or in front of the colon (`when y > 5 /* v⏎w */ : {`) — same.
- Section: the block with `break;` behind it, with further statements behind it, empty (`{ }`), and with a comment behind its own `{` — moves. Nested switches in the block and in a lambda — each level moves in one pass.
- The other side of the scope: a block that is not the first statement, `; /* a⏎b */ {` and `A(); /* a⏎b */ {`, and the block's `}` behind `A(); /* a⏎b */` — same, behind the `*/`.
- Next to a section the formatter braces itself — both blocks get the same lines.
- Tabs around the comment, no space at the comment's edges, a whole class on one line — moves, stable.
- Code fixes: RH3202 (from the change doc) as the red case is enough; the fixes share one entry into the formatter.

One trap: `case 2: [X] { A(); }`. The block's first token is then `[`, not the brace. It parses, but never compiles (CS7014), and `main` leaves `[X]` on the label's line and moves only the brace. FMT-BREAK-103 names the brace, so that output stays; placing the statement's first token instead of the brace would change it, also without a comment. No test is needed for code that never compiles; the implementer should know it.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, line-break phase, a section's block | must change |
| Formatter, every other phase | must stay; the switch-case brace phase inserts its braces on the lines the change gives (FMT-SWITCH-015 holds) |
| Code fixes and Fix All | no code change; results follow the formatter (list below) |
| Analyzers | no code change. RH5010, RH5020, RH5022 to RH5026, RH5028, RH5030, RH5103, RH5204, RH5402, RH5403, RH6009, RH6018, RH6025 report nothing in today's output or the new one. RH5104 reports fewer comments (*Internal choices*, 3) |
| `Reihitsu.Core` | not involved; the shared line-start fact already decides it |
| Rule pages, CLI, Playground code | not involved |
| Tests | new ones for FMT-BREAK-103; no existing one changes |

## Refuse option

Leaving the brace behind the `*/` costs nothing and is answer 2B, which the maintainer rejected. The change costs a few production lines, no new type, and no new mechanism: the helper that places every other first statement already makes the decision, so the change removes a difference rather than adding a special case. The class is rare: no file of `src/` holds it.

Declaring the shape unsupported is not an option to escalate: the change adds no special case, so the shape would delete none. The wider shape, code behind the `*/` of a comment that spans lines, was already put to the maintainer and declined (`sdd/changes/2026-12/moved-strings-and-comments.md`, *No shape is declared unsupported*).

## Output questions

_None._ `/* a⏎b */ /* c */ {` (decision 3 in `00-lead.md`) follows 2A: its reason, that any other first statement already moves below such a comment, gives exactly one output there.

## Internal choices

1. **The change doc's list of code fixes, entry 2, is incomplete.** "These fixes lay it out" names 17 rules. RH2001, RH5115, and RH5116 lay the block out too; run on `main`, each writes `*/ {` with the block laid out. Inputs: RH2001 on `private Action<int> P { get; set; } = x => { switch (x) { case 1: /* a⏎b */ { …; break; } } };`; RH5115 on a wrapped chain `q⏎.Select(x => { …switch… })⏎.ToArray()⏎[0]`; RH5116 on `q.Select(x => { …switch… }).ToArray()⏎!;`. The cause the members share: the fix hands the formatter a node that holds the block, and does not name the code around the block as a part that keeps its own layout (SHARED-FIX-013). Recommendation: state that cause and name a few rules as examples, not a closed list. RH3004, RH5110, RH5113, and RH5404 were run and keep the block as written; RH5401 and RH5419 offer no fix there.
2. **FMT-BREAK-103 says it "leaves the place of every other brace behind a comment unspecified". That is not so.** FMT-BREAK-002 and FMT-BREAK-008 ask for those braces on their own lines, and SHARED-COMMENT-012 says what follows from that behind a `*/`; its exception now names only the section's brace. Read literally, the sentence lifts those requirements for the `{` of an `if` or a method and for the section block's own `}`. Recommendation: say that the requirement decides only this brace and that other braces follow their own requirements. That the formatter does not yet do what they ask is an open defect, tracked elsewhere, not an unspecified case.
3. **RH5104 does not report the same comments in both outputs**, against `02-spec-author.md`. A comment that shares a line only with the brace shares it with no code once the brace has moved, so RH5104-002 exempts it. In entry 1 of the change doc, `case 3`, `/* g */` is reported in *Before* and not in *After*; `/* e⏎f */` is reported in both. Run on `case 1: /* e⏎f */ /* g */ { A(); break; }`: 2 diagnostics, then 1. This is unchanged RH5104 behavior on a different input, and the same happens today with a statement in place of the block, so it is no output question. Recommendation: the sentence "No diagnostic, message, or rule page changes" says that no rule changes, and adds this consequence.
4. In FMT-BREAK-103's first example, `case 2: // c⏎{` is a case of the second bullet (the line break that ends the `//` comment counts), but the caption gives the first bullet's reason for the whole example. Recommendation: move it to the second example. No output is affected.

Boundary check (question 12): FMT-BREAK-103 is stated by its cause, and no member the cause covers is missing. The exceptions in SHARED-COMMENT-012 are a list of tokens, each pointing to the requirement that decides it; restating them as one principle is thoenissen/Reihitsu#1572's job.

A separate requirement, a change doc, and the scope of one brace are sound. The answers do not prejudge thoenissen/Reihitsu#1864 or #2074.

## Issue goals

- "FMT-BREAK-008 states where such a comment goes": change to "FMT-BREAK-103 states it and FMT-BREAK-008 points there". No visible output.
- "Lane: tests" and "today's output is kept": superseded by answer 2A, which changes output.
- "A formatter test for each of the two inputs": keep, as part of the matrix above.

The issue's purpose is met, so `Closes` fits.

## Architecture findings

_None that needs a decision._ Two checks for "does the token start its line" exist side by side (`HasLineBreakBetween` and the shared line-start fact). For the run's brace, the change ends the disagreement. For the other constructs it is known: thoenissen/Reihitsu#2074 and `squad/deferred/line-start-token-behind-multi-line-comment-tail.md`.

## Follow-up candidates

_No new ones._ Sightings for `squad/deferred/line-start-token-behind-multi-line-comment-tail.md`: a later block statement of a section behind `A(); /* a⏎b */`, and the `}` of a section's block behind `A(); /* a⏎b */`, stay behind the `*/`. No code is damaged; no corpus hit in `src/` (searched for code behind the `*/` of a comment that spans lines; `thoenissen/Scruffy` not searched).
