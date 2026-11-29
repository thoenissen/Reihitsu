Role: skeptic
Commit: 8f9896ae7e4a56343a36e7db61be96bf2e2e04e2
Verdict: #1603: proceed narrower; #877: proceed narrower

My prompt carried no intended fix or suspected cause. `00-lead.md` restates the solutions the issues propose ("moves RH3002's private generic-name scan onto the shared check", "backed or replaced by an exact re-parse check"). Both issues are `agent-filed`, so I treated those solutions as proposals and checked them. The triage comments on both issues carry the agent footer, so they are not maintainer clarifications.

Tooling used for every measurement below: `scripts/apply-fix.sh`, `scripts/compile-fixture.sh`, `scripts/format.sh`, and one throwaway file-based probe outside the repository (`<scratchpad>/probe/probe.cs`, referencing `src/Reihitsu.Analyzer/Reihitsu.Analyzer.csproj`, run with `dotnet run -c Release`). The probe:

- runs `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer` through `CompilationWithAnalyzers`;
- checks each reported pair with `RewriteParseUtilities.ParsesAsWritten(root, root.ReplaceNode(p, p.Expression padded with one space on each side))`. The padding keeps tokens from merging, so the check tests the analyzer's decision and not the fix's spacing;
- checks the set of pairs reported in one document with `ParsesAsWritten(root, root.ReplaceNodes(all reported, …))`, which models Fix All.

The probe was only used to measure, and the repository holds none of it.

## thoenissen/Reihitsu#1603

### Premise

The issue makes three claims.

**(a) "Two owners of one decision can diverge": real, but the remedy the issue names is too wide.** The RH3002 analyzer decides "would removing this pair make the parser read the code differently" (RH3002-004) with hand-written models of Roslyn's lookaheads. These are `WouldLeaveCast`, `WouldStartDeclaration`/`OpensDeclarationPosition`, `WouldStartMemberInitializer`, and in `src/Reihitsu.Analyzer/Rules/Clarity/RH3002TypeArgumentListUtilities.cs` `WouldDetachTypeArgumentList`, `WouldJoinTypeArgumentListAcrossArguments`, `GetDeclarationEnd`, `ScanType`/`ScanName`/`ScanTypeArgumentList`. `RewriteParseUtilities.ParsesAsWritten` asks the parser for the same answer. The private code is a model of what the parser computes (FC-044), not a copy of `ParsesAsWritten` (FC-015). The issue still points at files that have since moved: the scanner now lives in `RH3002TypeArgumentListUtilities.cs`, not in the analyzer class.

A differential sweep shows the model and the parser disagreeing on **valid code**. The fix then writes code that does not compile:

```
scripts/apply-fix.sh RH3002 <dir>
```

`ForAwait.cs` (compiles; `scripts/compile-fixture.sh` prints `compiles`):

```csharp
using System.Threading.Tasks;

public class Test
{
    public async Task Run(Task task)
    {
        for (await (task); ; )
        {
            break;
        }
    }
}
```

Observed, under LF and CRLF: `== ForAwait.cs [LF] == invalid-result (1 iteration(s))`, with the diff `-        for (await (task); ; )` / `+        for (await task; ; )`. Compiling the result gives `error CS0246: The type or namespace name 'await' could not be found`, `error CS4003: 'await' cannot be used as an identifier within an async method or lambda expression`, and `error CS0136: A local or parameter named 'task' cannot be declared in this scope …`. In the first `for` initializer, the parser reads `await task` as a declaration. The same holds with a field operand (`for (await (_task); ; )` with `private Task _task;`).

This breaks three requirements:

- RH3002-004: the parser reads a local declaration once the pair is gone;
- SHARED-DIAG-011: the change cannot be written at that position;
- SHARED-FIX-003: the fix result has a compile error the code did not have.

