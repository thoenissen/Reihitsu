Role: skeptic
Commit: 1c11d09
Verdict: proceed

The code does what the spec diff says on every shape run. Two sentences of the diff say more than the code does and need rewording first (`Internal choices` 1 and 2). No visible output is in question.

## Premise

Real. A caller reaches the case: the CLI on a document, and the fixes of RH3202, RH3203, RH3205, RH3206, RH3207, and RH3208. `int Get() => 42; // why` becomes a block with `} // why`. Before 1c11d09, FMT-STRUCT-006 said the comment is carried "into the block", which the output contradicts. The maintainer's answer A keeps the output.

By reading: `ExpressionBodyToBlockConverter.CreateBlock` gives the created `}` the whole `semicolonToken.TrailingTrivia`. Its six callers are the transforms for methods, constructors, finalizers, operators, conversion operators, and local functions, so "every member the two requirements convert" is stated by the cause and not as a list.

Runs, all on fixtures outside the repository:

| Run | Result |
|---|---|
| `scripts/format.sh <dir> --force` on 13 fixtures, each as LF and CRLF, twice | second run formats 0 files; LF and CRLF give the same text |
| The inputs of the new examples of FMT-STRUCT-006, FMT-STRUCT-026, and SHARED-BODY-003 in that run | output read against the spec: the same |
| `scripts/compile-fixture.sh` on the inputs | compile, apart from the two top-level-statement files (CS8805: the script compiles a library) |
| `scripts/apply-fix.sh` for the six rules, LF and CRLF | every converted member has its comments behind `}`, once |

In the RH3202 run, `Kinds.cs` ends as `no-fix-offered`: its nine other methods are converted, and the one left has a `#pragma warning disable` in front of its `;` and the `restore` below it. SHARED-BODY-005 states that a split pair withholds the fix, so this is no finding.

## Mechanism and candidates

_N/A._

## Breaking inputs

Classes that reach the change: FC-003, FC-004, FC-021, FC-025, FC-028; for the tests FC-017 and FC-033.

*Both sides of a removed token*, for the removed `;`. The document output is the formatter's:

| Cell | Document output | Existing test |
|---|---|---|
| Trailing trivia, `// c`: method, constructor (static, with `: this()`), finalizer, operator (unary, binary, checked), conversion operator, local function, `throw`, `void`, partial, explicit interface, interface default, extension member | `} // c` | document: none found; phase only, method: `CreatedCloseBraceOfAConvertedBodyTakesTheSemicolonsTrailingTrivia`; fix: `VerifyCommentTrailingTheSemicolonSurvivesFix` for RH3205, RH3206, RH3207, RH3208; none found for RH3202 and RH3203 |
| `/* c */`; `/* a */ // b`; `/* a⏎b */`; `/**/ /***/`; `//// c` | behind `}`, as written | document: none found; `/* c */` in RH3202 and RH3203 fixes: pinned (`RH3202…SharedLineTests`, `RH3203…AnalyzerTests`) |
| No gap or several spaces in front of the comment | `}// y`, `}    // x`; a tab becomes four spaces (FMT-TAB-001) | document: none found |
| Code behind the comment on its line: a member, a statement, the `}` of a type or a lambda | `} /* c */`, then the code on a line of its own | document: none found; fix: `RH3202…SharedLineTests`, RH3208 tests |
| Comment on a line of its own below the member | stays above the next member | document: only the `Last` example |
| `/// <summary>d</summary>` or `/** d */` behind the `;`, a member behind it | becomes that member's documentation (FMT-DOC-001) | by FMT-DOC tests for other members |
| `/// last` or `/** last */` behind the `;`, the type's `}` behind it | `} /// last`, `} /** last */`, on the line of the created `}` (FMT-DOC-003) | none found for a converted member; see `Internal choices` 1 |
| Leading trivia of the `;`: `#if … #endif` or `#pragma`, with a comment behind the `;` | directive inside the statement, comment behind `}` | document: none found with a comment |
| Leading trivia of the `;`: a comment | refused (FMT-UNSUP-017) | pinned by the precheck tests |
| `#if` in front of the `;`, partner behind it | body kept, comment kept behind the `;` | kept body: pinned; its comment: none found |
| Property, indexer, accessors, a lambda in a field | keep `=>` and the comment | accessors and properties: `ExpressionBodiedAccessorTests`, `GetOnlyMemberExpressionBodyTests` |
| End of file behind the comment; comment in an interpolation hole; line longer than 150 characters | `} // c`, stable | none found; the same path, no test needed |

