Role: auditor
Commit: d0f09f3adb5569022dc404633e8ccbc48296ad73
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `b6708279c4e2b8610fb8ce0b88c3afe1c52ae301..d0f09f3adb5569022dc404633e8ccbc48296ad73`. `HEAD` is the audited commit, the tree was clean, `origin/main` (fetched) is the base and is merged. `scripts/lane-check.sh behavior-change`: confirmed. The diff is what the handovers describe.

**The published Playground no longer holds the .NET types file.** Both commits were published from a fresh clone in `/tmp` with the command of `deploy-pages.yml`:

| Published | `dotnet-types.zip` in `wwwroot` |
|---|---|
| base `b670827` | present, 2,976,442 bytes |
| head `d0f09f3` | absent; no `*.zip`, and no text file names it |

The head's publish output was served locally and opened in Chromium, so the trimmed build was run: the first tick showed `Add: total 0` after about 0.5 s with no line; the change doc's `Package`/`Find` example gave `total 0` twice and no line; a shortened version of the example of section 5 gave only `set: total 0`; code without a judged member gave the line of PLAY-021; a syntax error gave the message box alone; unticking removed the notes. No request left the page after it had loaded, and the console held no error.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Analyzer.Test/Design/RH2009MethodsShouldNotExceedTheComplexityLimitRecursionTests.cs`, summary of `OnlyAMethodIsCalledByItsOwnName`; `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests.cs`, summary of `RecursionScoresOnceAndOnlyForDirectSelfCalls` | FC-031 | – | PR-introduced | Two test summaries do not describe the test. The first says that the property and the accessor have "3 each", but the test asserts 6 for the property `Arrow` (three nested `?:`: 1 + 2 + 3) and 3 for the accessor. The second still states the old rule ("a method that calls itself … a member that calls it back"), as the lead-in of the same `Fib` example in RH2009-003 did before repair round 1 reworded it. | First: "6 and 3". Second: name calls by the own name, as the example's lead-in in the spec does now. |

Why text cleanup: both places are XML documentation comments of test methods. The assertions are right, and no compiled behavior, diagnostic, or rule metadata depends on the comments. Members of the class that hold: the summaries of every other added or changed test, of the walker, the judgment, the analyzer, the counter, `PlaygroundComplexity`, and `Home.razor.cs`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is an operator logical (`IsLogicalOperator`) | the kind of one binary expression | the same predicate in `CollectLogicalOperators` and `IsLogicalTreeRoot` | one predicate for the root, the collection, and the visit, so a `&` ends the tree upward and downward alike | ok |
| Is a call by the own name (`IsCallByOwnName`) | the called expression without parentheses and `!`; for a method also the receiver directly in front of the name | RH2009-003, recursion | `this?.Left.M`, `this?[0].M`, `Left?.M(this.M(n))` resolve to the nearest receiver; `(this?.M)(n)` does not count and does not compile | ok |
| Which member has an own name (constructor of the walker) | the declaration the rule judges (`context.Node`) | `MemberBodyUtilities.MemberKinds`, `TryGetInitializer` | methods and local functions only; explicit implementations, accessors, initializers have none | ok |
| The conditional access of a binding (`GetConditionalAccess`) | ancestors up to the one whose `WhenNotNull` holds the binding | its other caller in `FluentChainAnalysisHelper` | body unchanged. The walker reads the result without a null check; 15 malformed fragments and 6,000 random token edits gave no exception | ok |
| Is a judged member shown (`CountAsync`) | the span of the name token among the returned diagnostics, suppressed ones included | the location of the diagnostic (RH2009-006) | the same token on both sides; one tree only | ok |
| When the line of PLAY-021 shows (`GetComplexityLine`) | the finished count | `_isOutputScored` in `CountComplexity` | without a scored output there is no count, so no line | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What counts, and what is recursion | `CognitiveComplexityWalker` | one owner |
| Which members are judged, the limit, what is reported | `MemberBodyUtilities`, the RH2009 analyzer, `CognitiveComplexityJudgment` | one owner each; the Playground holds no copy |
| Which marked code is judged | the compiler, read through the returned diagnostics | no model of it (FC-044) |
| The conditional access in front of a binding | `FluentChainAnalysisHelper.GetConditionalAccess` | reused; no second copy in the analyzer project |
| `bool` or `bool?` | RH8306 `IsBooleanType` alone | the walker's copy is gone; `00-lead.md` plans the two deferred entries |

Decision 12, judged: the internal constructor makes the analyzer report every judged member, and only the Playground calls it. The public constructor, which every host uses, reports on `IsReported` alone. Asking the compiler's own filter is better than the alternative, a model of that filter in the page.

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `LogicalOperatorSequencesAreCountedPerTree`, `SequencesOfLogicalOperatorsAndPatternCombinatorsExample` | `&`, `\|`, `^` score nothing and separate trees | another number in the message | `VerifyComplexity`, exact message | ok |
| `OnlyAnInvocationByTheOwnNameIsRecursion`, `ReceiverOfACallByTheOwnNameDecidesWhetherItIsRecursion`, `CallByTheOwnNameCountsWhereverItStands` | name and receiver alone decide | 3 for 4, or 4 for 3 | same; limit 1, so both sides are reported with their number | ok |
| `CallsByTheOwnNameExample`, `CallOnAnotherInstanceExample`, the tests on local functions, explicit implementations, extensions, spellings | the examples and special members of RH2009-003 | a missing, further, or different diagnostic | same | ok |
| `OnlyAMethodIsCalledByItsOwnName` | properties and accessors have no own name | 7 for 6, or 4 for 3 | same | ok; summary: finding 1 |
| `LongAndDeepExpressionsAreCounted` | deep input is counted | an exception or another number | no time bound; cost checked below (FC-046) | ok |
| The tests of RH2009-008 | no declaration elsewhere changes the number | numbers that differ between rows | `VerifyUnresolvedComplexity`, compiler errors ignored on purpose | ok |
| `NotesAppearWithoutALoadAndWithoutALine` | no load, no line | a recorded request, or a line in any rendering | `PlaygroundSite` records what a registered `HttpClient` sends; the published page confirms it | ok |
| `AccessorCoveredByAMarkHasNoNotes`, `AccessorThatNoMarkCoversHasNotes`, `SpecExampleMarked…` | notes exactly where RH2009 judges | a note, or none, on the other side | exact notes and line | ok |
| `PartsOfAMemberMatchByTheTypesOfTheirParameters`, `SpecExamplePartialMembers…`, `MarkOnThePartWithTheBodyLeavesNoNotes`, `TypesWithAKeywordAreKnown` | the boundary of PLAY-022 | notes on the other side | exact notes and line | ok |
| `TotalsAreTheNumbersOfRH2009` | the page agrees with the rule | a differing pair of line and total | `ComplexityReference` runs the public analyzer | ok |

Visible output is decided: every changed expected value follows answers 1 to 6, the unchanged tree rule (decision 4), an answered pattern (decisions 2 and 8), or the unchanged PLAY-021 (decision 5). The rule page follows answers 2 and 3. `SuppressedMemberKeepsItsNotes` pins today's output.

Also run, with a throwaway program on the page's counter: the totals of all 18 code blocks of `cognitive-complexity.md` equal the ones its comments state. 25 parameter types that both parts of a marked `partial` method write alike (`int?`, tuples, arrays, pointers, function pointers, undeclared types) show no notes.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-016, FC-023, FC-024, FC-025, FC-027, *Parents of the handled node*, *Picking the last element* — reach the change; traced and covered as above, no failing member.
- FC-015, FC-044 — *Policy ownership*.
- FC-046 — reaches the change; the counter took 0.1, 0.3, 0.5, and 1.2 s for 1,000 to 8,000 members, and 15 to 59 ms for 100 to 400 links or nested arguments of `this?.M(…)`. Linear; no recursion deeper than on `main`.
- FC-031 — finding 1.
- FC-017, FC-033, FC-034, FC-035 — the values come from the spec's examples and the answers; the tests failed on the unchanged code for the stated reasons (04).
- FC-032 — the cleaner's Release results are on the final production code; later commits change Markdown only.
- FC-037 — no text-only claim.
- FC-004 to FC-014, FC-018 to FC-022, FC-026, FC-028 to FC-030, FC-036, FC-038 to FC-043, *Both sides of a removed token*, *Trivia in a gap*, *Tokens that touch*, *Documentation-comment ownership*, the anchor, directive, and tab matrices — no code fix, formatter phase, rewrite, rename, or unsupported shape is touched.
- FC-045, *Converted type and declared type* — the rule reads no type any more.

Check 11: outside its scope (an analyzer's analysis and the page), and the change is a net deletion in production code.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
