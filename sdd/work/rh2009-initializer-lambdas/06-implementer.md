Role: implementer
Commit: 48572e2
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

On 48572e2 the RH2009 filter gave 22 failures, as `05-test-implementer.md` says (`Mismatch between number of diagnostics returned`). After the change, all 210 pass.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Design/RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer.cs` | New syntax-node action `OnInitializer` on `VariableDeclarator` and `PropertyDeclaration`. The new private static `TryGetInitializer` picks the initializer and identifier of: a variable whose declaration belongs to a `FieldDeclarationSyntax` or `EventFieldDeclarationSyntax` (one judgment per variable), or a property with an initializer. Locals and `for`/`using`/`fixed` declarators are excluded because their grandparent is not a field or event declaration. Enum members are excluded because they are not declarators. The value behind `=` goes to the existing `CognitiveComplexityWalker.Compute` with `member: null`, so no recursion is counted. The compare-and-report code is moved out of `OnMember` into a shared private `Judge`, so both paths use the same RH2009-004 check (`hasNestedStructure`), the same limit check, and the same location. The XML summaries of `OnMember`, `Judge`, `OnInitializer`, and `TryGetInitializer` describe the new code. | RH2009-002, RH2009-005, RH2009-006, RH2009-007 |

A property with both an accessor list and an initializer is judged twice. `OnInitializer` judges its initializer. `OnMember` returns early for the property itself, because `TryGetBody` gives it no body, and judges each accessor through the accessor kinds. The two complexities are not summed (`Level` and `get`).

## Policy owners
- Which bodies are judged and their name token: `rg -n "MemberBodyUtilities" src` finds one owner, `src/Reihitsu.Analyzer/Core/MemberBodyUtilities.cs`, used by RH2008 and RH2009. It is reused unchanged for the body path.
- Scoring: `rg -n "CognitiveComplexityWalker" src` finds one owner, `src/Reihitsu.Analyzer/Core/CognitiveComplexityWalker.cs`, reused unchanged. The initializer value is passed to it as the body.
- Which initializers count as a member's: `rg -n "FieldDeclarationSyntax or EventFieldDeclarationSyntax|EqualsValueClauseSyntax" src/Reihitsu.Analyzer` finds no existing owner. The other matches (RH1001, RH3002, RH3003, RH5042, RH5111, RH6023) are layout or semantic checks of `=` clauses, not member selection.

## Production diff size
`git diff --shortstat -- src`: 1 file changed, 57 insertions(+), 8 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors. The first build raised RH7103 (static after instance) on `TryGetInitializer`, so I moved the helper before the instance methods.
- `scripts/format.sh` on the analyzer file: formatted 0 of 1.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH2009MethodsShouldNotExceedTheComplexityLimit"`: Passed, Failed 0, Passed 210.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed, Failed 0, Passed 12908.
- `scripts/test.sh --configuration Debug --project architecture`: Passed, Failed 0, Passed 281.

## Disputed tests or scope
- Scope note, no action taken. The XML summary of `MemberBodyUtilities` calls it "the one owner of which members the rules that judge a member's body judge". RH2009-007's initializer selection lives in a private helper of the RH2009 analyzer, because RH2008 does not judge initializers and is RH2009's only other consumer. One alternative is to move `TryGetInitializer` into `MemberBodyUtilities`, which would make it a shared helper with one consumer. The other is to keep it where it is. Lead's decision. No test depends on the choice.

## Architecture findings
_None._

## Follow-up candidates
_None._
