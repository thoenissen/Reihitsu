Role: test implementer
Commit: 92d8307 (tests and handover committed on top)
Verdict: tests written

Repair round 1. Both new conditions of FMT-STRUCT-003 are covered on both sides, for the seven statements and for `if` and `else`. 25 tests are red, all because of braces the specs no longer allow. One sentence of FMT-STRUCT-026 now contradicts FMT-STRUCT-003 (*Spec conflict*), and one red test needs more than a check inside the formatted code (*Behind a node-level target*).

## Tests

`U` = `Regression/Structural/EmbeddedStatementUncompiledCodeTests` (new, 29 tests), `L` = `Regression/LineBreaks/EmbeddedStatementLineBreakTests`, `S` = `Unit/StructuralTransforms/StructuralTransformSeparatorTests`, all in `Reihitsu.Formatter.Test`. *AR* = `AssertRuleResult` (exact text, LF and CRLF, second pass, phase stability). Red = fails now; green = passes now and has to stay green.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| U.`BodyThatEndsInAnIfOrATryStaysUnbracedInFrontOfDisabledText`, `GroupWhoseCompiledBranchStandsBehindTheBodyCountsByItsOtherBranch`, `FurtherGroupBehindTheGroupThatHoldsTheBodyKeepsTheBodyUnbraced` (spec examples) | FMT-STRUCT-003 (FC-003, FC-020) | AR | red |
| U.`BodyThatEndsInNeitherStatementIsBracedInFrontOfDisabledText`, `BodyInOneBranchOfAGroupInFrontOfItsOwnerIsBraced` (spec examples, other side) | FMT-STRUCT-003 (FC-003) | AR | green |
| U.`BodyOfEveryLoopThatEndsInAnIfStaysUnbracedInFrontOfAnUncompiledElse`, `BodyOfEveryOtherOwnerThatEndsInAnIfStaysUnbracedInFrontOfAnUncompiledElse`, `BodyOfAnElseStaysUnbracedInFrontOfDisabledText`, `BodyOfAnIfThatIsATryStaysUnbracedInFrontOfDisabledText` | FMT-STRUCT-003 (FC-016) | AR | red |
| U.`BodyStaysUnbracedWhateverFormTheUncompiledElseHas` (`else if`, `else` alone, `#elif`, `#pragma` in front, no `else` at all), `BodyThatEndsInAnIfBelowOtherStatementsStaysUnbraced`, `BodyThatEndsInAnIfBehindAnElseStaysUnbraced` | FMT-STRUCT-003 (FC-002, FC-027) | AR | red |
| U.`IfOnTheLineOfAnIfInFrontOfAnUncompiledElseKeepsItsLine` (change doc, item 9) | FMT-STRUCT-003 | AR | red |
| U.`DisabledTextOfAFurtherGroupBehindTheBodyKeepsTheBodyUnbraced`, `BodyOfATopLevelStatementStaysUnbracedInFrontOfDisabledTextAtTheEndOfTheFile` | FMT-STRUCT-003 (FC-001) | AR | red |
| U.`LaterBranchesOfTheGroupThatHoldsTheBodyDoNotCount` | FMT-STRUCT-003 (FC-001, FC-003) | AR | red (its last body; the first two are braced already) |
| U.`BodyThatHoldsAnIfInFrontOfItsLastTokenIsBraced`, `WrittenBlockStaysAndTheBodyOfASingleIfIsBracedInFrontOfDisabledText`, `BodyThatEndsInAnIfOrATryIsBracedWithoutDisabledTextBehindIt`, `BodyBehindAGroupThatStartsInTheHeaderIsBraced` | FMT-STRUCT-003 (FC-002, FC-003) | AR | green |
| U.`DisabledTextWithASemicolonInsideABodyKeepsItUnbraced`, `UncompiledCatchBetweenThePartsOfATryKeepsTheBodyUnbraced`, `DisabledTextWithAClosingBraceInsideABodyKeepsItUnbraced`, `DisabledInitializerInAnArgumentKeepsTheBodyUnbraced` (spec examples) | FMT-STRUCT-003 (FC-044) | AR | red |
| U.`DisabledTextInsideTheBodyOfAnElseAndOfADoKeepsItUnbraced`, `EachBodyIsDecidedByTheDisabledTextInsideIt` | FMT-STRUCT-003 (FC-016, FC-027) | AR | red |
| U.`CharacterInACommentOrALiteralOfTheDisabledTextCounts` | FMT-STRUCT-003 (FC-003) | AR | red (its first two bodies) |
| U.`DisabledTextWithoutEitherCharacterOrInsideABlockOfTheBodyDoesNotBlockBracing` (spec example), `DisabledTextInsideAnyPairOfBracesInsideABodyDoesNotBlockBracing` | FMT-STRUCT-003 (FC-003) | AR | green |
| L.`BodyNextToDisabledTextStartsItsOwnLine` (spec example) | FMT-BREAK-073 | AR | red |
| L.`WhileOfADoWhoseBodyHoldsDisabledTextStartsItsOwnLine` | FMT-BREAK-073, FMT-BREAK-074 | AR | red |
| S.`InnerInsertedCloseBraceInFrontOfDisabledTextIsFollowedByALineBreakWhereTheOuterBodyStaysUnbraced` | FMT-STRUCT-003, FMT-STRUCT-026 | phase output | red |
| S.`NestedInsertedCloseBracesInFrontOfADirectiveBreakOnlyBehindTheOuterBrace` (changed) | FMT-STRUCT-026 | phase output | green |
| Analyzer `RH5403…AnalyzerTests.FixKeepsTheBodiesInFrontOfDisabledTextBehindTheStatementUnbraced` (LF, CRLF) | FMT-STRUCT-003 (FC-028) | `VerifyCodeFixWithEndOfLine` | red |

