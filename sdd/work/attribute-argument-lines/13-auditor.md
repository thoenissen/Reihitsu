Role: auditor
Commit: ca0d52a84c65eb0a1691d4e0331925ced05ddd6a
Verdict: pass, text cleanup

## Scope

Full audit of `ca0d52a84c65eb0a1691d4e0331925ced05ddd6a` against `origin/main` `b919c8afdbfbcbd3784a109e9615396d356b775f`, which `git ls-remote` confirms and the head contains. The spec checker's commit a1fa249 landed meanwhile and adds only `12-spec-checker.md`. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Why text cleanup: the one finding is two comments. They reach no compiled behavior, diagnostic, or rule metadata; the code below them behaves as specified for the inputs the comments rule out (below).

What I ran, with disposable fixtures outside the repository:

- 691 fixtures: 14 places of an attribute (method, parameter, next to a second attribute, type parameter, assembly, field, accessor, and a lambda in a `for` header, a tuple, an interpolation, a raw interpolation, a call, a conditional expression, a query) times about 50 argument lists, all under LF and CRLF.
  - `apply-fix.sh RH5127`: 1202 arms fixed, each in one iteration, 116 no fix offered, 56 no diagnostic, 8 parse errors (directives inside a one-line interpolation), 0 not converged, 0 no progress, 0 invalid results, 0 line-ending drift. LF and CRLF results are equal.
  - `apply-fix.sh RH5126`: 112 arms fixed in one iteration, every other arm without a diagnostic or a parse error.
  - `format.sh`, twice: the second pass changes nothing. Neither rule reports any formatted file; the 42 files the formatter refuses as unsupported are the only ones that keep a diagnostic.
  - Formatting the fix results gives the same text as formatting the inputs, for all 629 but 11 fixed files; the 11 are fields with a comment or a directive, which the formatter refuses.
