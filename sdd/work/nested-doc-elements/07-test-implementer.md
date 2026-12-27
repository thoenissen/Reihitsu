Role: test implementer
Commit: 697ab61
Verdict: tests written

One cost test corrected; no Core test added, because existing tests already pin every behavior of `GetLaidOutElements`. Production code is unchanged.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalysisCostTests.NestedElementsAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | Passes |

### Worklist 1: the nesting cost test

The committed input was `<para>` inside a plain `<remarks>`, not the one its summary and `05-test-implementer.md` describe. It is now `<b>` inside `<remarks xmlns="urn:x">`, as described there; the summary also says why the names are those of an inline element. Sizes are unchanged (1000 and 8000).

Checked with disposable variants of the analyzer in a copy outside the repository. The bound is 20; the values are the lower of the processor and the wall-clock ratio, one run each. A failing test stops at LF.

| Analyzer | Nested | Siblings |
|---|---|---|
| Current implementation, repository | passes: 6.0 (LF), 3.6 (CRLF) | passes: 5.1, 4.8 |
| Current implementation, copy | passes: 3.4, 4.3 | passes: 4.8, 4.4 |
| Whole comment checked per element (`IsLeftAsWritten`) | fails: 74.6 | fails: 49.1 |
| Ancestors read per element for the namespace | fails: 47.1 | passes: 5.3, 4.3 |
| Ancestors read per element for the namespace and `<code>` | fails: 56.3 | passes: 5.3, 4.3 |
| Ancestors read per element for `<code>` alone (not named in `05`) | fails: 38.2 | passes: 5.1, 4.1 |

- Reading ancestors costs next to nothing for siblings, so only the nested test can notice it.
- With the whole comment checked per element, the nested test takes 3 min 33 s to fail. That is below the 10-minute hang timeout; the passing test takes about 3 s. A first run of this variant was cut off by a 110 s limit of my own command and gave no result; the values above are from a complete second run.

### Worklist 2: `DocumentationCommentUtilities.GetLaidOutElements`

Each behavior was broken on its own in the copy, and the existing documentation tests of the formatter (2429) and the RH8307 and RH8310 tests (180) were run against it. Unchanged, all pass. Every break fails at least one formatter test, which reaches the method through its two callers in `DocumentationCommentFormattingPhase`:

| Behavior broken | Pinned by (examples; formatter test classes) |
|---|---|
| Document order | `DocumentationAdjacentElementTests.ElementBehindATagInAnotherCasingIsSeparatedLikeEveryOther` |
| Elements of one tag are included | `DocumentationAdjacentElementTests.ElementThatConsistsOfOneTagCountsLikeEveryOther` |
| Text and other nodes are left out | `DocumentationElementTagLayoutTests.BlockFormBelowAStartTagThatSpansLinesIsLeftAlone` |
| Inline elements are left out | `DocumentationAdjacentElementTests.ElementBehindAnInlineElementStaysOnItsLine` |
| Elements inside an inline element are included | `DocumentationInlineElementTests.ElementInsideAnInlineElementIsJudgedOnItsOwn` |
| Elements inside `<code>` are left out | `DocumentationCodeElementTests.ElementsInsideACodeElementStayAsWritten` |
| The `<code>` element itself is included | `DocumentationAdjacentElementTests.CodeElementAndPrefixedElementCountLikeEveryOther` |
| `code` in any casing | `DocumentationCodeElementTests.SampleInsideACodeElementInAnotherCasingStaysAsWritten` |
| `<code>` in an XML namespace is no code element | `DocumentationCodeElementTests.ElementInsideAPrefixedCodeElementIsLaidOut` |
| The default namespace is handed down | `DocumentationInlineElementTests.ElementInADefaultNamespaceIsNoInlineElement`, `DocumentationCodeElementTests.NamespaceCountsForACodeElementInAnyCasingAndFromAnElementAroundIt` |

The decisions it is built from (`IsInlineElement`, `IsInDefaultNamespace`, `IsInXmlNamespace`) have direct tests in `DocumentationCommentUtilitiesTests`. Its cost on deep nesting is pinned by `DocumentationElementNestingCostTests` and the RH8310 cost tests.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- **Direct Core tests of `GetLaidOutElements`**: the table above; the tests that pin it are in `Reihitsu.Formatter.Test`, so a run of `--project core` alone does not notice a break.
- **A `null` comment**: the method has no guard and documents no exception, and neither caller passes `null`.

## Commands

```shell
scripts/test.sh --project cost --filter "FullyQualifiedName~RH8310"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Documentation"
scripts/test.sh --project architecture
```

In the repository, the cost tests (2) and the architecture tests (368) pass. The formatter and analyzer tests ran only in the copy. `timing.log` holds the runs of the copy as well, the deliberately failing ones included.

## Follow-up candidates
_None._
