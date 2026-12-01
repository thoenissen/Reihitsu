Role: implementer
Commit: see the commit that adds this file ("Remove the semicolon behind a declaration's closing brace")
Verdict: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The work rests on `00-lead.md`, `03-spec-author.md`, `04-test-implementer.md`, FMT-STRUCT-031, FMT-STRUCT-017/-018, SHARED-EMPTY-005, and the change doc.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/DeclarationClosingBraceSemicolonRemovalTransform.cs` (new type) | Token-level rewriter. At a closing brace followed by the declaration's own `;` (type, enum, extension block, block-scoped namespace; the brace present, the `;` a token), it drops the whitespace and line breaks directly in front of the `;`, lets the `;`'s trailing trivia follow, and splits the result as a parse of the text without `;` would: whitespace/ordinary comments up to the first line break trail the brace; the rest (own-line comments, directives, disabled text, `/** */` and `///` under Parse/Diagnose) leads the next visited token. The `;` is dropped. A directive or `///` ending its own line takes the line break of the `;`'s line along; a `//` comment keeps its line break when code or a comment stood behind the `;`; at end of file the line break of a directive in front of the `;` goes too. When the next token is not visited (detached node-level root whose last token is the `;`), everything trails the brace, so nothing is lost. `IsSemicolonBehindClosingBrace` is `internal static` for the write-back below | FMT-STRUCT-031, FMT-STRUCT-018 (gap no longer keeps braces) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/StructuralTransformPhase.cs` | Runs the new transform right before `EmptyTypeDeclarationSemicolonTransform`; summary and remarks updated | FMT-STRUCT-031, FMT-STRUCT-017 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/EmptyTypeDeclarationSemicolonTransform.cs` | `CreateSemicolonToken` keeps only the brace's trailing trivia; the branch that took a following semicolon's trivia is dead now that FMT-STRUCT-031 runs first, and is removed. XML summaries updated (FC-031). `CanConvertSafely` (Core, shared with the code fixes) is unchanged: with the `;` gone, its brace–semicolon clause no longer applies in the formatter, and the fixes keep withholding (SHARED-EMPTY-005) | FMT-STRUCT-017, FMT-STRUCT-018, SHARED-EMPTY-005 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | `WriteBackTrailingTrivia` (FormatNodeInDocumentAsync): when the target's last token was such a semicolon and the phases removed it (no marked token left), the trivia the phases left behind the brace stays and the line is ended as the semicolon's line was (new private `WriteBackBehindRemovedSemicolon`). Without it, `} // c⏎;` lost `// c` in the document (it overwrote the brace's trivia with the `;`'s) | FMT-STRUCT-031, FMT-STRUCT-016, FMT-PIPE-010 |
| `sdd/specs/formatter/structural-transforms.md`, `sdd/specs/README.md` | `DeclarationClosingBraceSemicolonRemovalTransform` added to `Code owners` | — |

## Policy owners
- `rg -n "CloseBraceToken.*SemicolonToken|SemicolonToken.*CloseBraceToken|BaseTypeDeclarationSyntax.*SemicolonToken" src --type cs`: the new transform (sole owner of "is this the `;` behind a declaration's closing brace"), `EmptyTypeDeclarationSemicolonTransform.CreateSemicolonToken` (now reads the brace only), and `GetOnlyMemberExpressionBodyRewriteUtilities` (accessor-list semicolon, unrelated). The empty-type brace–semicolon gap check stays in `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulBodyTrivia` (Core) for the code fixes only.
- Line-ending predicates reused, not copied: `SyntaxTriviaUtilities.EndsWithLineBreak` (Core).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 347 insertions(+), 14 deletions(-). New type: `DeclarationClosingBraceSemicolonRemovalTransform` (internal). New internal member on it, `IsSemicolonBehindClosingBrace`, used by `ReihitsuFormatter.WriteBackTrailingTrivia`.

## Deleted special cases
_N/A._ (No shape is declared unsupported.) The dead semicolon branch of `EmptyTypeDeclarationSemicolonTransform.CreateSemicolonToken` was removed as part of making FMT-STRUCT-031 the one owner.

## Tests run
- `scripts/test.sh --configuration Debug --project formatter`: Failed 1, Passed 7850 (the one: `ReihitsuFormatterNodeClosingBraceSemicolonTests.OwnLineCommentBetweenTheBraceOfATargetAndItsSemicolonStaysWhenTheSemicolonGoes`, D3 below).
- Focused formatter filter from `04-test-implementer.md`: 82 of 83 pass (same one failure).
- `scripts/test.sh --configuration Debug --project analyzer`: Failed 8, Passed 13125 — all 8 are the disputed rows D1–D3; no other analyzer test changed.
- `scripts/test.sh --configuration Debug --project architecture`: 282/282 passed.
- `scripts/test.sh --configuration Debug --project cli`: 482 passed, 1 skipped.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.