- Attribute argument lists nested in each other, see finding 1.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Analyzer/Rules/Layout/RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer.cs`, lines 104-106; `tests/Reihitsu.Analyzer.Test/Formatting/WrappedListAnalysisCostTests.cs`, summary of `AnAttributeArgumentWithADeepNestingIsAnalyzedInLinearTime` | FC-031 | – | PR-introduced | The comment says that attribute argument lists nest in each other only in a file with malformed syntax, and the summary that an attribute argument list cannot hold another attribute, because the parser reads none there. Both are false for the type parameter of a local function: `[A((Action)(() => { void L<[A(1, 2,⏎3)] T>() { } }), 2)]` parses without a syntax error (only CS0182, a semantic error), and RH5127 reports both lists. Members checked: an attribute on a lambda, a lambda's parameter, a lambda's return value, an anonymous method's parameter, a local function, its parameter, and its return value all give syntax errors, as the comments say; only the type parameter does not | Say that such lists nest only in a file that does not compile, and drop the claim about the parser. No code change: the behavior is right |

Behavior behind finding 1, so nobody has to check it again: single fixes of two and of three nested lists converge, a throwaway test (removed) passed for one Fix All over two nested lists under LF and CRLF, and RH5126 fixes a nested pair. At nesting depth 8, 11, and 14, RH5127 takes as long as RH5118; at depth 50 the run does not finish for either of them, with no line break in the list at all, so the rule is not what limits the depth.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5126 reports: a line break, and no comment or directive, between `(` and the first argument | Trailing trivia of `(` and leading trivia of the first token | FMT-BREAK-012, third bullet, in the formatter | Same gap, same trivia; the formatter keeps exactly the arguments the rule skips | agrees |
| RH5127: two arguments share a line | Both gaps around the comma, by `AreSeparatedByEndOfLine` | The formatter's judgment of a multi-line list | No formatted fixture is reported. The silent shapes the formatter still changes are those RH5127-001 and RH5127-002 name (P11) | agrees |
| RH5127: an argument holds a line break | From the argument's first through its last token: the gaps, and the text of each token, so a raw, verbatim, or interpolated string counts and the text of a delimited comment does not | `SyntaxNodeUtilities.IsPartlyWrapped` of RH5102 and RH5109 | Differs on purpose; RH5127-001, RH5127-002, and the changed summary of `IsPartlyWrapped` say how | justified |
| Silence in a file with a syntax error | The whole tree | RH5118, RH5124, RH5125 | Same cache, same verdict | agrees |
| The fix is withheld | `MayLayOutAroundArguments`: every gap between the direct children of the list and the leading trivia of `(`; not the inside of an argument, nor the trailing trivia of `)` | The gaps `FormatAroundPartsAsync` lays out; SHARED-FIX-010 and SHARED-FIX-017 in addition | The same helper pair as RH5118 and RH5125. Comments inside an argument in the fixtures were kept, or the fix was withheld | agrees |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Layout and parts of an argument-list fix | `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, `GetArgumentParts` | one owner, reused |
| Guard of that fix | `ConstructPartsCodeFixUtilities.MayLayOutAroundArguments` | one owner, reused |
| Line break between two tokens; trivia that holds a token off a line | `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`, `WouldJoinAcrossUnjoinableTrivia` | one owner each, reused |
| Partly wrapped list | `SyntaxNodeUtilities.IsPartlyWrapped` (RH5102, RH5109); the RH5127 analyzer for attributes | two readings, which the maintainer's answers 2A and 3A require and both places name |
| Layout and guard as stated in the specs | RH5127-004 and RH5127-005; RH5126-004 and RH5126-005 refer to them | one statement for the new rules; the older copies are the cleanup in `00-lead.md` |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Report and no-report tests of both rules | Exactly these places are reported, on this span | A missing, extra, or moved diagnostic | `Verify`, `VerifyInEveryDocumentationMode` | as strong as the requirement; both sides of each boundary |
| Fix tests of both rules | Exact text after one application, LF and CRLF, single and Fix All | Any other text, a second iteration | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| Withheld-fix tests, 14 kinds of trivia in every gap | Reported, no action | An offered action, a lost diagnostic | `VerifyNoCodeFixIsOffered` | adequate |
| `FixAllKeepsTheListsWhoseFixIsWithheld` | Fix All changes only what has a fix | A changed withheld list | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | adequate |
| Formatter tests of both rules | The formatter's output is exact and not reported | A diagnostic or a second-pass change | `VerifyFormatter` | adequate |
| Cost tests | Time grows linearly with the arguments and with the depth of an argument | A ratio above the bound | `AnalysisCostVerifier`, `LinearCostVerifier` | adequate; the summary of one is finding 1 |
| `FileWithASyntaxErrorIsNotReported` | Silence with an error elsewhere, a report without it | A report beside the error | `Verify` | adequate, both sides |

Expected values of visible output: each follows from the maintainer's answers 1A, 2A and 1A to 5A, from a requirement the change leaves as it is (FMT-BREAK-099 and FMT-BREAK-100 for a `for` header and a tuple, SHARED-FIX-006 for a second attribute, SHARED-FIX-017), or from the change doc. Nothing is undecided.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-005, FC-019, FC-020, FC-021: traced in *Guard scope*; the matrix *Trivia in a gap* is covered by the tests for every gap.
- FC-004, FC-006, FC-022: the fix moves whole arguments through the existing entry point; no fixture lost a comment, directive, or literal, and no result has a new compiler error.
- FC-007, FC-008, FC-009: one iteration per list, no action without a change, Fix All also on nested lists and on two lists in one attribute list.
- FC-010, FC-011, FC-012, FC-028: no formatter phase or entry point changes.
- FC-013, FC-014: no formatted file is reported; FMT-BREAK-012, FMT-BREAK-013, and FMT-BREAK-059 own the layout.
- FC-015, FC-016, FC-044: see *Policy ownership*; RH5118, RH5124, and RH5125 are unchanged, and no guard models another component's result.
- FC-017, FC-033, FC-034, FC-035: exact text, both line endings, the issue's shapes as written, values from the spec.
- FC-018, FC-036, FC-045, FC-023, FC-024, FC-025, FC-029: no rename, type, identifier, member kind, or key/value layout is read.
- FC-026: `RH5127` *Equal arguments*; the providers find the list by the span of the diagnostic.
- FC-027: 14 places, one-line and multi-line arguments, and nested lists.
- FC-030: only the list changes; the code of each argument is a part.
- FC-031: finding 1. The other changed summaries match the code.
- FC-032: no compiled file changed after the cleaner's run.
- FC-037: no text-only claim is made. FC-038 to FC-043: no shape is declared unsupported or checked anew; the guard asks `FindUnsupportedSyntax` about the node the fix formats.
- FC-046: each analyzer walks each argument once; nesting as in finding 1.
- Matrices that do not apply: *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Converted type and declared type*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves*, *Tab width across formatter phases*. *Picking the last element*: RH5126 picks the first argument; one, two, and three arguments are tested.

Checks 7, 9, and 11: no production code serves only a rare input, no edit lies outside the run, and the two providers follow the pattern of the RH5118 provider with the shared helpers.

## Architecture findings

_None._

## Hints

- No test holds an attribute argument list nested in another one (*Parents of the handled node*, *Nesting*), because `05-test-implementer.md` rests on the statement of finding 1. Such code never compiles (CS0182), and the behavior holds as shown, so this is no finding.

## Follow-up candidates

_None._
