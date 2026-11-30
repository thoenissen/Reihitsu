Role: skeptic
Commit: 855f9e8
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's *Proposed Solution* was an `agent-filed` proposal: judge each lambda on its own and report it on the lambda. Maintainer answer 1A replaced it, so I did not treat it as the target. The verdict is `output question` for one reason only: decision row 6 of `00-lead.md` (one judgment per variable or per declaration) is still open. Otherwise the change should proceed as the spec diff in 769874b states it, with one internal wording amendment (see *Internal choices*).

## Premise

The premise is real. A caller reaches it: the analyzer itself, run by the compiler on any user source, in the IDE or in a build with the package. No code fix or formatter path is involved.

- **Code.** `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer.OnCompilationStart` registers only on `MemberBodyUtilities.MemberKinds`. That list has no `FieldDeclaration` and no `EventFieldDeclaration`. `MemberBodyUtilities.TryGetBody` returns `(null, property.ExpressionBody, …)` for a property, so for a property with an accessor list and an initializer it returns `false`. As a result, no field, event-field, or property initializer is walked today.
- **Run.** The real analyzer was run from the spec author's scratch runner: `dotnet run run.cs -- <fixture> 1` from `/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/runner/`, with the limit set to 1. Each fixture below printed only `done`, which means nothing was reported today. The fixtures are under `/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/skeptic/fx/`, and all of them compile (`scripts/compile-fixture.sh`: 6 compiled).
- **Spec author's runs.** The spec author's fixtures (`fx2/`) showed the same thing for every RH2009-007 example (see `02-spec-author.md`).
- **Not a regression.** The issue does not claim one. RH2009-005 used to exclude initializer lambdas by decision, and the rule's first change doc left the question open as a follow-up.

The issue's severity claim holds in its narrow form: complex code behind `=` escapes every complexity limit. It is not a defect against an unchanged requirement. It is a behavior change that the maintainer decided (answers 1A and 2A).

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

## Breaking inputs

**Failure classes that reach the change.** FC-027 and FC-016 (other enclosing scopes and sibling parents), FC-024 (explicit interface implementations, `partial`, static interface members), FC-023 (verbatim identifiers), FC-026 (re-resolving the wrong token among several identifiers), and FC-003 (both sides of every boundary). The other classes concern code fixes, the formatter, trivia edits, or the unsupported-shape precheck, so they cannot reach an analyzer that has no fix.

**Matrix: Parents of the handled node.** The handled node is the value of an `EqualsValueClauseSyntax`. Its parent kinds come from the Roslyn hierarchy, not from the issue. An `EqualsValueClauseSyntax` stands under one of these:
- a `VariableDeclaratorSyntax`, whose `VariableDeclarationSyntax` stands under a `FieldDeclarationSyntax`, `EventFieldDeclarationSyntax`, `LocalDeclarationStatementSyntax`, `ForStatementSyntax`, `UsingStatementSyntax`, or `FixedStatementSyntax`;
- a `PropertyDeclarationSyntax`;
- a `ParameterSyntax` (a default value);
- an `EnumMemberDeclarationSyntax`.

| Parent | Required | Existing test |
|---|---|---|
| Field initializer, `static readonly`, lambda at the top | judged, reported on the variable | `LambdaInFieldInitializerIsNotJudged` pins today's opposite; update it, don't add a test |
| Field initializer, anonymous method (`delegate { … }`) | judged | `LambdaOutsideEveryJudgedBodyIsNotJudged` (`_other`) pins today's opposite; update it |
| Property initializer `{ get; } = …` | judged, reported on the property identifier | same test (`Factory`); update it |
| Event field initializer | judged, reported on the variable | same test (`Changed`); update it |
| `const` field, no lambda | judged (RH2009-007 example `Mode`) | none found |
| Initializer without a lambda, no nesting (`_start`) | not reported (RH2009-004) | none found |
| Local declaration inside a judged body (`var f = x => { … };` in a method) | counts toward the method only, with no second diagnostic on `f` | `OnlyAnInvocationOfTheMemberItselfIsRecursion` (DataRow `System.Func<int> f = () => M(n - 1);`) has a local declaration with a lambda, but its lambda is flat; a local declaration whose lambda nests, with no diagnostic on `f`: none found |
| Local declaration in top-level statements | not judged (RH2009-005, 2A) | `LocalFunctionInTopLevelStatementsIsJudged` pins that top-level `if`s are unjudged; a top-level `var f = x => { nested }`: none found |
| `for`, `using`, or `fixed` declaration | part of the enclosing body; no separate judgment | covered by the body tests; a declarator in a `for` initializer cannot be confused with a field |
| Parameter default value | not judged | `ConstructorInitializerParameterDefaultsAndAttributeArgumentsAreNotPartOfTheBody` |
| Enum member value | not judged (non-goal) | none found. Unchanged output, so the test implementer's call |
| Constructor initializer `: base(lambda)` | not judged (2A) | `LambdaOutsideEveryJudgedBodyIsNotJudged` (`C()`): keep this part |
| Primary-constructor base-type arguments | not judged (2A) | none found (new RH2009-005 example) |

