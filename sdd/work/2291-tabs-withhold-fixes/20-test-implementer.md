Role: test implementer
Commit: the commit that adds this file, on top of 452cbbd
Verdict: tests written

My prompt carried no suspected cause or fix. Decision 24 decides the outcome: the text stays, the fix stays offered. I did not use the cause that `19-auditor.md` states.

## Tests

All in the new class `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineTextAroundTheSemicolonTests`, every row under LF and CRLF. 104 cases: 85 fail, 19 pass. In every failing case the only difference is the lost text: the lines the body keeps or gets are as expected.

"Laid out" below means a line of the body would start left of the declaration's line, so the whole body is laid out as formatting the declaration does.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentOnTheClosingBracesLineStaysWhenTheBodyIsLaidOut` (block, two blocks, `/** */`, block over two lines, `//`, block with `;` on the next line) | RH5110-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | red |
| `CommentsInFrontOfAndBehindTheSemicolonStayWhenTheBodyIsLaidOut` (also both comments with the same text) | FMT-PIPE-010, RH5110-003, FMT-STRUCT-031 | same | red |
| `CommentOnItsOwnLineStaysWhenTheBodyIsLaidOut` (blank line written in the input) | RH5110-003, FMT-STRUCT-031 | same | red |
| `CommentOnItsOwnLineGetsTheBlankLineTheFormatterWritesWhenTheBodyIsLaidOut` | FMT-BLANK-011, RH5110-003, FMT-STRUCT-031 | same | red |
| `DirectiveInFrontOfTheSemicolonStaysWhenTheBodyIsLaidOut` (`#pragma` alone and next to a comment, `#if X`/`#endif` in front of the `;`, `#if !X`/`#endif` around it) | RH5110-003, FMT-STRUCT-031 | same | red |
| `DisabledTextInFrontOfTheSemicolonStaysWithTheSemicolonWhenTheBodyIsLaidOut` | RH5110-003, FMT-STRUCT-031 | same | green |
| `CommentBehindTheSemicolonStaysWhenTheBodyIsLaidOut` (no text in the gap) | FMT-PIPE-010, RH5110-003, FMT-STRUCT-031 | same | green |
| `TextOnTheLineOfTheSemicolonStaysBelowTextThatEndsItsLineWhenTheBodyIsLaidOut` | FMT-PIPE-010, RH5110-003, FMT-STRUCT-031 | `ApplyCodeFixAsync`, lines compared without indentation and blank lines | red |
| `CommentInFrontOfTheSemicolonStaysForEveryBodyThatCannotKeepItsLines` (raw string with spaces, interpolated with tabs and with spaces, wrapped line) | FMT-PIPE-035, RH5110-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | red |
| `TextAroundTheSemicolonStaysBehindABodyWithAWrappedLineLeftOfTheDeclaration` | FMT-PIPE-010, FMT-PIPE-035, RH5110-003, FMT-STRUCT-031 | same | red |
| `LineCommentStaysBehindTheClosingBraceOfATypeInColumnZero` | FMT-PIPE-035, RH5110-003, FMT-STRUCT-031 | same | red |
| `CommentInFrontOfTheSemicolonStaysForEveryKindOfTypeWhenTheBodyIsLaidOut` (struct, interface, record, record struct) | RH5110-003, FMT-STRUCT-031 | same | red |
| `CommentInFrontOfTheSemicolonOfAnExtensionBlockStaysWhenTheBodyIsLaidOut` | RH5110-003, FMT-STRUCT-031 | same | red |
| `TextInFrontOfTheSemicolonStaysWhenAnEmptyBodyIsLaidOut` (`}` left of the declaration) | FMT-PIPE-035, RH5110-003, FMT-STRUCT-031 | same | red |
| `CommentInFrontOfTheSemicolonStaysWhenTheNextMemberIsMovedToItsOwnLine` | RH5110-003, SHARED-FIX-007, FMT-STRUCT-031 | same | red |
| `TextAroundTheSemicolonStaysWithTheSemicolonWhenTheBodyKeepsItsLines` (raw string exactly in the declaration's column; seven kinds of text) | FMT-PIPE-010, FMT-PIPE-035, RH5110-003 | same | green |
| `FixAllCorrectsEveryDiagnostic` (two types) | FC-008 | `GetFixAllScenario` | red |

**Check of the expected values.** I ran `scripts/format.sh` on the source of every exact row. Each laid-out row equals its output, apart from the shared-line test: there formatting also writes a blank line in front of `class Z`, which SHARED-FIX-006 forbids the fix.

## Not decided by a requirement

Text behind the `;` where the gap's last comment or directive ends its line:

```csharp
    } // c
    ; // d
```

FMT-STRUCT-031 decides that `// d` goes on the line below. Nothing decides, for this fix, the **column** of `// d` or a **blank line** in front of it. Formatting the document writes a blank line and the declaration's column; FMT-PIPE-010 keeps the target's trailing trivia as it stands, which is one space and no blank line; SHARED-EMPTY-006 states the declaration's column for the empty-type fixes only. The test compares the lines without indentation and blank lines, so it holds for each answer. Once the lead decides, the test can be made exact.

One value the lead may want to confirm: the blank line in front of an own-line comment. I took it as decided, because RH5110-003 lays out the code through the `;` as formatting does, FMT-BLANK-011 writes the line, and SHARED-FIX-007 demands a result that formatting does not change. The *Why* of RH5404-004 says only whole-document formatting decides that line, and SHARED-EMPTY-006 forbids it for its own fixes. Only `CommentOnItsOwnLineGetsTheBlankLineTheFormatterWritesWhenTheBodyIsLaidOut` depends on it.

## Observations beyond the finding

- `#if X`/`#endif` without disabled text in front of the `;` is lost too. The class table of `19-auditor.md` lists `#if … #endif` as holding; that is true only with disabled text between the two.
- `#if !X`/`;`/`#endif`: the fix drops `#if !X` and leaves `#endif` alone, so the result has a directive error. `scripts/apply-fix.sh` reports `invalid-result`.
- `ReihitsuFormatter.FormatNode` on the declaration alone returns `/* c */` and `// c` on the brace's line, but not a comment or directive on a line of its own in front of the `;`. FMT-STRUCT-031 (*Inside the formatted node*) leaves the node-level result undecided. Decision 24 sends a repair that is more than a small change back to the lead.

## Not covered, and why

- Text in the gap where the body keeps its lines, for `/* c */`, `// c`, an own-line comment, `#if`/`#endif`, and disabled text with an ordinary body: pinned by `VerifyFixKeepsABlockCommentInFrontOfTheSemicolon`, `VerifySpecificationExampleOfLineCommentBehindTheBraceIsFixedAndKept`, `VerifyFixKeepsAnOwnLineCommentInFrontOfTheSemicolon`, `VerifyFixKeepsADirectiveInFrontOfTheSemicolon`, `VerifyFixKeepsDisabledTextInFrontOfTheSemicolon`. The new test for that side adds the boundary column, text on both sides of the `;`, `/** */`, `#pragma`, and a `;` inside a group.
- `#region` in the gap: no fix is offered (`19-auditor.md`), because the formatter refuses the shape (FMT-UNSUP-023).
- `///` behind the `;`: it belongs to the next member's leading trivia, outside the target.
- The other layout fixes: the auditor's sweep found no other fix that loses such a comment. RH5404 is withheld for this gap (RH5404-004).
- Second pass: `Verify` re-analyzes the result, and the comparison with `scripts/format.sh` covers the layout.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~TextAroundTheSemicolonTests"` — 85 failed, 19 passed
- `scripts/test.sh --project architecture` — passed

## Follow-up candidates

_None._
