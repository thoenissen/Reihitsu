Role: skeptic
Commit: 1070397
Verdict: proceed

The change is the one the issue asks for, for a class that is wider than its examples: a directive above the type and a documentation comment of the declaration are members too. No output question.

## Premise

Real. The caller is the RH3103 code fix itself, offered by an IDE or `dotnet format`, on any document with a comment line directly above a type name that starts its line. Nothing else has to hold, so the input is common code (locals, parameters, interface members, fields without a modifier).

- Code region: `RH3103UseShorthandForNullableTypesCodeFixProvider.CanApplyCodeFix` and `ContainsUnsupportedComment`. Both read `typeSyntax.DescendantTrivia(...)`, which includes the leading trivia of the name's first token. The comment check limits only its first alternative to the span of the name; its other two alternatives (`not a /* */ comment`, `IsOwnLineComment`) and the whole directive check run over the leading trivia too.
- Commands: `scripts/apply-fix.sh RH3103 <dir>` and `scripts/apply-fix.sh --diagnostics-only RH3103 <dir>`, LF and CRLF alike; `scripts/compile-fixture.sh` on each fixture (all compile; the top-level one only as an executable).
- The guard contradicts itself today: `/* block */` alone on the line above withholds the fix, `/* two */ /* blocks */` on the same line does not; `private // c` with the type on the next line is fixed, `private` with `// c` on the line between is not.
- No history evidence: the clone is shallow.

Requirements: RH3103-004 demands the fix for these positions. RH3103-005 withholds it for what the reported name **contains** and for a `///` or `/** */` comment **that documents nothing** in front of the name; neither names an ordinary comment, a documenting comment, or a directive in front of it. SHARED-FIX-006 (*Leading trivia*) decides the output: the trivia above stays as written. SHARED-FIX-003 is not touched, because nothing above the name moves.

## Mechanism and candidates

The fix is withheld whenever the leading trivia of the first token of the replaced name holds a directive, disabled text, a comment that is not a `/* */` comment, or a `/* */` comment alone on its line, because the guards for trivia inside the name also read the trivia in front of it.

Dispatch: the trivia kind in the leading trivia of `typeSyntax.GetFirstToken()` (`SyntaxTriviaUtilities.IsCommentTrivia`, `IsDirectiveOrDisabledTextTrivia`). The parent node plays no part in the decision, except that it decides whether a documentation comment documents a declaration (SHARED-COMMENT-001).

## Breaking inputs

Classes: FC-001, FC-002 (the qualifier "contains" is no condition of the guard), FC-003, FC-004, FC-005, FC-016, FC-019, FC-020, FC-021, FC-027, FC-031 (summaries of `CanApplyCodeFix` and `ContainsUnsupportedComment`), FC-034. Matrices: *Trivia in a gap* and *Both sides of a removed token* (only the leading side is open; the trailing side is pinned), *Documentation-comment ownership*, *Parents of the handled node*.

Every row below was run. "Today" is the observed result; "expected" follows from the requirement named. No existing test pins a comment or directive line in front of the name; `FixKeepsTheLinesInFrontOfAFieldTypeThatStartsItsLineAsWritten` pins only whitespace there.

### Members that fail: withheld today, expected fixed with everything above as written (RH3103-004, SHARED-FIX-006)