Nesting axis:
- the lambda at the top of the initializer (`Score`);
- the lambda nested in another node of the initializer, such as an object or collection initializer (`Handlers`), an argument, or a `?:` branch;
- a lambda inside a lambda, two levels deeper (`LambdaInsideLambdaAddsAnotherLevel` pins this for methods only).

Form axis: one line (`Mode`) or several lines (`Score`). The analyzer does not depend on layout, so the spec examples already cover both cells.

**Further candidates, from the member kinds that can hold an initializer.** All compile and are not reported today. I predicted the "after" values from RH2009-003 and checked them by running today's analyzer on the same code written as expression-bodied properties (`/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/skeptic/eq/eq.cs`, limit 1). Output: `RH2009 4,26 'F' … 5 …`, `RH2009 11,23 'A' … 5 …`, `RH2009 6,15 'P' … 3 …`, with `B` not reported.

1. **Explicit interface implementation property with an initializer (FC-024).** This compiles:
   ```csharp
   interface I { int P { get; } }
   class C : I { int I.P { get; } = true ? (false ? 1 : 2) : 0; }
   ```
   After: reported on `P` (the identifier, not `I.`), with 3. Existing test: none found (`783` covers an explicit method and accessor only).
2. **Partial property, initializer on the implementing part (FC-024).** This compiles:
   ```csharp
   partial class C
   {
       public partial int P { get; }

       public partial int P { get => field; } = true ? (false ? 1 : 2) : 0;
   }
   ```
   After: one diagnostic, on the `P` of the declaration that holds the initializer, with 3. Existing test: none found (`PartialPropertyIsJudgedByItsImplementingPart` has no initializer).
3. **Static interface members.** This compiles:
   ```csharp
   interface I
   {
       static Func<int, int> F = value => value > 0 ? (value > 1 ? 2 : 1) : 0;

       static int P { get; } = true ? (false ? 1 : 2) : 0;

       static event Action E = () => { };
   }
   ```
   After: `F` 5, `P` 3, and `E` not reported. Existing test: none found.
4. **Struct field and record property initializers.** This compiles:
   ```csharp
   struct S { public S() { } private Func<int, int> _f = value => value > 0 ? (value > 1 ? 2 : 1) : 0; }
   record R(int X) { public int X { get; init; } = X > 0 ? (X > 1 ? 2 : 1) : 0; }
   ```
   After: `_f` 5 and `X` 3. Existing test: `MembersOfStructAndRecordAreJudged` covers bodies only, so none found for initializers.
5. **Both sides of the 2A boundary in one primary-constructor class.** This compiles:
   ```csharp
   class D(int start) : B(value => value > start ? (value > 1 ? 2 : 1) : 0)
   {
       private readonly int _first = start > 0 ? (start > 1 ? 2 : 1) : 0;
   }
   ```
   After: the base-type lambda is not judged, and `_first` is reported with 3. Existing test: none found.
