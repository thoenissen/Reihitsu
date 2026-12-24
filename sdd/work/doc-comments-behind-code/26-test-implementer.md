Role: test implementer
Commit: 15a8725 plus the test changes of this handover's own commit
Verdict: tests written; 21 red (19 formatter tests, 2 cost rows)

The worklist is findings 1 to 4 of `25-auditor.md`; finding 5 has no test task. Its *Suggested change* and *Location* columns name fixes and causes; I did not use them. The expected values come from the requirements named below. No production code changed.

## Whole run

The findings concern code thoenissen/Reihitsu#962, #1533, and #2111 share, so this handover has one section.

### Tests

Paths are under `tests/Reihitsu.Formatter.Test/Regression/`. Every test except the cost test uses `AssertRuleResult(input, expected)`: exact output of one pass, second pass, each phase alone, the FMT-PIPE-021 round trip of every phase (`PhaseTreeRoundTrip`, called by `FormatterPass.Format`), LF and CRLF.

**Finding 1** — `Structural/TrailingCommaWhitespaceTests` (new). Requirements: FMT-STRUCT-019 (enum) or FMT-STRUCT-020 (initializers), FMT-PIPE-004, FMT-CLEAN-001.

| Test | Shape | Expected now |
|---|---|---|
| `DocumentationCommentInFrontOfTheTrailingCommaOfAnEnumLeavesNoWhitespace` | `enum E { A, B /** d */ , }` | red |
| `DocumentationCommentInFrontOfTheTrailingCommaOfTheOnlyEnumMemberLeavesNoWhitespace` | one member | red |
| `DocumentationAndBlockCommentInFrontOfTheTrailingCommaOfAnEnumLeaveNoWhitespace` | `/** d */ /* c */` | red |
| `BlockCommentInFrontOfTheTrailingCommaOfAnEnumLeavesNoWhitespace` | `/* d */`, fails on `main` too | red |
| `SpaceInFrontOfTheTrailingCommaOfAnEnumLeavesNoWhitespace` | no comment, fails on `main` too | red |
| `DocumentationCommentInFrontOfTheTrailingCommaOfACollectionInitializerLeavesNoWhitespace` | `new List<int> { 1, 2 /** d */ , }` | red |
| `SpaceInFrontOfTheTrailingCommaOfACollectionInitializerLeavesNoWhitespace` | the same without a comment | red |
| `DocumentationCommentInFrontOfTheTrailingCommaOfADictionaryInitializerLeavesNoWhitespace` | `{ 3, 4 } /** d */ , }` | red |
| `DocumentationCommentInFrontOfTheTrailingCommaOfANestedCollectionInitializerLeavesNoWhitespace` | `L = { 1, 2 /** d */ , }` in an object initializer | red |
| `DocumentationCommentInFrontOfTheTrailingCommaBehindANestedObjectInitializerLeavesNoWhitespace` | `new List<D> { new D { X = 1 } /** d */ , }` | red |
| `DocumentationCommentInFrontOfTheTrailingCommaOfAWrappedArrayInitializerLeavesNoWhitespace` | array initializer on several lines | red |
| `DocumentationCommentInFrontOfTheTrailingCommaOfAnArrayInitializerOnOneLineKeepsOneSpace` (FMT-STRUCT-020, FMT-SPACE-014) | control | green |
| `DocumentationCommentThatTouchesTheTrailingCommaOfAnEnumLeavesNoWhitespace` | control, no space in front of the comma | green |

**Finding 2** — `UsingDirectives/UsingDirectiveBlockEndingWhitespaceTests` (new). Requirements: FMT-USING-007, FMT-PIPE-004, FMT-CLEAN-001; FMT-DOC-001 where a documentation comment documents the type; FMT-USING-006 where `/* s */` moves with its directive.

| Test | Shape behind `using System.Linq;` | Expected now |
|---|---|---|
| `SingleLineDocumentationCommentBehindTheOldLastDirectiveLeavesNoWhitespace` | `/// s` | red |
| `DelimitedDocumentationCommentBehindTheOldLastDirectiveLeavesNoWhitespace` | `/** s */`, fails on `main` too | red |
| `TypeBehindTheOldLastDirectiveLeavesNoWhitespace` | `class C`, fails on `main` too | red |
| `TypeBehindTheBlockCommentOfTheOldLastDirectiveLeavesNoWhitespace` | `/* s */ class C`, fails on `main` too | red |
| `NamespaceBehindTheOldLastDirectiveLeavesNoWhitespace` | `namespace N`, fails on `main` too | red |
| `NamespaceBehindTheBlockCommentOfTheOldLastDirectiveLeavesNoWhitespace` | `/* s */ namespace N`, fails on `main` too | red |
| `BlockCommentBehindTheNewLastDirectiveLeavesNoWhitespace` | control, `/* l */` in place of `// l` | green |
| `DocumentationCommentThatTouchesTheOldLastDirectiveLeavesNoWhitespace` | control, no space in front of `/// s` | green |

