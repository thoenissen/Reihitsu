Role: auditor
Commit: 7d61cacff4da82fc6d9f84f9553cd46a1a159c99
Verdict: #973: findings; #1298: pass; #1300: pass; #1350: pass; #1452: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#973

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Analyzer/Rules/Performance/RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer.cs`, `IsStringExpression` (now `TypeInfo.Type` instead of `ConvertedType ?? Type`), used by the head check in `OnAddExpression`, by `IsNestedInsideLargerStringConcatenationChain`, and by `EnumerateChainSegments` | FC-001, FC-003 | – | undecided output | The head check moved from the converted type to the own type. That adds the chains whose own type is `string` and whose converted type is not, which answer 2A decides. It also removes the chains whose converted type is `string` and whose own type is not, and nothing decides that. No change doc lists it, no maintainer answer covers it, and no test pins either side. Counterexample, built with the harness on `main` (af11578) and on this head: `string M(dynamic d, string name) { string s = "a" + d + "b"; return "Hello " + d + "!"; }` and `string N(dynamic d, string name) => name + ", " + d;`. `main` reports all three chains, this head reports none. In `string t = "a" + name + "b" + d;`, `main` reports the whole chain and this head reports only the sub-chain `"a" + name + "b"`, so the location changed. The members that fail are a `dynamic`-typed chain converted to `string` by an assignment, a `return`, or an expression body (lost), and a `dynamic` chain with a leading `string` sub-chain converted to `string` (moved to the sub-chain). The same mechanism also drops a chain whose own type is a user type with an implicit conversion to `string` (`foo + "a" + name`, with `Foo operator +(Foo, string)` and `implicit operator string(Foo)`). That belongs to the user-defined-operator class that decision 4 ruled rare. Members that hold: a `dynamic` chain converted to `dynamic`, to `object`, or passed to a dynamically bound call is unreported on both sides; `dynamic x = "a" + name + "b"` is newly reported, which falls under RH1003-001's "whatever type the chain is then converted to" (2A); every `string`-typed head is unchanged or decided by 2A. | Decide the `dynamic` member as an output question, either (A) not reported, recorded in the change doc's visible output changes and in RH1003-001's coverage, or (B) `main`'s output kept. In both cases, add a test on the "own type is not `string`, converted to `string`" side of the head condition (FC-003). |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Chain head is a string addition | own type (`TypeInfo.Type`) of the outermost `AddExpression` | `IsNestedInsideLargerStringConcatenationChain` (own type of the parent addition), and `EnumerateChainSegments` (own type of each nested addition) | All three call the one `IsStringExpression`, so their spans and boundaries agree. The boundary itself moved for a head whose own type is not `string` but whose converted type is | finding #1 |
| A nested addition is flattened | parentheses unconditionally, then a `BinaryExpression` of kind `AddExpression` whose own type is `string` | RH1003-005 "with or without parentheses"; `VerifyDoublyParenthesizedIntegerAdditionIsOnePart` | agree | ok |
| Constant chain is skipped (RH1003-002) | `GetConstantValue` of the head; per-segment constant check over the new segments | unchanged | A non-`string` addition segment is judged constant as a whole, as before | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| "string addition" of a concatenation chain | `rg -ln "SyntaxKind.AddExpression" src \| xargs rg -ln System_String`: only `RH1003…Analyzer.IsStringExpression` | single owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySpecExampleOfChainConvertedToObjectIsReported`, `VerifyChainConvertedToOtherTypeIsReportedInEveryParent`, `VerifyTwoPartConcatenationConvertedToObjectIsIgnored` | A `string` chain is reported whatever it is converted to; two parts are never reported | A missing or extra diagnostic, or a span other than the whole chain | `Verify` with positional markup `{\|#n:…\|}`, exact spans and count | adequate for the `string` side; the other side of the boundary (own type not `string`, converted to `string`) has no test (#1) |
| The RH1003-005 tests (`…TwoPartChainsWithNonStringAddition…`, `…IntegerAddition…`, `…CharacterAddition…`, `…OtherNonStringTypes…`, `…DoublyParenthesized…`, `…MultiLine…`, `…ChainWithTwoNonStringAdditions…`, `…NestedStringAdditionWithCharacterIsFlattened`) | A non-`string` addition is one part; a `string` addition is flattened | Any diagnostic on a two-part chain, or none on a three-part chain | same | adequate; both sides of the nested-type condition are pinned (FC-003) |

### Failure classes dismissed
- FC-004, FC-005, FC-019 to FC-023, FC-025, FC-026, FC-029: the rule rewrites nothing and reads no trivia.
- FC-006 to FC-009, FC-018, FC-030, FC-043: no code fix (`Code fix: None`, and `VerifyNoCodeFixIsOffered` stays).
- FC-010 to FC-014, FC-028, FC-038 to FC-042: no formatter phase and no unsupported shape. RH1003 judges content that the formatter keeps.
- FC-015: single owner (above).
- FC-024: no member-kind dependence.
- FC-027: the parent axis (return, arrow, `yield`, lambda, initializer, argument, parentheses, conversions) is covered by `VerifyChainConvertedToOtherTypeIsReportedInEveryParent`. The multi-line form is covered.
- FC-031: the summaries of `IsStringExpression` and `EnumerateChainSegments` describe the new code.
- FC-032, FC-033 to FC-035, FC-037: the expected values come from the accepted spec, and nothing is text-only.
- FC-036: no rename. FC-044: the own type is read from the semantic model, not modelled.

### Architecture findings
_None._ Finding #1 is one predicate with one owner, and its moved boundary is not a structural cause.

### Hints
- On the user-defined member of #1 (`foo + "a" + name`, own type `Foo`, converted to `string`): `main` reports it and this head does not. If the lead treats it under decision 4 (user-defined operators are rare), it needs no test. It should still be named in the change doc if the `dynamic` member is recorded there.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1298

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Message has no text | the message argument expression, after parentheses and `!` at every level of the recursion | SHARED-DIAG-005 (parentheses, `!`, `throw` branch or arm); the private walks in `RH1001…Analyzer` and `EqualityComparerArgumentUtilities` | The SHARED-DIAG-005 members agree. The others add their own rule's extras (casts, constant condition), which SHARED-DIAG-005 does not demand | ok |
| `string.Empty` | `MemberAccessExpressionSyntax` or `IdentifierNameSyntax` that binds to an `IFieldSymbol` named `Empty` on `System.String` | SHARED-DEBUG-002 spellings (`string`, `String`, `System.String`, `global::`, `using static`); a user field `Strings.Empty` is excluded | agree | ok |
| No value on any path | `Combine` and `ClassifySwitchExpression`: `null` (no value) defers to the other branches; all-`null` gives "has text" | SHARED-DEBUG-003 last sentence (decisions 3 and 7) | agree; a zero-arm `switch` also gives "has text" (constructed: compiles, unreported) | ok |

Also constructed and run on this head: `flag ? string.Empty : throw …` (reported), `value switch { 1 => string.Empty, _ => throw … }` in `Debug.Fail` (reported), and `flag ? null : default` (reported). `true ? string.Empty : "x"` and `(string)string.Empty` are not reported; the spec leaves both unspecified (02-skeptic, internal choices; SHARED-DIAG-005 names no cast).

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| SHARED-DIAG-005 transparency | `DebugMessageTextAnalysisUtilities.SkipTransparentWrappers`/`Classify` (new), `RH1001…Analyzer` (lines 164–284), `EqualityComparerArgumentUtilities.IsFrameworkDefaultEqualityComparerExpression` | three owners. Accepted by decision 5 (narrow fix, unification is follow-up F3). The new copy covers every SHARED-DIAG-005 member and is pinned by tests for parentheses, `!`, and `throw` in a conditional and in a `switch` |
| "message without text" | `DebugMessageTextAnalysisUtilities.IsMessageWithoutText`; the callers are RH2006 and RH2007 only (`rg IsMessageWithoutText`) | single owner |
| `string.Empty` detection | `rg -n "IsStringEmpty\|StringEmpty" src`: only the new `IsStringEmptyField` | single owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH2006 `VerifySpecExampleOfStringEmptyMessageIsReported`, `VerifyStringEmptyMessageIsReportedHoweverWritten`, `VerifyStringEmptyIsJudgedOnlyAsTheMessageArgument`; RH2007 counterparts | `string.Empty` as the message, however written, is reported, and as the detail message it is not | A missing diagnostic, or one on the detail-message call | `Verify` with positional markup (whole invocation span), exact count | adequate |
| `VerifyOtherFieldsAndValuesDerivedFromStringEmptyAreNotReported` (both rules) | Only the `System.String` field counts | A diagnostic on `Strings.Empty`, `.Trim()`, or `nameof` | `Verify`, no diagnostics | adequate (FC-003 other side) |
| `VerifySpecExampleOfConditionalsWithoutTextIsReported`, `VerifyConditionalWithoutTextIsReportedInEveryForm`, `VerifySwitchExpressionWithoutTextIsReportedInEveryForm`, RH2007 `VerifyConditionalsWithoutTextAreReported` | Every path without text is reported, through wrappers, nesting, `throw`, and `when` | A missing diagnostic | same | adequate |
| `VerifyConditionalWithOnePathWithTextIsNotReported`, `VerifyConditionalWithoutValueOnAnyPathIsNotReported` | One path with text, or no value on any path, is not reported | Any diagnostic | same | adequate; both sides of the "no value" boundary are pinned |

### Failure classes dismissed
- FC-004 to FC-014, FC-018 to FC-023, FC-025, FC-026, FC-028 to FC-030, FC-038 to FC-043: no rewrite, no code fix, no formatter, no unsupported shape.
- FC-024, FC-036: no member kinds, no rename.
- FC-027: the parent axis is the argument only. Named argument, overloads with detail, nesting, and both wrappers are covered.
- FC-031: the summaries of `IsMessageWithoutText`, the private helpers, and both `ShouldReport` methods describe the new code. The rename removed the stale name `IsConstantMessageWithoutText` (`rg` finds none).
- FC-032 to FC-035, FC-037: the expected values come from the spec examples, and nothing is text-only. FC-044: binding is read from `GetSymbolInfo`, not modelled.

### Architecture findings
_None._ The three SHARED-DIAG-005 copies cause no defect in this run's output. They are follow-up F3 (decision 5).

### Hints
_None._

### Follow-up candidates
_None new._ F2 and F3 in `00-lead.md` stand.

## thoenissen/Reihitsu#1300

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which method symbols are judged | `MethodKind` `Ordinary` or `ExplicitInterfaceImplementation` | local function and anonymous function syntax actions; the remaining `MethodKind`s cannot be `async` (02-skeptic, CS0106) | agree | ok |
| Location | `symbol.Locations` (the identifier after the explicit-interface specifier) | RH2002-005; `VerifyAsyncVoidExplicitImplementationOfQualifiedInterfaceIsReportedOnIdentifier` | agree | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| `MethodKind` filter for async void | `rg -n "MethodKind.Ordinary" src/Reihitsu.Analyzer`: RH2002 (and an unrelated region-placement base) | single owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyAsyncVoidExplicitInterfaceImplementationsAreReported`, `…InEveryContainingTypeAreReported`, `…OfStaticVirtualMemberIsReported`, `…OfQualifiedInterfaceIsReportedOnIdentifier` | Every async void explicit implementation is reported on its identifier | A missing diagnostic or a span on the specifier | `Verify`, positional markup on the identifier | adequate |
| `VerifyTaskReturningAndSynchronousExplicitInterfaceImplementationsAreNotReported` | Task-returning or non-async explicit implementations are not reported | Any diagnostic | same | adequate (FC-003 other side) |

### Failure classes dismissed
- FC-004 to FC-014, FC-018 to FC-023, FC-025 to FC-030, FC-038 to FC-043: no rewrite, no fix, no formatter.
- FC-024: covered (explicit, `static abstract`/`static virtual`, struct, record, interface DIM, generic interface).
- FC-031: the summary of `OnMethodSymbol` names both kinds.
- FC-036, FC-044: not applicable. The `MethodKind` is read from the symbol.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1350

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Suppression attribute type | `ContainingType.ToDisplayString()` of the bound or candidate constructor, two full names | RH8501-001 (polyfills bind by full name; another namespace does not) | agree | ok |
| Justification states no reason | the whole constant value: `IsNullOrWhiteSpace`, or ordinal membership in the 14-entry set | RH8501-002 and RH8501-004 ("exactly", "ordinally", no folding) | agree | ok |

The 14 strings in `_placeholderJustifications` are NFC and match, code point for code point, the `Pending` targets of `src/Features/Core/Portable/xlf/FeaturesResources.<lang>.xlf` at dotnet/roslyn `e164690274becbc5c503382ad1897efc21012bf2`, which I fetched. `<En attente>` and `<보류 중>` carry U+0020, not a no-break space.

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Suppression attribute types; placeholder texts | `rg "SuppressMessageAttribute" src`, `rg "Pending" src --type cs`: only RH8501 | single owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySuppressionsWithoutJustificationAreReportedHoweverWritten` (extended), `VerifyUnconditionalSuppressionsWithoutJustificationAreReportedHoweverWritten`, `VerifySourceDeclaredUnconditionalSuppressionWithoutJustificationIsReported` | Both types are reported however written; another type is not | A missing diagnostic, or one on `Other.…` | `Verify`, positional markup on the name | adequate |
| `VerifySpecExampleOfPlaceholderJustificationIsReported`, `VerifyEveryPlaceholderTranslationIsReported`, `VerifyOnlyTheExactPlaceholderIsReported`, `VerifyPlaceholderOnAttributeOfAnotherTypeIsNotReported` | Exactly the 14 values are placeholders, compared ordinally | A diagnostic on a case, white-space, or embedded variant; a missing translation | same | adequate (both sides, FC-002/FC-003) |

### Failure classes dismissed
- FC-004 to FC-014, FC-018 to FC-030, FC-038 to FC-043: no rewrite, no fix, no formatter, no member-kind or literal rewriting.
- FC-031: the summaries of `IsSuppressMessageAttribute`, `IsJustificationWithoutReason`, and the field describe the new code.
- FC-040: the rule reads no comment, and the documentation-mode tests stay.
- FC-044: the attribute type is read from binding.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1452

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A directive opens a block | `\G(?<name>@(?:code\|functions))\s*\{` at an `@` that `StartsLine`, after the shared `@*`, `<!--`, and `@@` skipping | RH2109-001 and RH2109-004, SHARED-DIAG-003 | Both names share one pattern and one reading. `@functionsX`, `@function`, and no brace do not match | ok |
| Reported span | the `name` group (5 or 10 characters) | RH2109-003 | agree | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Razor directive reading | `FindBlockDirectives` only; the old names `_codeDirectivePattern` and `FindCodeDirectives` are gone | single owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| New `@functions` tests and the five changed tests | `@functions` is reported where `@code` is, on 10 characters; not as text | A missing diagnostic, a 5-character span, or a diagnostic on text | `RazorFunctionsBlockSpan` (`WithSpan` column + 10, message from the resource) | adequate; CRLF, tab indentation, and the mixed `@code`/`@functions` file are covered |
| Title and message (9A) | The title equals the page heading and the README row | A drifted text | the existing `AnalyzerPackageMetadataTests` | adequate (`coverage-first.md`) |

### Failure classes dismissed
- FC-004 to FC-014, FC-018 to FC-030, FC-038 to FC-044: no C# rewrite, no fix, no formatter. The `Regex` keeps `InfiniteMatchTimeout` with one quantifier, as its comment states.
- FC-031: the class summary, the field summary, and the finder summary name both directives.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

### Scope
- Head `7d61cacff4da82fc6d9f84f9553cd46a1a159c99` is checked out, and the tree is clean. `origin/main` is `af11578c40985d76222a1bfc99dedb4eb8c5c6b7` after a fetch, and it is an ancestor of the head.
- This is a full audit, the first of the run.
- The diff against the base (outside `sdd/work/`) has 33 files. Production: RH1003, RH2002, RH2006, RH2007, RH2109, RH8501, `DebugMessageTextAnalysisUtilities`, the resx, and the package README. Plus six test files, five rule pages, five specs, `requirement-ids.txt`, and five change docs. This matches 01 to 07.

### Checks
- Check 9, scope: no edit outside the run's issues.
- Check 10, visible output: every changed expected value and rule page is covered by answers 1A to 9A or decisions 3 and 7, apart from the output in #1, which no test asserts. The RH2002 and RH8501 page changes are listed under the change docs' visible output changes that the batch confirmed. The RH1003 `IComparable`, `ReadOnlySpan<char>`, and `dynamic`-target conversions fall under 2A's "whatever it is assigned or passed to".
- Check 11: no special case serves a rare class. The placeholder list is 7A.
- Check 8: no `TODO`, no tracker number in source (`git diff … | grep`), and no stale method name.

### How the evidence was gathered
- I statically traced all seven production files.
- I ran constructed fixtures through the spec author's harness (`/tmp/claude-0/-home-user-Reihitsu/053b13c2-8d7a-57e0-96ab-80d0ea3e48f9/scratchpad/harness/run.cs`) on this head. I ran them through a copy of the harness pointed at a temporary `git worktree` of af11578 (since removed) for `main`.
- The fixtures are under `/tmp/claude-0/-home-user-Reihitsu/053b13c2-8d7a-57e0-96ab-80d0ea3e48f9/scratchpad/aud/` and `/tmp/claude-0/-home-user-Reihitsu/053b13c2-8d7a-57e0-96ab-80d0ea3e48f9/scratchpad/aud2/`. All compiled, because the harness reports compiler errors and none appeared.
- I re-ran no repository test and relied on the cleaner's build and the roles' focused runs.
