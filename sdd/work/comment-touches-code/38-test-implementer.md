Role: test implementer
Commit: 335dc9b22999727f6620e27200a410d55358c2b3
Verdict: tests written

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH6021ColonsMustBeSpacedCorrectlyFormatterTests.VerifyFormatterOutputWithStrayDocumentationCommentBehindColonIsNotReported` (changed) | RH6021-002, FMT-SPACE-046 | `VerifyFormatter(source, fixedSource)` | passes; expects `: /// x` for `:/// x`, and no RH6021 diagnostic on either |

Why the specs demand the new output: the `/// x` documents nothing, so it is an ordinary comment that touches the `:` in front of it (SHARED-TOUCH-001). The colon of a constructor initializer is in neither the table of SHARED-TOUCH-002 nor the list of SHARED-TOUCH-003, so no exception applies, and FMT-SPACE-046 inserts one space, also in a gap with a line break. The line break behind the comment stays.

## Not covered, and why
- Cost category: every comment in a source of the 20 files with serial tests was read. Only `RH6025CommentsMustNotTouchCodeCostTests`, written in this run, has a comment glued to code; it passes.
- Self-hosting project: its files hold no source fixture with a comment. Its scans read the repository's own source; the rows named after RH6025 and RH6021 pass. The other rows were not run; CI runs them.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6021|FullyQualifiedName~RH6001"`: Passed 70, Failed 0
- `scripts/test.sh --project architecture`: Passed 367, Failed 0
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH6025"`: Passed 3, Failed 0 (analyzer; the formatter project has no match)
- `scripts/test.sh --project selfhosting --filter "Name~RH6025|Name~RH6021"`: Passed 39, Failed 0

## Follow-up candidates
_None._