| # | In front of the name | Input (field without modifier unless stated) |
|---|---|---|
| 1 | `//` line | `// line` / `Nullable<int> _a;` |
| 2 | `/* */` line | `/* block */` / `Nullable<int> _a;` |
| 3 | `/* */` over several lines, ending its line | `/* block` / `lines */` / `Nullable<int> _a;` |
| 4 | `/* */` and `//` on one line | `/* mixed */ // line` / `Nullable<int> _a;` |
| 5 | `///` that documents the member | `/// <summary>` … `/// </summary>` / `Nullable<int> _a;`; also an interface property |
| 6 | `/** */` that documents the member, on its own line | `/** <summary>Doc</summary> */` / `Nullable<int> _a;` |
| 7 | `/** */` that documents the member, on the line of the type | `/** <summary>Doc</summary> */ Nullable<int> _a;` (RH5104 does not report it, so SHARED-FIX-017 does not apply; with `private` behind the comment the fix is offered today); also one that spans lines and ends on the line of the type |
| 8 | `///` behind the code of the line above that documents the member | `int _c; /// <summary>Doc</summary>` / `Nullable<int> _d;` |
| 9 | documentation comment, then an ordinary comment | `/// <summary>Doc</summary>` / `// note` / `Nullable<int> _a;` |
| 10 | comment, blank line, type | `// above` / empty / `Nullable<int> _a;` |
| 11 | comment in another column | `        // wrong column` / `    Nullable<int> _a;` |
| 12 | behind another token of the declaration | `private` / `// c` / `Nullable<int> _a;`; `[Obsolete]` / `// c` / `Nullable<int> _a;` |
| 13 | `/*** banner */` line (an ordinary comment by SHARED-COMMENT-001) | above a parameter |
| 14 | `#region` line | `#region Fields` / empty / `Nullable<int> _a;` |
| 15 | `#pragma`, `#nullable` line | above a field and above a local; also below a `///` summary |
| 16 | `#if` line, name in the active branch | `#if !NEVER` / `Nullable<int> _a;` / `#endif`; also `private` / `#if !NEVER` / `Nullable<int>` / `#else` / `long` / `#endif` / `_a;` |
| 17 | disabled text and `#endif` | `#if NEVER` / `int _never;` / `#endif` / `Nullable<int> _a;` |
| 18 | directive and comment | `#region More` / empty / `// note` / `Nullable<int> _a;` |
| 19 | comment line in a hole of a multi-line raw interpolated string | `{F(() => {` / `// hole` / `Nullable<int> a = 1;` … |

Rows 14 to 18 are the same guard error for directives. A directive **behind** a type that ends its line is already fixed and pinned (`FixKeepsTheDirectivesBehindAFieldTypeThatEndsItsLineAsWritten`), and RH3103-005's reason "a directive cannot move" does not reach one that stays where it is.

Name forms, all failing with `// c` above: `Nullable<int>`, `System.Nullable<int>`, `global::System.Nullable<int>`, `S::Nullable<int>`, `Nullable<int>[]`, and the type argument `Nullable<T<` / `// inner` / `Nullable<int>>>`, where only the inner name may be fixed first and the outer name stays withheld (the comment is inside it, RH3103-005).

Parents, all 24 reported and all withheld with a comment line above: interface property, documented interface property, method, indexer, record parameter, delegate return type, delegate parameter, operator return type behind its modifiers, first parameter, later parameter, parameter behind `ref`, local, local function, `foreach` variable, `typeof`, `default`, first and later type argument, `as`, cast, `new`, tuple element, lambda parameter, `out` variable. Also a using alias target on a line of its own, and the first statement of a file with top-level statements under a `//` header. The parent does not decide, so a selection is enough: field, interface property, parameter (first and later), local, type argument, `typeof`.

