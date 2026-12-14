Role: test implementer
Commit: edd0964
Verdict: #1773: tests written; #1443: tests written

This is a follow-up pass on `00-lead.md` *Decisions taken* row 10. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Production code is as of 5e04e7f. I touched no spec file and no production file.

## thoenissen/Reihitsu#1773

### Tests

No change. The keep-side tests of `05-test-implementer.md` are unchanged, and the full analyzer run below passes them.

### Not covered, and why

As in `05-test-implementer.md`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1443

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyContainingClosingBraceBehindABlockCommentOnItsLineKeepsTheFixAndGetsALineOfItsOwn` (renamed from `VerifyContainingClosingBraceThatStaysBehindABlockCommentOnItsLineKeepsTheFix`; row 10) | SHARED-EMPTY-009, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` (LF, CRLF) | pass |

What changed in it:
- The expected output went from `    class A; /* note */ }` to `    class A; /* note */⏎}`, as row 10 decides. The input is unchanged.
- The old name said the brace "stays behind", which is no longer true, so I renamed the test.
- The summary now says the brace gets a line of its own in the column of the namespace's line.
- I added the tag `[Requirement("SHARED-FIX-007")]`, because the new expected output comes from *The closing brace of the list*. The existing `SHARED-EMPTY-009` tag stays: the fix is still offered, since the removal does not put the brace at the start of a line.

### The repeated search for existing tests

**Scope.** The test files of every fix in SHARED-FIX-007 (*The fixes it applies to*): `RH2001*`, `RH3202*`, `RH3203*`, `RH3205*`, `RH3206*`, `RH3207*`, `RH3209*`, `RH3210*`, `RH5110*`, `RH5111*`, `RH5113*`, `RH5401*`, `RH5404*`, `RH5408*`, and `RH5412*` to `RH5419*` under `tests/Reihitsu.Analyzer.Test`, the formatter-parity files included.

**Pattern.** A `}` behind a token other than `{` on the same line, with any gap of whitespace and/or block comments between them: `([^\s{])((?:\s|/\*.*?\*/)*)\}`. The search first removed the markup (`{|RHxxxx:`, `{|#n:`, `|}`). It then dropped a brace that closes a `{` opened earlier on the same line, such as an accessor list or a body. That gave 169 lines. Each line was attributed to its test method and its string variable.

**Other test files.** I also ran `rg` for the listed rule IDs in test files outside those prefixes. The only hits are mentions in comments, `ChainedMemberFixCostTests`, which measures cost and asserts no output text, and the Tooling test of RH2001, whose fixture has no shared line.

**Result.** I found no further expected output that the rule changes. Every hit in an expected output fits one of these cases:
- The brace belongs to a sibling body or a nested type that stands in front of the changed member, not to the list behind it:
  - `RH3202…AnalyzerTests.FixSeparatesTheMethodOnALineThatBeginsWithAStatementOfASiblingsBody`, `A(); }`
  - `RH5417…AnalyzerTests.FixSeparatesTheMemberOnALineThatBeginsWithAStatementOfASiblingsBody`
  - `RH3202…ChainedMemberTests.VerifySpecificationExampleOfMethodsBehindABodyARawStringAndANestedMember`, `int _x; }`
  - `…FixSeparatesAMethodBehindASiblingsAccessorListThatSpansLines`, `set; }`
- The chain starts on a type header written on one line, so the brace stays:
  - `RH3202…AnalyzerTests.FixLeavesTheMembersOnTheLinesOfAMethodOfATypeWrittenOnOneLine`
  - `RH3202…ChainedMemberTests.VerifySpecificationExampleOfAChainThatStartsOnTheHeaderOfATypeWrittenOnOneLine`
  - `…FixLeavesAMethodWhoseChainStartsOnTheConstraintClauseOfTheContainingType`
  - `RH5417…AnalyzerTests.FixLeavesTheMembersOnTheLinesOfAMemberOfATypeWrittenOnOneLine`
  - `…FixLeavesTheMemberInFrontOnTheLineOfAMemberOfATypeWrittenOnOneLine`
- The brace already starts a line behind a comment, so it does not share the member's line: `RH5412…VerifyBlockCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode`, `/* x */ }` on the line behind `// note`.
- The changed node owns the brace itself, or the brace belongs to an unchanged nested type: `RH5404…VerifyNestedTypeAndItsContainerOnOneClosingLineAreBothReportedAndFixed`, intermediate `int _a; }` of type `I`. `RH5404…VerifySpecificationExampleOfAMultiLineTypeKeepsTheCodeOfItsMembers` is the same case.
- An expression context, not a member list:
  - `RH5111…VerifyFixOfDeclaratorInLambdaOfObjectInitializerLeavesTheMemberAssignmentAsWritten`
  - `RH5111…VerifyFixAlignsTheBlockOfAnAnonymousMethodInAnObjectInitializerUnderDelegate`
  - `RH5417…SignatureTests.VerifySpecificationExampleOfAConstructorInitializerIsKept`, `return  1; })`
- An enum on the keep side: `RH5111…LaterLineTests.VerifyEnumMemberBehindTheOpeningBraceStaysOnItsLineAndKeepsTheWrappedOperatorUnderTheValue`.
- A field declarator on the keep side: `RH5111…FixKeepsTheClosingBraceOfTheTypeBehindAFieldsDeclarator`.
- The tests that `05` added for this run.

**Full run.** The full analyzer run agrees: no test other than the updated one failed on 5e04e7f/edd0964. `06-implementer.md` reports the same.

### Not covered, and why

_None beyond `05-test-implementer.md`._

### Follow-up candidates

_None._

## Whole run

- `scripts/format.sh` on the changed test file: formatted 0 of 1 file(s).
- `scripts/test.sh --configuration Debug --project analyzer` (full): `Passed! - Failed: 0, Passed: 16581, Total: 16581`. There are no failures to report. My first attempt was stopped by my own 10-minute background limit, before any test ran, and was restarted. The completed run is the one quoted here.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 302, Total: 302`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyContainingClosingBraceBehindABlockCommentOnItsLineKeepsTheFixAndGetsALineOfItsOwn"
scripts/test.sh --project analyzer
```
