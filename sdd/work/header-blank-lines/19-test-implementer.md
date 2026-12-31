Role: test implementer
Commit: 57fb3e2e (tests; spec as of fa655dfb, production code as of b5d7c01d)
Verdict: tests written

Repair round 1, decisions 14 and 15. The prompt said that the code already behaves as decided. It does not in two places, one of them (RH5053, decision 14) not reported before, and 19 test cases fail (*Failing cases*). The expected values come from SHARED-HEADER-006, FMT-BLANK-026, and the decisions, not from the code.

## Tests

`AssertRuleResult` runs every formatter row under LF and CRLF. In a row left unchanged, the second pass gets the same input as the first, so it is covered; the two tests with an expected output run it. The rows of `HeaderElementBlankLineTestsBase` run in all four rule classes, under LF and CRLF, with documentation comments parsed and not parsed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HeaderElementBlankLineTestsBase.SyntaxErrorOfTheNextElementPlacedBehindTheElementChangesNothing` (new, 2 rows) | SHARED-HEADER-006, SHARED-HEADER-004; FC-003 | `VerifyFix` | passes for RH5050, RH5051, and RH5052 (6 cases); both rows **fail for RH5053** |
| `SkippedTextBlankLineTests.CommentOnItsOwnLineNextToSkippedTextGetsNoBlankLine` (new, 18 rows: a comment below and above the skipped text in all six gaps; a documentation comment; comments on both sides; a directive between; the author's blank line; two more above) | FMT-BLANK-026; FC-021 | `AssertRuleResult` | passes |
| `SkippedTextBlankLineTests.WhatStandsNextToSkippedTextGivesTheCommentBelowNoBlankLine` (new, 17 rows) | FMT-BLANK-026; FC-019, FC-021 | `AssertRuleResult` | all 17 **fail** |
| `SkippedTextBlankLineTests.CommentAboveAnUnknownDirectiveWithoutSkippedTextGetsTheBlankLine` (new) | FMT-BLANK-026, FMT-BLANK-011; FC-003 | `AssertRuleResult` | passes |
| `SkippedTextBlankLineTests.RegionDirectiveBelowACommentInAGapWithSkippedTextGetsItsBlankLines` (new) | FMT-BLANK-026, FMT-BLANK-013; FC-003 | `AssertRuleResult` | passes |

`SkippedTextBlankLineTests`: 17 of 89 cases fail. RH5050 to RH5053: 2 of 859 fail. `Reihitsu.ArchitectureTests` passes (375).

## Failing cases

**Decision 14, RH5053 only** (`SyntaxErrorOfTheNextElementPlacedBehindTheElementChangesNothing` in `RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzerTests`); expected RH5053 on the head, observed nothing:

- `namespace N;` / `where` / `async` / `: x` / `class C;`
- `namespace N;` / `[ "a"` / `class C;`

In both, the next element is a member that lacks its type name, no skipped text stands in the gap (syntax tree printed), and the compiler places CS1031 at (1,13), directly behind the `;`. The errors `HeaderElementBlankLineAnalyzerBase.HasSyntaxError` reads for a file-scoped namespace include those of its members, and it compares positions (read).

**Decision 15** (`WhatStandsNextToSkippedTextGivesTheCommentBelowNoBlankLine`); expected unchanged, observed a blank line above `// c`:

- `#pragma foo` / `) // note` / `// c`, in all six gaps: behind a file attribute list, an extern alias directive, a using directive, a file-scoped namespace head, and a member, and in front of a switch section.
- A blank line, then `#pragma foo` / `)` / `// c`, in the same six gaps.
- Behind a using directive: `) /* note */` / `// c`; `/* note */ )` / `// c`; `) // note` with a documentation comment below; a blank line between `#pragma foo` and `)`.
- In front of a switch section: two lines with a `)`, then `// c`.

## Scenarios (bug fix)

_None._ Not a bug-fix lane.

## Not covered, and why

- **The other side of decision 14, an error of the element or of the gap:** pinned by `DirectiveAtASyntaxErrorIsNotReported`, `HeadWithASyntaxErrorIsNotReported`, `SyntaxErrorBehindTheElementSilencesTheRule`, and `SyntaxErrorBehindTheElementInFrontOfAnotherOneSilencesTheRule`.
- **A region directive directly below the skipped text:** pinned by `RegionDirectiveBelowSkippedTextGetsItsBlankLines`.
- **The rules next to a comment in such a gap:** pinned by `SkippedTextWithoutASyntaxErrorSilencesTheRule`.
- **Two lines with a `)` behind a using directive:** the formatter skips that file for a syntax error (run).
- **FMT-BLANK-011 in gaps FMT-BLANK-026 is not about**, such as between two statements: a follow-up candidate of `18-spec-author.md`.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~SkippedTextBlankLineTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH505"
scripts/test.sh --project architecture
```

## Follow-up candidates

One addition to the FMT-BLANK-011 candidate of `18-spec-author.md`: between two extern alias directives and between two file attribute lists, a comment below skipped text gets no blank line either (run). No code damaged; no corpus hit. Mark: `register`, with that entry.