**Finding 3** — `UsingDirectives/UsingDirectiveDocumentationCommentTests`. Requirements: FMT-PIPE-021, FMT-PIPE-004, FMT-USING-006.

| Test | Shape | Expected now |
|---|---|---|
| `CommentPlacedBelowASingleLineDocumentationCommentFormsOneCommentWithIt` | the shape of the finding | red |
| `ElementSplitOverTheLeadingAndTheTrailingCommentIsLaidOutInTheSameRun` (also FMT-DOC-004, FMT-DOC-009) | `/// <summary>x` above, `/// y</summary>` behind | red |
| `DelimitedCommentPlacedBelowASingleLineDocumentationCommentStaysACommentOfItsOwn` | control, `/** a9 */` behind | green |

**Finding 4** — `FullPipeline/LongExpressionCostTests.DocumentationCommentsBehindStatementsGrowLinearly`, category `Cost`. FC-046; no requirement, so no tag. Helper: the class's own `AssertCostGrowsLinearly` (500 against 4,000 comments, bounds: memory ratio 16, time ratio 32), behind an `AssertRuleResult` of the base input, which must stay as written.

| Row | Memory ratio | Time ratio (processor / wall clock) | Expected now |
|---|---|---|---|
| `Single-line` (`/// x`) | 7.2 | 59.2 / 60.1 | red |
| `Delimited` (`/** x */`) | 7.2 | 59.4 / 60.1 | red |

250 against 2,000 comments gave a time ratio of only 38 to 46, too close to the bound of 32.

### Why each test is red

- Findings 1 and 2: every failure is `Formatter output mismatch` on the first pass, with exactly one character too many, at the end of the last element's line (finding 1) or on the line behind `using System.Text; // l` (finding 2). Nothing else differs.
- Finding 3: both failures are `The output of UsingDirectiveOrderingPhase does not parse back to its tree (FMT-PIPE-021)`: two documentation comments in the tree, one in the text. Every later phase repeats the message. The round-trip check fails before the output is compared, so the output of the split element is not yet reported by the test. The CLI shows it: two lines after the first pass, the expected four after the second.
- Finding 4: the time bound fails, the memory bound holds.
- The assertions stop at the first failing line ending, so every red was seen under LF; CRLF runs once LF passes.

## Not covered, and why

- Finding 1, a line break behind the comma: pinned by `TrailingCommaDocumentationCommentTests`. Another comment behind the comma: pinned there with `// after`.
- Finding 2, a `/** s */` or `/// s` in front of a namespace: it moves with its directive (FMT-USING-006), pinned for `/// s` by `CommentBehindTheLastDirectiveInFrontOfANamespaceMovesWithItsDirective`.
- Finding 3, a `//` lead and no lead: pinned by `CommentPlacedAboveItsDirectiveGoesBelowTheCommentThatLeadsTheDirective` and `CommentOfTheDirectiveThatBecomesTheLastOneIsPlacedAboveItInFrontOfAType`.
- An object initializer's own trailing comma: it stays (FMT-STRUCT-020), so no comma is removed there. "Nested object initializers" in the finding is covered in both readings that remove a comma.

## Commands

- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~TrailingComma|FullyQualifiedName~UsingDirectiveBlockEndingWhitespaceTests|FullyQualifiedName~UsingDirectiveDocumentationCommentTests"`: 19 red, 109 green.
- `scripts/test.sh --no-build --project cost --filter "FullyQualifiedName~DocumentationCommentsBehindStatementsGrowLinearly"`, on its own: 2 red, 8 minutes while red, because a red row runs all nine rounds; a passing row stops after three.
- `scripts/test.sh --no-build --project architecture`: 367 green.
- The Release build is free of warnings; `scripts/format.sh` changes none of the four files.

## Open questions

_None._ Every expected value is decided by a requirement.

## Follow-up candidates

_None._