Evidence that the output is settled: the same parents with `/* x */ /* y */` above instead (which today's guard lets through) are all fixed today, each comment line byte-for-byte as written, also with a wrong column, trailing spaces behind the comment, and blank lines between; only the documented property stays.

Fix All: several such types in one document (two fields, two parameters) in one application; `FixAllKeepsTheLinesBehindSeveralTypesThatEndTheirLinesAsWritten` covers only the lines behind.

### Members that hold: withheld today and expected withheld (the other side of the boundary)

| # | Input | Why | Existing test |
|---|---|---|---|
| a | `/// nothing` on the line above a parameter or a local; `/** nothing */` on the line above a parameter | documents nothing, RH3103-005 (`Parse`, `Diagnose`) | none found on a line of its own; same line: `DelimitedDocumentationCommentInsideTheAngleBracketsOrInFrontOfTheNameWithholdsTheFix` |
| b | `[Obsolete]` / `/// nothing` / `Nullable<int> _a;` and `private /** c */` / `Nullable<int> _a;` | documents nothing | none found |
| c | `/// <summary>Detached</summary>` / `// between` / `/// <summary>Doc</summary>` / `Nullable<int> _a;` | the first comment documents nothing; the second alone would not withhold | none found |
| d | `S::` / `// c` / `Nullable<int> _a;` and `System.` / `// c` / `Nullable<int> _a;`, also with `#pragma` in place of the comment | the fix replaces the qualifier, so it would drop or move the trivia. For `S::` the **reported** name starts behind the comment, but the **replaced** name contains it | none found for a field on separate lines; `QualifiedNullableGenericWithWrapperCommentDoesNotOfferFix`, `QualifiedNullableGenericWithWrapperDirectivesDoesNotOfferFix` cover the dotted form |
| e | `// above` / `Nullable<` / `// inside` / `int> _a;` | comment inside | none found with both; inside alone: `OwnLineBlockCommentInsideTheFieldTypeIsReportedWithoutACodeFix` |
| f | `// above` / `Nullable<int> /* behind */ _a;` and `// above` / `Nullable</* c */ int> _a;` | comment behind; shared line (SHARED-FIX-017) | none found with both; each alone is pinned |
| g | `/* c */ Nullable<int> _a;` and `/* lines` / `end */ Nullable<int> _a;` | SHARED-FIX-017, not RH3103's guard | none found in front of the name for `/* */` |

Holds and is fixed today: `/* a */ Nullable<int> a` in a hole of a multi-line raw interpolated string (RH5104-002), `private // c` / `Nullable<int> _a;`.

Documentation mode `None`: RH3103-005 states that rows a to c are then treated as ordinary comments, so the fix is offered there. No known host passes `None` to a code fix (`sdd/policy.md`, *Supported inputs*), so this is not a required member; the spec states it, and the test class already has helpers for both modes (`VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed`, `VerifyCodeFixWhereDocumentationIsNotParsed`), so one test costs little.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | must stay: reports every member, correct span |
| Code fix, when it is offered | must change |
| Code fix, what it writes | must stay: already keeps the leading trivia |
| Fix All | not involved (batch over the single fix); test with two such types |
| Formatter | not involved: no phase writes `T?`, and the fix does not call it |
| `Reihitsu.Core` | must stay; `DocumentingCommentUtilities.IsDocumentationOfNothing` already decides "documents nothing" |
| Spec RH3103 | the requirements decide every row; a clarifying example is an internal choice (below) |
| Rule page, resources | not involved; `general-notes.md` speaks only of a comment or directive inside the code to change |
| Tests | must change: new tests; no existing expectation contradicts the change |

## Refuse option

Refuse: keep the fix withheld for a comment or directive line above the type. It costs no production line, but the class is common code, so it would be escalation 9, and it needs a change to RH3103-004 with a reason that does not exist: the fix neither moves nor touches the line. The requested change costs a few lines in one guard of one file, no new type, no new mechanism. Refusing is not recommended.

Narrower: fix only the comments and leave the directives (rows 14 to 18) withheld. Not recommended: same guard, same requirement, and it would leave the next member of the class behind.

Existing helper for the one part of the class that stays withheld: `DocumentingCommentUtilities.IsDocumentationOfNothing` in `Reihitsu.Core`. It gives its verdict also in the mode `None`, where RH3103-005 does not withhold the fix; that difference is a boundary to check, not a reason for a second copy.

Declaring a shape unsupported: no option; the formatter is not involved.

## Output questions

_None._ The issue asks for one where more than one output is possible. None is: RH3103-004 gives `T?`, SHARED-FIX-006 keeps the trivia above as it stands, and RH3103-005 decides which comments withhold.

## Question tables

_N/A._

## Internal choices

1. **Clarify RH3103-005 (or RH3103-004) with one sentence and one example** that an ordinary comment, a documenting comment, or a directive in front of the name does not withhold the fix, and that what counts as inside is the name the fix replaces, qualifier and alias included. Consequence of leaving it out: the spec stays correct but silent on the exact shape that was broken, and "the reported name contains" is literally too narrow for `S::` / `// c` / `Nullable<int>`. Recommendation: add it as a clarification; it needs no change doc. State it by the cause — trivia in front of the replaced name against trivia inside it — not as a list of trivia kinds. Question 14: `no`, the output is the same either way, because RH3103-004, RH3103-005, SHARED-FIX-003, and SHARED-FIX-006 already decide every row.
2. **Include the directive rows in this run.** Recommendation: yes, as members of the same defect, not as an adjacent fix. Question 14: `no` output is in question; the alternative differs visibly, but only by leaving a violation of the unchanged RH3103-004 in place.

## Issue goals

- "The fix is offered for all of them, and the comment line stays as written": keep.
- The issue says the fix is missing for a comment "on the line above the type". Wider in the code (directives; a documenting `/** */` on the line of the type) and narrower in one place: a `///` or `/** */` line above a parameter, a local, or behind an attribute list documents nothing and stays withheld by RH3103-005. The PR should say both.
- Severity is right: no damage, a missing fix on common code.

## Architecture findings

_None._ One guard in one provider. `rg` over the other fixes that read `DescendantTrivia` of a node shows no other that withholds for a comment above the node: RH7004 looks for skipped tokens only (run: a comment line above and a `#pragma` above are both fixed), and RH2001 compares the trivia of input and result.

## Follow-up candidates

_None._
