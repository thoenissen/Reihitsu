Role: test implementer
Commit: 34b2b6d; the tests are in the commit that holds this file
Verdict: #1158: reproduced (empty first parameter), tests written; #1843: reproduced (empty first parameter), tests written

Follow-up on decisions 4 and 5 of `00-lead.md`. `A` is `tests/Reihitsu.Analyzer.Test/Formatting/RH5108ParameterListMustFollowDeclarationAnalyzerTests.cs`, `F` is `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5108ParameterListMustFollowDeclarationFormatterTests.cs`. No production code was touched, and no intended fix was used.

## thoenissen/Reihitsu#1158

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| F `VerifyFormatterFixesTheListOfALambdaAnAnonymousMethodAndAnExtensionBlock` (corrected) | FC-013, no tag | `VerifyFormatter` | passes |
| A `ListWithAnEmptyFirstParameterIsNotReportedForEveryKindOfList` (new, 7 rows, each LF and CRLF; also #1843) | SHARED-DIAG-007, RH5108-002; FC-003, FC-019 | `Verify` | 6 rows fail; the row "behind a comment" passes |
| A `ListWithASkippedTokenInPlaceOfTheFirstParameterIsNotReported` (new, LF and CRLF) | SHARED-DIAG-007, RH5108-002 | `Verify` | fails |
| A `IncompleteFirstParameterWithATokenIsReportedForEveryKindOfList` (new, 3 rows, each LF and CRLF; also #1843) | RH5108-001, RH5108-002; FC-003 | `Verify` | passes |

The corrected expected text, derived from the requirements and changed in these three places only; the input is unchanged:

- FMT-BLANK-022: the three instance fields are one group without comments, so no blank line stays between them.
- FMT-SPACE-043: the list of an anonymous method has no space in front of it, `delegate(int x)`.
- FMT-STRUCT-004: the expression-bodied `Twice` gets a block body with `return value * 2;`.

The two "every kind of list" tests write one list into a document with 17 owners: method, constructor, local function, operator, conversion operator, delegate, record, record struct, class, struct, interface, union, extension block, anonymous method, and a lambda in a local declaration, a field, and an argument. The first one asserts that all 17 lists parse with an empty first parameter, so it cannot pass because the parser dropped a list.

### Scenarios (bug fix)

Observed with a temporary test, now deleted, that ran the analyzer on each owner alone (LF); the committed tests confirm it for the 17 owners together, under LF and CRLF.

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `(, int b)` and `(,⏎int b)`, each of the 17 owners | LF, CRLF | analyzer | reproduced | one RH5108 without a location per list; expected none. The comma is on the line of the `(`, so this is reported although nothing starts below it |
| `(⏎, int b)`, `(⏎,⏎int b)`, `(⏎,)`, each owner | LF, CRLF | analyzer | reproduced | the same |
| `(⏎#pragma …⏎, int b)`, each owner | LF, CRLF | analyzer | reproduced | the same |
| `( // c⏎, int b)`, each owner | LF, CRLF | analyzer | not reproduced | none, as expected |
| `(⏎5, int b)`, where the parser skips `5` | LF, CRLF | analyzer | reproduced for a method, a constructor, both operators, a delegate, and every type and extension list | the same; for a local function, an anonymous method, and a lambda the parser gives no such list |
| Any of these with the `(` on the first line of the document | LF | analyzer | not reproduced | none. This is why `05-implementer.md` saw nothing for `class P(⏎, int b)`: a class is affected as every other owner |
| A finalizer | LF | analyzer | not reproduced | its list is always empty |
| `(⏎int, int b)`, `(⏎ref, int b)`, `(⏎[A], int b)`, each owner | LF, CRLF | analyzer | already correct | reported on `int`, `ref`, `[` |

### Not covered, and why

- F `VerifyFormatterFixesViolation` and F `VerifyFormatterFixesThePrimaryConstructorListOfAClassAndAStruct` do not have the weakness of the corrected test: both pass on this head, which compares their expected text with the formatter's output. The expression-bodied properties in the second stay as written (FMT-STRUCT-008).
- The `(` on the first line of the document: such a list is not reported today, and has to stay so; it differs only in the line number of the `(`.
- `(⏎= 1, int b)`: mostly empty like the skipped token, which has a test. For a union and an extension block the parameter holds the `=` and is reported there, which RH5108-002 allows.
- The code fix: no diagnostic is expected, so nothing can be fixed; that no fix is offered in a document with a syntax error is pinned by the RH5108-005 tests.
- The formatter: it leaves a document with a syntax error unchanged (RH5108-005, *Why*).

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1843

### Tests

The tests marked "also #1843" above hold `class P` and `struct S`. F `VerifyFormatterFixesThePrimaryConstructorListOfAClassAndAStruct` was checked and is unchanged.

### Scenarios (bug fix)

As for thoenissen/Reihitsu#1158: classes and structs are affected in the same placements.

### Not covered, and why

As for thoenissen/Reihitsu#1158.

### Follow-up candidates

_None._

## Whole run

- RH5108 classes on this head: 116 cases, 108 pass, 8 fail. The 8 are the 6 rows and the 2 line endings named above, all for the diagnostics without a location (`expected "0" actual "17"`, and `actual "1"` for the skipped token). The build reports no warning in the two files.
- `scripts/test.sh --project architecture`: 367 passed, before this handover was written.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5108"
scripts/test.sh --project architecture
```