6. **Several variables, with the location on the right identifier (FC-026, FC-003).** A declaration with three variables where only the middle one exceeds the limit, for example `A = 0, B = <nested lambda>, C = 0`, is reported only on `B`. The event-field form `event Action<int> A = value => { if … { if … } }, B = value => { };` compiles and is reported on `A` only, with 5. Existing test: none found. The RH2009-007 example `Clamp`/`Sign` covers two variables with the first one reported. This depends on the open output question below.
7. **Verbatim identifier on a field (FC-023).** For example `private static readonly Func<int, int> @event = …`, reported on the whole token `@event`. Existing test: `VerbatimIdentifierIsReportedOnTheWholeToken` covers methods only. This is a cheap cell.
8. **Conditional directive inside an initializer lambda (SHARED-DIAG-008).** When the only nested `if` stands in an inactive `#if` group, the field is not reported; when the group is active, it is. Existing test: `NestingInExcludedCodeDoesNotMakeTheMemberReportable` and `ExcludedCodeCountsAsAbsent` cover methods only, so none found for an initializer.
9. **A property with an initializer and accessor bodies.** Two diagnostics (RH2009-007 example `Level`). Existing test: none found.
10. **No recursion through the delegate the member holds.** RH2009-007 example `Factorial`, at limit 5 and at limit 4. Existing test: none found.

**Existing tests whose expected values flip.** Following `coverage-first.md`, these are updated, not duplicated. All three flips are covered by answer 1A.
- `LambdaInFieldInitializerIsNotJudged`: `Compute` becomes reported, with 5 at limit 1.
- `LambdaOutsideEveryJudgedBodyIsNotJudged`: `Factory`, `_other`, and `Changed` become reported (each 5 at limit 1, by the same structure as `Compute`). `C()` stays unreported.
- `LocalFunctionInsideFieldInitializerLambdaIsJudged`: besides `Local` (3), `Compute` is now reported too. Its lambda scores `if` 2 + `if` 3 = 5 at limit 1, with nesting, and `Local` is left out.

**RH2008 must stay.** `RH2008…Tests.LambdaInFieldInitializerIsNotJudged` (line 1485) already pins that the length rule does not judge an initializer.

**Self-hosting.** `Release.ruleset` sets RH2009 to `Error` for the repository's own build. I scanned every `.cs` file under `src/` and `tests/` for a field, event-field, or property initializer that holds an `if`, a loop, a `catch`, a `switch`, a switch expression, or a `?:`. The scan was a throwaway Roslyn scan, `/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/skeptic/scan/scan.cs`, and I validated it on the spec author's `fx2/` fixtures, where it found all 11 initializers. It found none under `src/` or `tests/`. So the change adds no diagnostic to the repository's own code, and neither the Release build nor the self-hosting scan is affected.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer`: which members are judged, and the location | must change |
| `CognitiveComplexityWalker`: the scoring of RH2009-003 to RH2009-005 | must stay. The initializer is scored like an expression body, and the equivalence runs show that today's walker already gives every expected score |
| `MemberBodyUtilities` (shared with RH2008) and RH2008's output | RH2008's output must stay. Pinned by RH2008 `LambdaInFieldInitializerIsNotJudged` |
| Diagnostic message and title resources, package README row | must stay. Answer 1A kept the existing message, and the title "Methods should not exceed the complexity limit." is unchanged |
| Code fix / Fix All | not involved. RH2009 has no code fix (non-goal) |
| Formatter, CLI | not involved. RH2009 is not a layout or order rule, so SHARED-DIAG-010, FC-013, and FC-014 do not apply |
| `Reihitsu.Core` | not involved |
| `documentation/rules/RH2009.md`, `documentation/cognitive-complexity.md` | changed in 769874b. The per-variable sentence in `cognitive-complexity.md` depends on the open question |
| Tests | three existing tests flip (above), plus new tests for RH2009-007 and the candidates above |

## Refuse option