**(b) "`WouldMergeIntoOneToken` overlaps `ParsesAsWritten`": the overlap is real, but neither subsumes the other.** `TokenSeparationUtilities.WouldMergeIntoOneToken` decides what to write: whether the fix (and `ExpressionBodyToBlockConverter`, `LineBreakTriviaUtilities` in the formatter) must insert a space. `ParsesAsWritten` only checks a finished rewrite and cannot say where a space belongs. `WouldMergeIntoOneToken` is lexer-exact and cannot see parser readings such as a cast, a declaration, or a generic name. Its doc comment already states its scope ("Pairs the parser rather than the lexer composes, such as `>` + `>`, are not covered"). For RH3002 the uncovered pairs would need reported content ending in `>` in front of `>>=`/`>>>=`. Content ending in `>` is a generic name, which cannot be assigned, so I found no member that compiles. I did not run that member.

**(c) "`HaveSameTokensAndStructure` is recursive without a depth guard": real, and it kills the process.** Roslyn builds a left-nested binary chain and an `else if` chain without recursion. `HaveSameTokensAndStructure` recurses once per syntax level of the compared member.

Fixture generator, as used. Each fixture is in its own directory:

```bash
python3 -c "
n=20000
terms=' + '.join(['a']*n)
print('''class C
{
    int M(int a, bool b)
    {
        var s = %s;

        if (!b)
        {
            return s;
        }

        return 0;
    }
}''' % terms)" > Deep20000.cs
scripts/apply-fix.sh RH3001 <dir>
```

| Chain | Terms | Result |
|---|---|---|
| `a + a + …` | 2000, 5000, 10000 | `fixed` (LF and CRLF) |
| `a + a + …` | 20000 | `Stack overflow.`, process exit; top frames `RewriteParseUtilities.HaveSameTokensAndStructure` (repeated) ← `ParsesAsWritten` ← `RH3001NotOperatorShouldNotBeUsedCodeFixProvider.FindReplacement` ← `RegisterCodeFixesCoreAsync` |
| `if (a == 0) { return 0; } else if (a == 1) …` | 20000 branches, same method, with `if (!b)` | `Stack overflow.`, `HaveSameTokensAndStructure` on the stack |
| `this.N().N()…` | 20000 links | The run ended with `Insufficient stack to continue executing the program safely` (an `InsufficientExecutionStackException`, caught) before any `CODE-FIX RUN` line. Roslyn's own bound, not attributed to the helper |

For contrast, `scripts/format.sh` on the 20000-term file prints `Error processing …: Insufficient stack to continue executing the program safely` and `1 file(s) encountered errors`, exit 2. Roslyn's rewriters guard their stack, so the CLI fails cleanly. `HaveSameTokensAndStructure` does not, and a stack overflow cannot be caught.

The caller is real: RH3001's fix calls `ParsesAsWritten` while registering, so showing the light bulb on a `!b` in such a member is enough. RH3005, RH3101, RH3105, and RH3201 reach the same function through the same path (`rg ParsesAsWritten src`). The threshold depends on the stack of the thread that runs the fix. Here it lies between 10000 and 20000 terms.

### Mechanism and candidates

**Mechanism (a).** RH3002 reports a pair whenever its hand-written models of the parser's lookaheads find no other reading. A reading the models do not encode is reported even though the parser takes it. Membership is decidable for any pair: the pair is reported, and `ParsesAsWritten` on its single removal (spaced so that no tokens merge) returns `false`. In the found member, `OpensDeclarationPosition` walks up only while the node starts with the pair's `(`, so it stops at the `AwaitExpressionSyntax` whose first token is `await` and never reaches the `for` initializer.

**Mechanism (c).** `HaveSameTokensAndStructure` uses one stack frame per syntax level of the innermost compared member. Roslyn builds some shapes that deep without recursion, so a member deeper than the thread's stack holds overflows it.