Every member of finding 1 in `12-auditor.md` has a case, the *holds* row included, apart from those listed under *Not covered, and why*.

### Existing tests

One test pins an output the new conditions change: S.`NestedInsertedCloseBracesInFrontOfADirectiveBreakOnlyBehindTheOuterBrace` ran one input with and without `DEBUG`. Without it, the group is disabled text behind a body that ends in an `if`. The test keeps the `DEBUG` build, and the new S test above holds the other one.

I found it with a Roslyn scan outside the repository. It parsed every string literal of `tests/` that holds an `#if` or an `#el…`, with no symbol, `X`, and `DEBUG`, and listed each unbraced body with disabled text holding a `;` or a `}` inside it, or a directive behind an `if` without `else` or a `try`. The other hits are bodies whose group ends behind them, which stay unbraced as before.

### Where the expected values come from

The spec and change doc examples are copied from the files. The others were written by hand from FMT-STRUCT-003. The inputs of `U` compile with and without `X`, except that the tool cannot compile the top-level program and the `unsafe` method. As a check on the layout, not as a source, I ran a scratch copy of the branch outside the repository with a prototype of both conditions. It passes all formatter tests here. Differences in layout made me rewrite the fixtures, and one difference was my mistake: I had expected braces where a further group stands directly behind the `#endif`, which the spec refuses. The RH5403 test was not run against the prototype, which reads only the formatted code; its expected layout is what the prototype gives for the whole document.

## Spec conflict

FMT-STRUCT-026, below its nested-`if` example: *The same holds when `#if DEBUG` follows instead of the comment*. This holds only where the group's code is compiled. As disabled text, FMT-STRUCT-003 leaves the outer body unbraced, so no outer `}` is inserted. My tests follow FMT-STRUCT-003, which the maintainer's answer 1A of batch 3 decides. The sentence needs the spec author.

## Behind a node-level target

The disabled text behind a statement is outside the code a fix formats when that statement is the target. Run with `scripts/apply-fix.sh RH5403`, on the branch: the fix braces the `foreach` body, so the build with `X` does not compile.

```csharp
if (a) { M(a, xs); }
else
    foreach (var x in xs)
      if (x > 0)       // starts left of the target
          M(a, xs);
#if X
      else
          a = false;
#endif
```

- The fix usually keeps the code behind the last block as written. It lays it out only when one of its lines starts left of the statement, so the input is rare. A caller reaches it, and the output damages another build.
- RH5403 is the only fix I found that formats a statement: I read the target of every `FormatNodeInDocument` call, but not every fix that passes parts.
- The formatter already captures whether disabled text follows the target, for FMT-STRUCT-018.

## Not covered, and why

- Every owner for the condition on disabled text inside the body: each visitor override calls `BraceBody`, which calls `CanWrap` (`rg "BraceBody\(|CanWrap\("`), and only that class braces bodies. Covered are `while`, `do`, `if`, and `else`.
- `await foreach` and `await using`: the same overrides as `foreach` and `using`.
- An uncompiled `else` behind a body in a lambda that RH5205 formats: the disabled text is inside the target, so it is the whole-document path.
- An `#if`/`#else` group between an inner header and its body with an `else` behind it, and the parsed build being the one that compiles the `else`: a directive in front of the body and a group not wholly inside it, pinned by `GroupThatEndsBetweenTheHeaderAndTheBodyKeepsTheBodyUnbraced` and `BodyWithAGroupThatEndsBehindItStartsItsOwnLine`.
- The audit's `#if X` ⏎ `X();` ⏎ `else` ⏎ `#endif` ⏎ `Y();` as the inner body: a directive in front of the inner body, pinned by `InnerBodyBehindADirectiveStaysUnbracedInsideABracedOne`.
- A non-verbatim interpolation in C# 10: it cannot hold a directive.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045: no token rewrite, name, literal, member, pair, or type is involved. FC-038 to FC-043: no shape is declared unsupported. FC-007 to FC-009: no provider changes.

## Commands

Prefix as in `squad/README.md` (timing log).

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~EmbeddedStatement|FullyQualifiedName~StructuralTransformSeparator|FullyQualifiedName~DirectivePreservation|FullyQualifiedName~StructuralTransformRequirement"`: 24 of 173 fail.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineAnalyzerTests"`: the two rows of the new test fail, 138 pass.
- `scripts/test.sh --project architecture`: 368 passed.

## Follow-up candidates

_None._
