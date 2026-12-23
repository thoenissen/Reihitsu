Role: implementer
Commit: b0205dc
Verdict: #1158: test disputed (one formatter test; every other test passes); #1843: tests pass

The prompt and the handovers carried no suspected cause and no hoped-for verdict. The analyzer registers for every `ParameterListSyntax` as decision 3 of `00-lead.md` states.

## thoenissen/Reihitsu#1158

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5108ParameterListMustFollowDeclarationAnalyzer.cs` | One handler, `OnParameterList`, for `SyntaxKind.ParameterList` replaces the eight handlers per owner kind. The check itself (empty list, line comparison, `SHARED-JOIN-001` guard, location) is unchanged. | RH5108-001, RH5108-002 |

The code fix is unchanged: it finds the list from the reported token (RH5108-003 to RH5108-005).

### Policy owners

- Which lists are checked: `rg -n "SyntaxKind.ParameterList\b|ParameterListParentPolicy" src -g '*.cs'` finds the same registration in RH5105, RH5106, RH5107, and RH5109. `ParameterListParentPolicy` is read by RH5105 and RH5106 only; RH5108 needs no owner list.
- Which trivia keeps a gap unreported: `rg -n "WouldJoinAcrossUnjoinableTrivia" src -g '*.cs'`; the owner is `SyntaxTriviaUtilities` in `Reihitsu.Core`, which RH5108 goes on calling.

### Deleted special cases

_N/A._

### Disputed tests or scope

**Disputed test:** `VerifyFormatterFixesTheListOfALambdaAnAnonymousMethodAndAnExtensionBlock` in `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5108ParameterListMustFollowDeclarationFormatterTests.cs`. Its diagnostics are now reported as expected; it fails on the comparison of the formatted text. The expected text differs from what the formatter writes in three places, none of them in the layout of a parameter list's parameters, and the formatter specs decide each against the test:

| The test expects | The formatter writes | Requirement |
|---|---|---|
| a blank line between the three instance fields | no blank line | FMT-BLANK-022 |
| `delegate (int x)` | `delegate(int x)` | FMT-SPACE-043 |
| `public int Twice() => value * 2;` | a block body with `return value * 2;` | FMT-STRUCT-004 |

This change edits no formatter code. On the unchanged analyzer the test stopped at the missing diagnostics, so the text was never compared. `04-test-implementer.md` says that `scripts/format.sh` gave the same document for input and expected text; that holds, but it does not show that the expected text is itself formatted, and it is not.

`scripts/format.sh` on the test's input without markup gives:

```csharp
using System;

internal class C
{
    private readonly Func<int, int> _lambda = (int x) => x;
    private readonly Func<int, int, int> _wrapped = (int x,
                                                     int y) => x + y;
    private readonly Func<int, int> _method = delegate(int x)
                                              {
                                                  return x;
                                              };
}

internal static class E
{
    extension(int value)
    {
        public int Twice()
        {
            return value * 2;
        }
    }
}
```

The parameter lists are the ones the test expects. With this text as `fixedData` the test should pass; that was not run, as the test is not mine to change.

**Adjacent-fix candidate:** RH5108 reports a diagnostic without a location when the first parameter is empty, in code that does not compile: `void N(⏎, int b)`. `Parameters[0].GetFirstToken()` returns no token, so the location is `Location.None`. This happened for a method before this change; it now also happens for the lists that became checked: observed for `extension(⏎, int b)`, `delegate (⏎, int b) { }`, and `(⏎, int b) => b`; not for `class P(⏎, int b)`. An analyzer in an IDE reaches it while someone types. Size: one condition in `OnParameterList` and one test. No user code is damaged (no fix is offered in such a document, RH5108-005); no corpus hit. RH5108-001 and RH5108-002 do not name the case, so I did not add the condition.

### Architecture findings

_None._

### Follow-up candidates

_None_ besides the adjacent-fix candidate above.

## thoenissen/Reihitsu#1843

### Changes

The same change; it covers the primary constructors of classes and structs.

### Policy owners

As for thoenissen/Reihitsu#1158.

### Deleted special cases

_N/A._

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 5 insertions(+), 108 deletions(-). No new type.

### Tests run

| Command | Result |
|---|---|
| `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5108"`, before the change | 31 failed, 73 passed, as `04-test-implementer.md` states, all for missing diagnostics |
| the same for RH5105 to RH5109, after the change | 1 failed (the disputed test), 493 passed |
| `scripts/test.sh --configuration Debug --project architecture` | 367 passed, before this handover was written |
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"` (the branch changes the rule page) | 16 passed |

The empty first parameter was observed with a temporary test, which is deleted and not part of the commit.