Required for the tests, each at document level, exact output, LF and CRLF, two passes: the three spec examples; one member per transform with a trailing comment; the two-line `/* */`; a local function with code behind `/* c */`; the stranded documentation comment. For the fixes: `// c` for RH3202 and RH3203.

Fixture for the stranded comment, and its observed output:

```csharp
class C
{
    int K() => 2; /** last */
}
```

```csharp
class C
{
    int K()
    {
        return 2;
    } /** last */
}
```

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter phase | must stay |
| Analyzers | not involved |
| Fixes and Fix All of the six rules | must stay |
| `Reihitsu.Core` | not involved |
| Specs | must change (done, with two rewordings) |
| Rule pages | not involved: none shows a comment |
| Tests | must change: added as listed above |

## Refuse option

Not useful. The conversion has no special case for the comment: one assignment moves the whole trailing trivia, so refusing would add a guard and declaring the shape unsupported would delete nothing. No simpler option exists than spec text and tests.

## Output questions

_None._

## Internal choices

1. **FMT-STRUCT-006, the sentence on the leading trivia of the next token.** It says such a comment "belongs to that token and does not move to the brace". The first half holds. The second half reads wrong for a documentation comment on the line of the `;`: Roslyn puts `/** last */` and `/// last` into the leading trivia of the token behind the `;` (parsed and printed), and the output still shows it directly behind the created `}`, because FMT-DOC-003 leaves it behind code. The RH3202 fix also leaves `} /// <summary>d</summary>` in front of a member. Recommendation: say that the conversion does not carry such a comment; one on a line of its own stays above the next member, and a documentation comment behind the `;` is placed by FMT-DOC-001 and FMT-DOC-003; add both to `Uses`, which lacks them. Alternative: leave it, and a reader takes `} /** last */` for a violation.
2. **FMT-PIPE-013, the new sentence.** "A comment behind the `;` of an expression body … stands behind the created closing brace" has no condition, but a property, an indexer, an accessor, and a body kept by FMT-STRUCT-007 get no brace. Also, "not behind a statement the wrap encloses" is untrue for the requirement's own switch-section wrap: in a braced section, `int H() => 1; // h` is a statement the section's braces enclose, and the comment stands behind the brace of `H`, inside the section's braces. Recommendation: limit it to an expression body the formatter converts into a block, name the statement as the one that block holds, and the brace as that block's closing brace.
3. **FMT-STRUCT-026, the bullet on kept gaps.** Between its dashes it lists braced statements and converted expression bodies. The cause in front of the dashes, the comments a transform carries over, also covers the accessor, get-only-member, and type-`;` transforms: `get { return _v;    // r1` becomes `get => _v;    // r1`, and `class D { };    // d` becomes `class D;    // d`, with the gap kept. Recommendation: write "such as" in front of the list. The omission is older than this run; the bullet is edited here anyway.
4. **Placement stated in FMT-STRUCT-006 and FMT-STRUCT-026.** Both name it, and FMT-STRUCT-006 refers to FMT-STRUCT-026 for the carry. Recommendation: keep; one is the final output, the other the phase's text.

The SHARED-BODY-003 example only references FMT-STRUCT-006, so no shared behavior is restated.

## Issue goals

The one "Done when" item, spec and code agree with a covering test, makes sense. Nothing to drop. The issue's guess that FMT-PIPE-013 needs rewording holds.

## Architecture findings

_None._

## Follow-up candidates

_None._
