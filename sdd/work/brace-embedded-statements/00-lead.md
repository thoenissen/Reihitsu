# Run: brace-embedded-statements

- Issue: thoenissen/Reihitsu#2412 (`agent-filed`: goals are proposals; its one comment carries the agent footer and is agent text too).
- Slug: `brace-embedded-statements`; branch `claude/compassionate-faraday-9z3ovu`; draft PR 2546.
- Lane: `behavior-change` — the formatter's output for a common shape changes, and the issue names three output questions.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none.
- Intake check: the goal does not hold on `main` (`b670827`): `scripts/format.sh` on the issue's input gives the unbraced line-break layout of FMT-BREAK-073 and FMT-BREAK-074, as the issue states.

## Maintainer clarifications

The accepted change doc `sdd/changes/2026-12/embedded-statement-lines.md`, *Braces for loop and resource bodies are a separate change*, records that the maintainer left to this change whether the bodies are braced, what happens to a `using`, `lock`, or `fixed` nested directly in one of the same kind, and the scope of RH5405; the layout of #2250 has to hold regardless for bodies that cannot be braced.

## Maintainer answers

Batch 1 (questions and options in `01-spec-author.md`); the maintainer answered all four "as recommended":

- **1A** — every unbraced body of the seven statements gets braces, whatever statement it is, a nested `using`, `lock`, or `fixed` of the same kind included.
- **2A** — an empty statement as the body gets braces like any other body; the `;` stays inside.
- **3A** — the same as for `if` and `else` today: comments never keep a body unbraced; a body stays unbraced, with today's layout, in exactly two cases: a directive between the header and the body, or an `#if` group that starts inside the body and ends behind it. 3C (escalation 10: declaring a directive between a header and its unbraced body unsupported) is declined.
- **4A** — RH5405 and RH5406 do not change; only the formatter braces these bodies.

Batch 2 (questions in `03-skeptic.md`, *Output questions* and *Internal choices* 1); the maintainer answered "as recommended":

