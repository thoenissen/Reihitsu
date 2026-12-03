Role: test implementer
Commit: 28e406e
Verdict: tests written

Follow-up to `00-lead.md` decision 18. The prompt carried a verdict: the lead's decision that the test is wrong. I checked it against the spec rather than adopting it. FMT-STRUCT-017 (`sdd/specs/formatter/structural-transforms.md`, unchanged in this run) requires the formatter to turn an empty class body into a semicolon. So the round-21 fixture, which expects an empty braced class to stay as written, contradicts an unchanged requirement. The decision holds.

## Existing tests changed

- F `VerifyFormattedClassBehindTheLastLineOfAMultiLineCommentIsNotReported` (`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests.cs`): the nested class now has a member, `private T _value;`, so FMT-STRUCT-017 does not apply. The header, the comment, and the clause layout are unchanged, so the test still checks what it was written for: the formatter keeps a class whose header follows the last line of a multi-line comment owned by the field in front, and the analyzer does not report it. Only the doc comment's first sentence changed, to add "with a member".

## Same-flaw check on the run's other new RH5110 formatter tests

I read `git diff origin/main -- <F>`. None of the other new tests gives the formatter an empty type to rewrite:
- The extension-block tests (`VerifyFormatterFixesExtensionBlockViolation`, `VerifyFormatted…ExtensionBlock…`, `VerifyFormatterOutputOfAnExtensionBlock…`) all have a member. FMT-STRUCT-017 does not cover extension blocks in any case.
- The method and local-function tests (`VerifyFormattedMethod…`, `VerifyFormatterOutputOfALocalFunction…` ×3) have empty bodies, but those are method bodies, not type bodies, so FMT-STRUCT-017 does not apply. All of these pass.

The analyzer test class does not run the formatter, so it cannot have this flaw.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| F `VerifyFormattedClassBehindTheLastLineOfAMultiLineCommentIsNotReported` (corrected) | RH5110-006 | `VerifyFormatter(source)`, LF/CRLF, second pass | pass |

I checked that it fails for the right reason. The corrected test fails on f1ce545, before implementer 24's analyzer change, with `expected "0" actual "1"`: the analyzer still reported the declaration there. It passes on this head.

## Scenarios (bug fix)
_Not a bug-fix reproduction._

## Not covered, and why

No new test for the semicolon form of the empty class (`… where T : class;`). Its layout belongs to FMT-STRUCT-017 and its existing tests, not to RH5110-006. Adding it would pin formatter output that this run does not change.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
```

Result on this head (Debug): `Passed: 189, Failed: 0, Total: 189`.

## Follow-up candidates

_None._