## Disputed tests or scope

**D1 — CRLF rows of one-line inputs (2 rows).** `RH5110…VerifyFixRemovesTheSemicolonOnTheBraceLineOfAOneLineClass` (CRLF) and `RH5404…VerifyFixRemovesTheSemicolonBehindANestedClassWithMembers` (CRLF). The input (`class C<T> where T : class { T _x; };`, `class H { class I { int _x; }; }`) holds no line break, so the CRLF row does not change it, and `LineEndingUtilities.DetectEndOfLine` falls back to `Environment.NewLine` — LF on Linux — for a document without one. The expected output is CRLF. The same input without `;` gives LF today too; the failure has nothing to do with the semicolon. The LF rows pass. Fix: drop the CRLF row, or give the input a line break.

**D2 — one-pass check on two-diagnostic documents (2 tests, 4 rows).** `RH5404…VerifyFixRemovesTheSemicolonBehindOneLineEnums` (LF, CRLF) passes the verifier (iterative and Fix All) and then fails in `VerifyCodeFixWithEndOfLine`'s `Assert.AreEqual(fixedSource, ApplyCodeFixAsync(plainSource))`. `ApplyCodeFixAsync` applies the first action for the *first* diagnostic only, so the second enum is still unfixed (`enum E { A, B }; // note`), and the full fixed source can never match. `RH5110…VerifyFixRemovesTheSemicolonBehindACommentAndKeepsTheComment` has the same two-diagnostic shape and will hit the same assertion once D3 is resolved. These tests need the verifier-only path (or a one-pass expectation for one diagnostic).

**D3 — blank line above an own-line comment that a node-level target loses with its semicolon (3 tests, 5 rows; visible output, spec-level).** `ReihitsuFormatterNodeClosingBraceSemicolonTests.OwnLineCommentBetweenTheBraceOfATargetAndItsSemicolonStaysWhenTheSemicolonGoes` (document part), `RH5110…VerifyFixOfOneClassRemovesTheSemicolonBehindAnOwnLineComment` (LF, CRLF), and the namespace half of `RH5110…VerifyFixRemovesTheSemicolonBehindACommentAndKeepsTheComment` (LF, CRLF).
- Input (target = `I`, through `FormatNodeInDocumentAsync`; RH5110 reaches it through `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`):
  ```csharp
  class O
  {
      class I
      {
          int _x;
      }
      // c
      ;
  }
  ```
- Expected (change doc, "Code fixes that format a type declaration"; test): `    }⏎⏎    // c⏎}` — with the blank line FMT-BLANK-011 gives in whole-document formatting.
- Actual now: `    }⏎    // c⏎}` — semicolon gone, comment kept once in its document column, no blank line.
- Why: once the `;` is gone, `// c` stands in the gap between `I`'s `}` and the next token, which lies outside the target. In whole-document formatting it leads `O`'s `}` and the blank-line phase inserts the blank line. A node-level run formats a detached target whose last token is now `}`: no token follows inside it, so no phase sees that gap, and the comment can only ride on the brace's trailing trivia (where the blank-line phase does not look). Getting the blank line would need either the write-back to predict FMT-BLANK-011 (a copy of another phase's decision), a placeholder token in the detached tree, or formatting a gap outside the target — none a cheap check (`sdd/policy.md`, *Special cases do not grow the source*). The node-level contract already writes the target's surroundings back as they stand in the document (FMT-PIPE-018 for the leading side), and the comment now belongs to that surrounding, so the current output is the document's text minus the `;` line.
- Options for the lead: (a) accept the current output — the change doc's RH5110 "After" and the three tests change to `    }⏎    // c` (visible output: maintainer); (b) treat it as an architecture finding (below) and decide on a mechanism; (c) withhold the RH5110/RH5404 fix when an own-line comment, directive, or disabled text lies between the target's closing brace and its semicolon (visible: the fix disappears for that input).
- Note: in the document tree the comment currently sits in the brace's trailing trivia behind a line break, which no parse produces; the text is right. If the lead prefers a parse-shaped tree, the write-back could move that part onto the document's next token's leading trivia (same text) — small, not done.

## Architecture findings
`FormatNodeInDocumentAsync` (and `FormatNode`) format a detached target, and the blank-line phase decides the blank line in front of a comment only in a gap between two tokens of the formatted root. FMT-STRUCT-031 can move trivia that belonged to the target (the semicolon's leading trivia) into the gap behind the target, so the node-level result can differ from whole-document formatting for that gap. Places: `DeclarationClosingBraceSemicolonRemovalTransform.RemoveSemicolonBehind` (the not-visited branch), `ReihitsuFormatter.WriteBackTrailingTrivia`, `BlankLinePhase`. Input: D3. I made the narrowest change (keep the comment, end the line as the document did) and did not restructure.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