- **Refuse (leave initializers unjudged, today's output).** It costs zero production lines. Maintainer answer 1A rejected it, so it is not open. The class of complex initializer lambdas is uncommon but not rare in the policy's sense: people write it, and no other Reihitsu rule reports it.
- **The requested change.** It adds registrations for field and event-field declarations, plus a property-initializer path, to an existing analyzer. I see no new type and no new mechanism. The walker is reused unchanged, as the equivalence runs show.
- **Withholding a fix.** Not applicable, because the rule has no fix.
- **Declaring a shape unsupported.** Not an option. It refuses files in the formatter precheck. This change is an analyzer judgment that costs no formatter special case and refuses nothing.
- **Narrower option: judge only initializers that hold a lambda.** Answer 1A rejected it ("an initializer without a lambda is judged too").
- **Existing helper.** `MemberBodyUtilities` is the shared owner of the member set that RH2008 and RH2009 judge. Nothing in `src/Reihitsu.Core` decides "the initializer of a field, event, or property". The analyzer needs no new guard, so there is no Core helper to reuse.
- **Other simpler options.** _None._

## Output questions

This is decision row 6 of `00-lead.md`, written in the maintainer's format. My view is that answer 1A already covers it: C# declares one field per variable, and 1A puts the diagnostic "on the member's name". But the two readings give different output, so I do not pick one.

**1 · RH2009 · Methods should not exceed the complexity limit — one declaration with two fields**

Input (no `reihitsu.json`, so the limit is 15). Each lambda nests three `if` statements and scores 9 (2 + 3 + 4):
```csharp
using System;

class C
{
    private static readonly Func<int, int> Up = value =>
                                           {
                                               if (value > 0)
                                               {
                                                   if (value > 1)
                                                   {
                                                       if (value > 2)
                                                       {
                                                           return 3;
                                                       }
                                                   }
                                               }

                                               return 0;
                                           },
                                           Down = value =>
                                           {
                                               if (value < 0)
                                               {
                                                   if (value < -1)
                                                   {
                                                       if (value < -2)
                                                       {
                                                           return -3;
                                                       }
                                                   }
                                               }

                                               return 0;
                                           };
}
```

Before (`main`): not reported.

After, A (recommended): each field is judged on its own. `Up` has 9 and `Down` has 9, so neither is reported. This is the output the same code gets today when written as two expression-bodied properties.

After, B: the declaration is judged as one. The two scores are summed to 18 and reported once, on the first field:
```csharp
private static readonly Func<int, int> {|RH2009:Up|} = value =>
```
"This member has a cognitive complexity of 18, which exceeds the limit of 15."

Both sides of the boundary:
- One field with both lambdas, the `Handlers` dictionary of RH2009-007, is reported with 18 under A and under B.
- Two separate declarations, `… Up = …;` and `… Down = …;`, are not reported under A or under B.

Why A: each variable is its own field, with its own name and its own initializer, and the diagnostic needs one name to stand on.

## Internal choices

- **Amend RH2009-002 (spec wording only, no visible output).** RH2009-002 still says the analyzer "MUST NOT judge those that RH2008-004 leaves out" and "A property or indexer with an accessor list is not judged itself". RH2008-004 leaves out an accessor list without bodies (`{ get; }`). So both sentences literally forbid what RH2009-007 requires for `public Func<int, int> Next { get; } = …` and for `Level`. The added sentence "RH2009-007 adds the fields, properties, and events with an initializer" reads as an exception only if the reader infers it. I recommend that the spec author make the exception explicit in both sentences, for example "…is not judged itself by its accessor list (RH2009-007 judges its initializer)". The lead decides. If the wording stays as it is, the spec checker has a contradiction to resolve later.
- **Wording outside the change.** RH0001's `Why` (line 144) says RH2009 compares "the cognitive complexity of a member's body". After this change that is loose, because an initializer is not a body. It is not wrong enough to change in this run, and I recommend leaving it.
- **The rule title.** "Methods should not exceed the complexity limit." now also covers fields. Answer 1A kept the existing message, and renaming a rule is out of scope, so I recommend no change and no question.

## Issue goals

The issue is `agent-filed`.
- **Proposed Solution:** "judge a lambda on its own, report at the lambda". Dropped. Answer 1A replaced it: the member is judged and reported on its name. This changes visible output, and the maintainer already decided it.
- **Title scope:** "lambdas outside every judged member". Narrowed to field, property, and event initializers. Answer 2A keeps constructor initializers, primary-constructor base-type arguments, and top-level statements unjudged. The issue's *Motivation* names only initializers, so its purpose is met. `Closes #1916` fits.
- **The issue's output-question "After A" (report on `value =>`).** Superseded by 1A.
- The issue has no "Done when" items.

## Architecture findings

_None._ After the change, RH2009 deliberately judges more than RH2008, and RH2009-002's `Why` records this. It is not two owners of one decision: `MemberBodyUtilities` stays the owner of the shared member set, and the extra initializers are RH2009's alone.

## Follow-up candidates

_None_ beyond the Playground visualizer already recorded in `00-lead.md`.