Dispatch and candidates for (a). The analyzer registers on `SyntaxKind.ParenthesizedExpression` (`RegisterStructuredTriviaAction`, which also reaches pairs inside directives). `IsUnnecessary` decides by `parenthesizedExpression.Parent`, using `ParenthesizedExpressionSyntax`, `ReturnStatementSyntax`, `ThrowStatementSyntax`, `ThrowExpressionSyntax`, `EqualsValueClauseSyntax`, `ArrowExpressionClauseSyntax`, `ArgumentSyntax`, `AssignmentExpressionSyntax`, and receiver of `MemberAccessExpressionSyntax`/`InvocationExpressionSyntax`/`ElementAccessExpressionSyntax`, `AwaitExpressionSyntax`, after the global guards. `OpensDeclarationPosition` declares these declaration positions: `ExpressionStatementSyntax` start, first initializer of `ForStatementSyntax` without a declaration, `UsingStatementSyntax.Expression`, tuple element (`ArgumentSyntax` in `TupleExpressionSyntax`), and `out` argument.

Differential sweep: 23,000 random statements, of which 15,556 parse, built from atoms, binary, relational, conditional, tuple, `with`, `!`, `?.`, `??`, `is`, `as`, `await`, and assignment, placed in those positions. 4,842 reported pairs. Every pair that failed the re-parse, single or joint, falls into one of two classes:

| Class | Member | Input compiles? | Fails? |
|---|---|---|---|
| `await` directly in front of the pair, at the first `for` initializer | `for (await (task); ; )` (operand) | yes | **fails**: invalid-result |
| | `for (await (task).ConfigureAwait(false); ; )` (receiver inside the operand), with `Task<int> task` | yes | **fails**: invalid-result |
| | `for (await ((c)) & …; ; )`, `for (await (N.G)[…]; ; )`, `for (await (o.c) is G; ; )`, `for (await (s).b; ; )` (sweep) | not checked | fails the re-parse |
| | `await (task);` at statement start | yes | holds: `fixed` |
| | `using (await (resource)) { }` | yes | holds: `fixed` |
| | `for (x = 1, await (plain); ; )` (second initializer) | yes | holds: `fixed` |
| | `for (; ; await (plain))` (incrementor) | yes | holds: `fixed` |
| | `var v = (x, await (task));`, `var v = (await (task), x);` (tuple elements) | yes | holds: `fixed` |
| | `Func<Task> f = async () => await (plain);` | yes | holds: `fixed` |
| | `out` argument: `M(out await (x))` | no: not assignable | n/a |
| `out` argument whose content, once the pair is gone, starts with a name then `?` (a conditional), a tuple then `with`, or similar | `M(out (_a ? _f : 1));` | **no**: `CS1510: A ref or out value must be an assignable variable` | fails: `invalid-result`, result `M(out _a ? _f : 1);` |
| | `M(out (_a ? ref _f : ref _g));` | yes | holds: `fixed` |
| | `M(out ((t, y) with { }))`, `M(out (N.G ? G : t))` (sweep) | not assignable | fails the re-parse |

`await` is the only prefix operator that the parser can read as a type name: other prefixes are punctuation or reserved keywords. So along the prefix axis the first class has exactly one member, and along the position axis only the first `for` initializer fails. The second class reaches only code that already fails to compile. RH3002's existing tests do cover non-compiling shapes (several use `CompilerDiagnostics.None`), so it is in the rule's scope, but rare.

The same probe over the rule's own test fixtures shows no divergence. It covered 247 `testCode` fixtures from the four `RH3002*Tests.cs` files, with markup removed, and 389 reported pairs: `singleUnsafe=0 jointUnsafeFixtures=0`.

Candidates for (c): every caller of `ParsesAsWritten`, namely the code fixes of RH3001, RH3005, RH3101, RH3105, and RH3201, and the RH3002 analyzer if the run adds a call there. The deep shapes are the binary operator chain and the `else if` chain, both confirmed.

### Breaking inputs

Failure classes that can reach the change:

- FC-044: guard models a parser result. This is the class of (a).
- FC-015/FC-016: two owners, and siblings that keep the hazard.
- FC-001: a narrowed guard spans less than its decision. This applies if the fix for (a) is another local guard.
- FC-008/SHARED-FIX-002: Fix All, joint removal.
- FC-007: convergence.
- FC-033: a harness that normalizes the input away. Use the real `for` shape, not a statement-start cousin (FC-034).
- FC-017: LF and CRLF.