- **1A** — in an interpolation that cannot hold a line break (non-verbatim, C# 10 and earlier), a body stays unbraced when the interpolation holds a documentation comment, and gets its braces on the line otherwise, both as for `if` and `else` today. 1B (escalation 10: declaring such a documentation comment unsupported) is declined.
- **2** — confirmed: a body also stays unbraced, with today's layout, when a conditional group starts in the header and ends inside the body. The rule: a body stays unbraced when a directive stands between the header and the body, or when a conditional group that reaches into the body does not lie wholly inside it; the case of 1A is the only other exception.

Batch 3 (audit finding 1, `12-auditor.md`); the maintainer answered 1A and 2A. Both hold for every owner, `if` and `else` included, and both change today's output for `if` and `else`:

- **1A** — a body that ends in an `if` without `else`, or in a `try`, stays unbraced when uncompiled code stands right behind it, so that an `else`, `catch`, or `finally` there keeps its statement. A body that ends in neither gets braces, also with uncompiled code behind it (`foreach (…) Console.WriteLine(item);` in front of `#if X` ⏎ `Console.WriteLine("done");` ⏎ `#endif`). Example for `if`: in `if (a) if (b) F();` in front of an uncompiled `else`, the body of `if (a)` stays unbraced and the body of `if (b)` is braced.
- **2A** — a body stays unbraced when uncompiled code inside it, outside any inner `{ }`, contains a `;` (`while (a) lock (this)` ⏎ `#if X` ⏎ `F();` ⏎ `#endif` ⏎ `G();`). Without a `;`, a conditional group wholly inside the body still gets braces around it, as 3A decided (`M(a,` ⏎ `#if X` ⏎ `1` ⏎ `#else` ⏎ `0` ⏎ `#endif` ⏎ `);`).

Batch 4 (`13-spec-author.md`, *Output questions*); the maintainer answered "as recommended":

- **1A** — a body that ends in an `if` or a `try` and stands in one branch of a conditional group whose `#if` stands in front of its owner gets braces, for every owner: no build holds both the body and the other branch. Where the `#if` stands behind the body, batch 3, 1A holds.
- **2A** — an uncompiled complete statement without a `;`, such as an empty block, inside the body keeps the body unbraced, for every owner. Uncompiled code that is only part of an expression still gets the braces around it.

Batch 5; the maintainer answered "as recommended":

- **1A** — a body stays unbraced, for every owner, when uncompiled code inside it, outside any inner `{ }`, contains a `;` or a `}`, whatever that code is. This replaces the condition of batch 3, 2A and batch 4, 2A: an uncompiled expression that contains a `}`, such as `new[] { 1 }` as an argument, keeps the body unbraced too; an argument without either character, such as `1`, still gets the braces around it.

Batch 6 (audit finding 3, `20-auditor.md`); the maintainer chose **A**; C (escalation 10) is declined. One rule for every owner — loops, `using`, `lock`, `fixed`, `do`, `if`, and `else` — replaces the conditions on conditional groups and uncompiled code of batches 1 (3A), 2 (question 2), 3, and 5. A body stays unbraced when one of these holds:

1. a directive stands between the header and the body (as before);
2. an `#if`, `#elif`, `#else`, or `#endif` stands anywhere inside the body, an argument list or an inner `{ }` included;
3. the body ends in an `if` without `else`, or in a `try`, and an `#if` follows directly behind it, whatever that `#if` contains;
4. the body is the `;` of a `while (…) ;`, and a conditional directive stands directly in front of that `while` or inside the statement in front of it, because the `while` could belong to a `do` in another build.

Together with batch 2, 1A (a documentation comment in a C# 10 interpolation) the list is complete. A body that ends in neither an `if` nor a `try` gets braces, also with an `#if` behind it. An `#else` or `#endif` behind the body, of a group that starts in front of it, does not count (batch 4, 1A). Withdrawn: the argument example with `#if` inside a body (it now stays unbraced, for `if` and `else` too), and every reading of what uncompiled code contains.

Batch 7 (`21-spec-author.md`, question 1); the maintainer answered with a principle instead of an option:

- **What cannot be formatted safely is not formatted.** Adding braces is a service of the formatter, not a duty. For the question asked this gives **A**: an `#if`, `#elif`, `#else`, or `#endif` in the header keeps every body unbraced, `if` included.
- The principle covers every further body whose braces could change or break another build: it stays unbraced, for every owner, without another question. The lead decides such a case, records it here, and lists it in the PR.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Which bodies the code fixes brace (change doc item 8) is a wrong list | State item 8 by its cause (the fix lays the code out as formatting does, FMT-PIPE-035), IDs as examples, RH5102 as second example (skeptic, internal choice 2) | Six fixes observed bracing `if` bodies contrary to the list | FMT-PIPE-035 is unchanged and demands the output; bodies follow 1A to 3A | |
| 2 | skeptic | `/** d */` example of `do` deleted without a successor | Add it to FMT-STRUCT-002 (skeptic, internal choice 3) | A test pins the shape | FMT-STRUCT-002 and 3A decide the output | |
| 3 | skeptic | RH3102's fix becomes available on empty loop bodies after formatting | One sentence in the change doc | A consequence a reader should know | RH3102-003 is unchanged, as behind `if` today | |
| 4 | implementer | `PhaseLineBreakOwnershipTests.CommentBehindIfConditionInLoopBodyIsKeptInOneRun` pins the unbraced loop body | The test implementer changes it to the updated FMT-PIPE-026 example | The spec example shows the loop's braces | 1A decides the output | |
| 5 | implementer | Six test files in the CLI and tooling tests are formatted besides `DefaultFileSystem.cs` | Accept | The repository's own sources follow the formatter; only braces are added | No visible surface | e74a000 |
| 6 | spec checker | Which roles repeat after the two text findings | Spec author, then the spec checker on the repair and the first audit side by side; no second cleaner pass | The repair touches two Markdown lines, nothing to format or build | No output changes | |
| 7 | repair 1, spec author | The brace condition of batch 4, 2A scans the parentheses of the disabled text | **Withdrawn, replaced by the answer to batch 5.** Replace it by a check without a scan of the text: disabled text that holds a `}` counts when the token behind the text starts a statement, an `else`, a `catch`, or a `finally`, or when the text stands between the parentheses of a statement's header | `sdd/policy.md` rules out parser-like rules over text for a rare class | Leaving a rare construct as written is local; every member the scan refused for safety stays refused. Listed in the PR | |
| 8 | repair 1, spec author | An `#if` in the owner's header counts like one in front of the owner (batch 4, 1A) | Accept | The reason of 1A gives only this output | Answered pattern; listed in the PR | f7ae41b |
| 9 | repair 1, test implementer | FMT-STRUCT-026 says its nested-`if` example holds with `#if DEBUG` behind it, which is now true only where that code is compiled | The spec author corrects the sentence | FMT-STRUCT-003 decides the braces | Batch 3, 1A decides the output | |
| 10 | repair 1, test implementer | An uncompiled `else` behind the statement the RH5403 fix formats: known limit, or refused too | Refused too; the test stays | Braces there break the other build, a safety rail; the formatter already captures whether disabled text follows the target | Batch 3, 1A decides the output | |
| 11 | repair 1, implementer | A new document fact, `IsRootFollowedByDisabledTextOfLaterGroup`, beside the existing one; FMT-PIPE-024 lists the facts "and no other" | Accept the flag; the spec author adds it to FMT-PIPE-024; the test implementer pins the two RH5403 shapes that tell the facts apart | The existing fact gives the wrong answer for both shapes, one of them a safety rail | Batches 3 and 4 decide the outputs | 5da08e7 |
| 12 | repair 1, implementer | A body in front of a group still open at the end of a node-level target stays unbraced unchecked | Accept | A rare class, left as written | `sdd/policy.md`, *Code-fix coverage* | 5da08e7 |
| 13 | repair 1, audit 2 | Finding 3 repeats the class of finding 1 (an architecture finding, no new repair round) | Refuse the whole class by its cause, a conditional directive that reaches the body, instead of reading disabled text or adding one check per member; the exact rule is batch 6 | Two enumerations missed members, and each new check only closes the cells found | Asked as batch 6 | |
| 14 | repair 1, spec author | Condition 4 behind a further `while (…) ;` (`21-spec-author.md`, question 2) | Its option A: the condition looks past every `while (…) ;` in front to the statement in front of them | The reason of batch 6, condition 4 (the `while` could belong to a `do` in another build) gives only this output | Answered pattern; listed in the PR | |
| 15 | repair 1, spec author | Condition 4 counts a directive that leads the statement in front of the `while`; condition 3 does not count an `#if` nested in a later branch of a group in front of the body | Accept both | The reasons of batch 6 and of batch 4, 1A give only these outputs | Answered patterns; listed in the PR | 927f498 |
| 16 | repair 1, spec author | The header of an `else` or a `do` is only the keyword; a `#pragma` in a header does not count | Accept both | No build changes behind a condition that stands elsewhere, and a `#pragma` belongs to no other build | Both keep today's output for `if`, `else` | e9fba06 |
| 17 | repair 1, test implementer | The document fact on the statement in front of a target that is a `while (…) ;` | Drop it from FMT-PIPE-024, with its tests; condition 4 reads the root's own tree only | No code fix passes such a target, and a case no caller reaches is not supported (`sdd/policy.md`, *Supported inputs*) | No caller reaches the output | |
| 18 | repair 1, test implementer | The author's blank line between a body that gets braces and a directive behind it moves behind the directive | Same output as behind an `if` today | Batch 1, 3A: the bodies behave as those of `if` and `else` do today | Answered pattern; listed in the PR | |
| 19 | validator | `CodeBehindEmptyStatementTests.EmptyStatementThatEndsAnotherStatementKeepsItsNeighborsAsAnyOtherStatement`, new on `main` with a28f32e, pins an unbraced empty loop body | The test implementer changes it to the braces (repair round 2, no compiled production change) | FMT-STRUCT-001 decides the braces | Batch 1, 2A; the same output as behind `if` today | |

## Follow-up candidates

- `LineBreakContainedBlockRewriter` and `SyntaxIndentationUtilities` each keep a private list of the statements that own a body (`06-implementer.md`): `register`, cleanup.

- The fixes of RH5405 to RH5407 brace a body the formatter leaves unbraced by 1A of batch 3, so an uncompiled `else` moves to the outer `if` (`13-spec-author.md`; run for RH5406 only; exists on `main`): `issue`, `bug`, damages user code. Named first under the PR's `Review notes`.
- The author's blank line between an unbraced body and a directive behind it is lost when the body gets braces, and one is written behind the directive (`22-test-implementer.md`; `if` on `main`, every owner now): damages no code, corpus not searched: `register`.
- `SwitchCaseBraceRewriter.SectionCarriesDirectives` (FMT-SWITCH-010) misses a conditional directive inside a statement when its group holds a section boundary; the closing brace of the section then stands in one branch only (CS1513 with `X`) (`26-auditor.md`; same output on `main`): `issue`, `bug`, damages user code. Named first under the PR's `Review notes`, beside the RH5405 to RH5407 one.

## State

- Audit 1 on 47922b6 (`12-auditor.md`): finding 1 (high, safety rail, PR-introduced), finding 2 (low, `line-breaks.md` line 18 names only `if`/`else`). Spec checker's repair check: consistent (`11`).
- Repair round 1 audited on 26673064 (`20-auditor.md`): findings 1 and 2 closed, finding 3 (high, repeats the class of 1). Spec checker (`19`): the two tests of `RH5403StatementMustNotBeOnSingleLineDisabledTextTests` lack `[Requirement("FMT-PIPE-024")]`; it goes into the next test pass.
- Batch 6 answered (A) and written (`21-spec-author.md`, 927f498). Batch 7 answered (A, as a principle) and written (`21a`, e9fba06). Tests, decision 17, code, and cleaner done (`22` to `24`, code 3401b41); `origin/main` merged. Spec checker consistent (`25b`), audit passed on ea3dfd9 (`26`), text repair merged (330ffd1). Replay: all 52 fail on `main` too. Issues #2553 and #2554 filed (`28`). Validator (`27`): one failing test, which `main` brought in (decision 19), repair round 2: test implementer (`29`), cleaner, auditor on the test change, validator again. Then publish.
- Register at publishing: a sighting in `embedded-statement-owner-list-copies.md`, not a new entry; `directive-in-unbraced-body-or-switch-section-trivia.md` now covers every owner; its statement that FMT-STRUCT-003 braces an `if` body with a group inside it, and its proposal to brace more, are both replaced by batches 6 and 7.