Matrices:

- *Both sides of a removed token* and *Trivia in a gap* do not apply anew. The fix's rewrite and trivia handling are not what fails, and RH3002-008/-009 are pinned by existing tests.
- *Parents of the handled node* is applied above as the position axis.

Candidate inputs for the test implementer:

| Input | Expected per spec | Existing test that pins it |
|---|---|---|
| `for (await (task); ; ) { break; }` in `async Task Run(Task task)` | not reported (RH3002-004, SHARED-DIAG-011) | none found |
| `for (await (task).ConfigureAwait(false); ; ) { break; }`, `Task<int> task` | not reported | none found |
| `await (task);` at statement start | reported and fixed | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzerTests.AwaitWithoutSpaceBeforeParenthesesKeepsTheTokensSeparate` (`await{|#0:(task)|};`) |
| `using (await (resource)) { }`, `Task<IDisposable> resource` | reported and fixed | none found |
| `for (x = 1, await (plain); ; )` | reported and fixed | none found (pointer analogue: `…AmbiguousShapeTests.ParenthesesAroundPointerShapedSecondForInitializerAreReportedAndFixed`) |
| `M(out (_a ? _f : 1));` (does not compile; CS1510) | not reported (RH3002-004) | none found |
| `M(out (_a ? ref _f : ref _g));` | reported and fixed | none found |
| `return{|#0:(value)|};` and siblings with no space between keyword and `(` | reported and fixed with one space (RH3002-008) | `…AnalyzerTests.ReturnWithoutSpaceBeforeParenthesesKeepsTheTokensSeparate`, `ThrowStatement…`, `ThrowExpression…`, `AwaitWithoutSpaceBefore…`, `AwaitWithoutSpaceAfter…`, `RefArgumentWithoutSpace…` |
| `#if ({|#0:(A)|})` in a directive | reported once | `…AnalyzerTests.ParenthesesInIfConditionInFrontOfClassWithPrimaryConstructorAreReportedOnce` and `…InFrontOfClosingBraceOfClassWithPrimaryConstructorAreReportedOnce` |
| A 20000-term `a + a + …` chain in the member of an RH3001 diagnostic (generator above) | fix computed without killing the process | none found |
| A 20000-branch `else if` chain in that member | same | none found |
| `ParsesAsWritten` called directly on such a member (Core test) | returns without overflowing | none found (`tests/Reihitsu.Core.Test/RewriteParseUtilitiesTests.cs` has no deep input) |

A warning for the reproduction of (c): until the fix lands, a test that reaches the overflow kills the whole test host, not just its own test. `scripts/apply-fix.sh RH3001 <dir>` with the generated fixture shows the red state without that.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3002 analyzer (`IsUnnecessary`/`ShouldReport`) | must change: no report for a pair whose removal the parser reads differently ((a)) |
| `RH3002TypeArgumentListUtilities` (scanner, join, detach) | must stay (see *Refuse option*: it carries the Fix All model and the choice of which pair stays) |
| RH3002 code fix (`CreateReplacement`) | must stay in what it writes; spacing is pinned by the tests above |
| RH3002 Fix All | must stay |
| `Reihitsu.Core` `RewriteParseUtilities` | must change: bounded recursion ((c)) |
| `Reihitsu.Core` `TokenSeparationUtilities` | must stay; not subsumed ((b)) |
| RH3001, RH3005, RH3101, RH3105, RH3201 code fixes | must stay; they gain the bound through Core |
| Formatter | not involved (uses only `WouldMergeIntoOneToken`) |
| Spec `sdd/specs/analyzer/RH3002.md`, rule page | not involved: RH3002-004, SHARED-DIAG-011, and SHARED-FIX-003 already demand the outcome |
| Tests | must change: new reproductions |

### Refuse option

- **Withhold the fix where its result does not parse as written.** This is the pattern of RH3001, RH3005, RH3101, RH3105, and RH3201. It costs a few lines in the fix and adds nothing to the analyzer. It leaves the diagnostic on `for (await (task); ; )`, which RH3002-004 and SHARED-DIAG-011 forbid, so it is not a complete fix of a spec deviation. It would also leave the guards as the only owner of the analyzer's decision. The input class is rare: nobody commonly writes `await` with a parenthesized operand as the first `for` initializer.
- **A narrower guard:** let `OpensDeclarationPosition` walk through an `await` expression. It is a few lines, but it is another model of the parser (FC-044). `findings.md`, *Refuse by the cause*, calls for reading the computed result where an API returns it, and `ParsesAsWritten` is that API in `Reihitsu.Core`, which the analyzer already references.
- **Read the computed result as a veto.** A pair the guards would report is reported only if its single removal parses as written. On my measurements below, this costs about 0.25–2.3 ms per *reported* pair and nothing for pairs the guards already keep. It changed no outcome on the 247 fixtures (0 of 389 reported pairs fail it).
- **Replace the private scanner wholesale (the issue's "holds no private copy"): not possible without putting visible output in question.** A single-removal re-parse cannot decide:
  - Fix All's joint set. `M((G < A), (B > (7)))`: each pair alone re-parses unchanged, both together read `G<A, B>(7)`. Deciding "with every other reported pair removed" is circular and needs an order;
  - which of two pairs stays. RH3002-004 example: the first is reported. RH3002-006: innermost or outermost, by position. A document-order rule gives, for example, the outer pair of a receiver nest instead of the inner one;
  - the binder-decided reading `a with { (P) = 1 }` → `a with { P = 1 }`. The parser builds an identical tree, so the re-parse returns `true`. `WouldStartMemberInitializer` keeps it, and `…AmbiguousShapeTests.ParenthesesAroundWithInitializerElementTargetAreNotReported` pins it. The input itself does not compile (`CS0747`, `CS0103`, checked with `scripts/compile-fixture.sh`);
  - the policy cases, which are not parse questions: RH3002-001/-002 position lists, RH3002-003, and the query operand of a throw expression, which re-parses unchanged but stays per RH3002-001.

  So the scanner stays for Fix All and pair choice.
- **Declare the shape unsupported: not an option.** RH3002's fix does not format through the formatter, and nothing in the formatter is involved.
- **(c):** no cheaper refusal exists. Any refusal by depth is itself the bound.

### Output questions

_None._ The veto changes output only where RH3002-004, SHARED-DIAG-011, and SHARED-FIX-003 already demand it. The fix-only alternative would leave a diagnostic those requirements forbid, so the lead would need a spec change to choose it. I do not recommend it.

### Internal choices

- **Veto (recommended) or fix-side withholding.** See *Refuse option*. The veto matches the unchanged requirements. Withholding in the fix does not.
- **What the veto re-parses.** It has to check the text the fix writes, spacing included. A bare `p.Expression.WithTriviaFrom(p)` turns `return{|#0:(value)|}` into `returnvalue`, so the veto would wrongly refuse, and the six spacing tests above would fail. Today the replacement text has one owner (`CreateReplacement` in the fix project, which the analyzer cannot reference). A veto that builds its own text would be a second owner of that text (FC-015). Recommendation: one builder shared by the veto and the fix.
- **Order of (c) and (a).** Adding `ParsesAsWritten` to the analyzer without bounding (c) first would let RH3002 crash `csc`/the IDE on any reported pair in a member with a 20000-term chain. That is no longer a code-fix-only path, because analyzers run on every build. Recommendation: bound (c) before or with (a).
- **Bound shape.** Making the comparison iterative or adding a stack guard both remove the crash. A guard that throws `InsufficientExecutionStackException` would make the fix fail as an exception instead of answering, so the caller has to catch it and refuse. An iterative comparison answers. The two differ only internally. Recommendation: iterative, so the answer stays exact.

### Issue goals

- "RH3002 holds no private copy of the parse check": **change** to "RH3002 does not report a pair whose removal the parser reads differently, decided by the shared parse check; the private scanner stays for the Fix All joint model and the pair choice." Dropping the scanner would change which pair of two is reported (see *Refuse option*). The narrowed goal changes no output beyond what the spec demands.
- "Decide whether `WouldMergeIntoOneToken` is subsumed": **decided, no change.** It is not subsumed (see (b)), and its scope is already stated. Nothing visible.
- "Existing RH3002 tests pass unchanged": holds. The veto vetoes 0 of the 389 reported fixture pairs.
- "A deeply nested input does not overflow the stack in `HaveSameTokensAndStructure`": **keep.** Reproduced (see (c)). Make the input concrete: a 20000-term binary chain and a 20000-branch `else if` chain, not nested parentheses, which Roslyn's own parser bounds first.

### Architecture findings

The decision is whether a pair's removal parses as the same code, and two components own it. The RH3002 analyzer's guards model it. `Reihitsu.Core` `RewriteParseUtilities.ParsesAsWritten` asks the parser. The input that shows them disagreeing is `for (await (task); ; )`: the guards report the pair, and `ParsesAsWritten` on its removal returns `false`. This is FC-044 and the defect of this run's issue. The record on #877, four preflight rounds that each found the next divergence, is the "repeated class" signal of `findings.md`.

### Follow-up candidates

- `RH3002-002`'s receiver list leaves out `typeof(...)` and an interpolated string, such as `(typeof(int)).Name` and `(($"x{_i}")).Length` in existing fixtures. The re-parse shows these removals keep the reading. The spec's list decides them today, so this is not a defect. I list it only so it is not mistaken for one, and recommend no issue.

## thoenissen/Reihitsu#877

### Premise

- **Item 1 (exact re-parse check): real, but narrower.** It is the same decision as #1603 (a), with the same evidence. The re-parse can *back* the guards exactly for single fixes. It cannot replace them; see #1603 *Refuse option*.
- **Item 2 (cost across pairs): real, measured.** Growth is cubic per evaluation, and a per-tree cache is exact and quadratic. See the table under *Mechanism and candidates*.
- **Item 3 (bound helper does not cancel): real.** In `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.AssertAnalyzedWithinBoundAsync` (the issue names the wrong class; it lives in `…AmbiguousShapeTests`, not `…AnalyzerTests`), the background `Task.Run` gets `TestContext.CancellationToken`, and nothing cancels it when `Task.Delay(30 s)` wins.
- **Item 4 (fixture hygiene): real.** A probe that lists declared methods, fields, properties, and types (other than `Test`, `C`, `Run`) whose name appears only once in the fixture flags 106 of 243 fixtures across the four `RH3002*Tests.cs` files. Examples: `C`, `M3` in `…AmbiguousShapeTests.ParenthesesAroundArgumentsJoiningIntoGenericInvocationKeepTheClosingPair`, and `M` in the three `DeeplyNested…WithoutRepeatingDecisions` tests. The count includes false positives that are used implicitly: `Add`/`GetEnumerator` for collection initializers, the record property `P` for `with`. The shallow clone (52 commits) does not show which tests PR #876 added.

### Mechanism and candidates

**Item 2 mechanism.** `OnParenthesizedExpression` creates a new decision map for each pair. Each evaluation re-decides every nested pair, and each decision scans its pair's tokens. So the whole tree costs O(n) evaluations × O(n²) each.

Measured, decision time only: `ShouldReport` by reflection, Release, mean of 3 runs after warm-up, per-node map vs one map per tree. The nests are generated as in the three `DeeplyNested…` tests: `(z < (w, …x))` in a tuple element, an `out` argument, and a statement-start assignment target.

| Depth | Per-node map (today) | One map per tree | Reported (both) |
|---|---|---|---|
| 40 | 24.0–24.9 ms | 2.2–2.3 ms | 40 |
| 80 | 180–207 ms | 8.0 ms | 80 |
| 160 | 1450–1638 ms | 29.5–36.3 ms | 160 |

Per doubling, today grows ×7.5–8.4 (cubic) and the per-tree map grows ×3.6–4.5 (quadratic). Whole analysis, including `CompilationWithAnalyzers` setup of about 15 ms, took 51–95 ms at depth 40, 223–306 ms at 80, and 1.46–1.58 s at 160. That is the same order as the issue's figures.

Exactness of a per-tree map: on all 247 fixtures, every pair was decided with a fresh map and with one shared map, in document order and in reverse order. Of 1120 decisions, 0 differ. Decisions do not depend on which evaluation took them first.

**Item 1 cost (the issue's question).** Single-removal `ParsesAsWritten` per parenthesized expression, Release:

| File | Lines | Pairs | RH3002 analysis today (incl. ~15 ms setup) | Re-parse of every pair | Per pair |
|---|---|---|---|---|---|
| 10 largest `src/**/*.cs` (e.g. `PrecheckPhase.cs`, `SwitchCaseBraceRewriter.cs`, `CasingRenameSafetyUtilities.cs`) | 670–985 | 0–12 | 14–38 ms | 0–5.9 ms | 0.25–0.88 ms |
| Synthetic: 1000 small methods, each `var x = (a + b) * c; return (x);` | 6003 | 2000 (1000 reported) | 343 ms | 2111 ms | 1.06 ms |
| Synthetic: one method of 1000 `x = (a + b) * c + (x);` | 1009 | 2000 (0 reported) | 26 ms | 4683 ms | 2.34 ms |
| Relational nests, depth 40 / 80 / 160 | 13–14 | 40 / 80 / 160 | 51–95 / 223–306 / 1458–1585 ms | 87–306 / 430–473 / 3228–3458 ms | 2.2–7.6 / 5.4–5.9 / 20–22 ms |

The cost grows with the size of the compared member and the file (incremental re-parse plus the comparison of the innermost member). Re-parsing every pair costs 6× to 180× today's analysis. A pre-filter that re-parses only the pairs the existing guards would report costs about 1–2 ms per *diagnostic*, which is nothing on clean code. That pre-filter is enough, and it is the shape #1603 needs anyway.

**Item 3 limit.** `GetAnalyzerDiagnosticsAsync` observes its token between analyzer callbacks. RH3002's `ShouldReport` path takes no token. So cancelling stops an abandoned analysis at the next pair, but not a regression that runs away inside one pair's evaluation. A nest is decided inside the outermost pair's callback, so that is the case the bound guards against.

### Breaking inputs

Item 2 is decision-preserving by the 0/1120 check above. The candidate inputs below must keep their outcome under a moved cache. For each I name the existing test that pins it:

| Input | Pinned by |
|---|---|
| depth-40 nests (tuple element, `out` argument, statement-start target) | `…AmbiguousShapeTests.DeeplyNestedRelationalTupleElementsAreAnalyzedWithoutRepeatingDecisions`, `…OutArgument…`, `…AssignmentTarget…` (count 40 each) |
| pairs in a directive, with a primary-constructor type (a node analyzed in two runs; the base helper drops the repeated run) | `…AnalyzerTests.ParenthesesInIfConditionInFrontOfClassWithPrimaryConstructorAreReportedOnce`, `…InFrontOfClosingBraceOfClassWithPrimaryConstructorAreReportedOnce` |
| nested pairs where the inner decision depends on the outer evaluation (RH3002-006) | the tests tagged `RH3002-006`, e.g. `…ReceiverTests.NestedPairsKeepOnePairAroundCastLambdaAndBinaryReceiver`, `…ReceiverTests.NestedParenthesesAroundBinaryExpressionInMemberAccessChainKeepTheNecessaryPair`, `…AssignmentTargetTests.NestedParenthesesAroundRefConditionalAssignmentTargetKeepTheNecessaryPair`, `…AnalyzerTests.NestedParenthesesAroundConditionalInThrowExpressionKeepTheNecessaryPair` |
| joined arguments (first reported, second stays) | `…AmbiguousShapeTests.ArgumentsThatWouldJoinIntoAGenericNameKeepTheSecondPair` |

A tree-scoped evaluation has to visit pairs inside structured trivia too (`descendIntoTrivia: true`), or the directive tests fail. The analyzer calls `EnableConcurrentExecution` (`DiagnosticAnalyzerBase`), so a cache shared across callbacks has to be safe for concurrent use.

FC-017: a timing bound is a weak assertion. The existing count assertions pin the outcome. A speed-up shows only in a measurement and has no meaningful assertion of its own.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3002 analyzer: item 1 | the same change as #1603 (a) |
| RH3002 analyzer: item 2 (where the decision map lives / how pairs are visited) | must change; decisions must stay |
| RH3002 code fix, Fix All | not involved |
| `Reihitsu.Core` | not involved beyond #1603 |
| `…AmbiguousShapeTests.AssertAnalyzedWithinBoundAsync` (item 3) | must change |
| RH3002 test fixtures (item 4) | see *Issue goals* |
| Spec, rule page | not involved |

### Refuse option

- Item 1: as for #1603.
- Item 2: do nothing. The cost is 24 ms of decision time at depth 40, and only pathological nests (160 levels: 1.5 s) hurt. The class is rare. The change is small and its measured gain is large (×10 at depth 40, ×45 at 160), so declining it saves little.
- Item 3: do nothing. The helper only matters after a regression has already failed the test.
- Item 4: do nothing. Unused declarations weaken no assertion.
- Declaring a shape unsupported is not an option; the formatter is not involved.

### Output questions

_None._ Item 2 is decision-preserving (0/1120). Items 3 and 4 are test-only.

### Internal choices

- **Item 2, where the per-tree map lives.**
  - One callback per tree that decides every pair with one local map. This has no shared state and no concurrency concern, but it must walk into structured trivia and replace the per-node repeated-run handling. The directive and primary-constructor tests above pin both.
  - A map scoped to a compilation-start action, for example a `ConditionalWeakTable<SyntaxTree, …>`. It keeps per-node callbacks but needs concurrent-safe access. For comparison, `ReihitsuCodeFixProviderBase` already keeps static `ConditionalWeakTable<SyntaxTree, StrongBox<bool>>` caches. The issue's "no static mutable state" rules out that static form for the analyzer.

  Recommendation: the first, because it shares nothing.
- **Item 3.** Cancel through a linked source when the bound trips. That stops the abandoned analysis at the next callback, and the bound stays as observable as today. Making the analysis stop inside one pair would need the analyzer to observe the token, which is a production change this test-only item does not need. Recommendation: the linked source only.

### Issue goals

- Item 1, "replace or back": **narrow to "back"** (the #1603 veto). Replacing would change which pair of two is reported (Fix All order, RH3002-004/-006 choices), and that is visible. Backing changes nothing visible. "A documented decision … with measured per-file cost" is met by the tables above. "Every shape of #873, #870, #874, #875 and the PR #876 tests keeps its outcome" holds for the veto (0 of 389 reported fixture pairs vetoed). "Which guards can be removed": none, as argued under #1603 *Refuse option*, `GetDeclarationEnd` and the follower set included.
- Item 2: **keep.** Measured and exact (see above). "No static mutable state" is satisfiable.
- Item 3: **keep, with the limit stated.** It cancels between callbacks only.
- Item 4: **drop, or narrow to the fixtures this run edits anyway.** It touches up to about 100 fixtures across four test files for no assertion gain, would multiply the test diff the spec checker and the auditor must read, and adds the risk of breaking the fixtures that compile (implicit `Add`/`GetEnumerator`/record members look unused but are not). Nothing visible either way.
- "No change to RH3002's ID, severity, message, or documentation": holds. None is needed.

### Architecture findings

The same finding as #1603 (one decision, two owners: the RH3002 guards and `RewriteParseUtilities.ParsesAsWritten`). Not repeated.

### Follow-up candidates

_None_ beyond #1603's.
