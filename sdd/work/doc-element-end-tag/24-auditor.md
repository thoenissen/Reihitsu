Role: auditor
Commit: 24a8170978a917ef36e77225d802db3b8aa55952
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta `fa99e59..24a8170`, against 17-auditor.md. `origin/main` is `c0c1e29392e856cfdf1bf42682351c0591f0f386` (`git ls-remote`), an ancestor of the head. `1b6dd91`, committed meanwhile, touches only `sdd/work/`. The delta is what 18 to 22 describe: two production files, two test files, one sentence with its reason in the spec, the same sentence in the change doc. Scope did not grow. `scripts/lane-check.sh behavior-change`: confirmed.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Members 3 and 4 repaired and tested; member 5 excluded in FMT-DOC-019. What the exclusion's wording leaves open is finding 3 |
| 2 | closed | `<returns>`, `endOfLine` in three methods, and the summary of `NormalizeDocumentationComment` name the separation |

Run, all outside the repository, with a build of `fa99e59` next to the head:

- 1200 generated comments with start and end tags that span lines, nested, without `<summary>`, LF and CRLF. Checked: end tag, moved first line, and separated element have the indentation FMT-DOC-019 and FMT-DOC-020 give them; no element half-wrapped; adjacent elements separated exactly when one spans lines; text unchanged apart from white space. `fa99e59`: 145 end tags, 93 first lines, 6 separated elements wrong. Head: none. CRLF gives the same text as LF.
- 4200 more with `<summary>`, LF, two thirds of them with many wrapped tags. Head: deviations only for elements that start on the last line of a wrapped start tag around a nested `<summary>`, the class of member 5 and finding 3.
- Second pass over all of them: 0 files changed.
- `scripts/apply-fix.sh` RH8305 and RH8307 on 60 generated comments with such tags at the top level, LF and CRLF: fixed.

Not run: unit tests and the Release build (22-cleaner.md).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | medium | `sdd/specs/formatter/documentation-comments.md`, FMT-DOC-019, paragraph "One case is excluded"; same words in the FMT-DOC-019 bullet of `sdd/changes/2026-12/documentation-element-tags-and-inline-elements.md` | FC-002 | #1 | same requirement (FMT-DOC-019) | The exclusion holds where the enclosing element "has to be rebuilt **only** because" of the layout of a nested element. An enclosing element that needs a rebuild as written, and is first joined onto the end of its start tag, fails in the same way but is not covered by "only". 18-spec-author.md takes the opposite as shown ("it is rebuilt first and the requirement holds"); that is true only where the first rebuild expands it. Example and members below | Text only, in both places: state the cause without "only", for example "…and the element of that start tag has to be rebuilt, also a second time after it was joined onto one line, because laying out an element nested in it put its content on several lines". No code: decision 24 already refuses this class, and covering it would mean predicting the later rebuild |

Why it is a text cleanup: the output is the one decision 24 accepts for this cause. Only the sentence that names the cause is too narrow; its correction changes no code, diagnostic, or rule metadata, and no test pins the excluded output.

### Finding 3: example

`A` and `B` differ only in where `</item>` was written:

```csharp
    /// <remarks>
    /// <item
    ///      a="1"><summary>s</summary>
    /// </item> and <note>First.
    /// Second.</note>
    /// </remarks>
    int A;

    /// <remarks>
    /// <item
    ///      a="1"><summary>s</summary></item> and <note>First.
    /// Second.</note>
    /// </remarks>
    int B;
```

Both become, stable on a second run:

```csharp
    /// <remarks>
    /// <item
    ///      a="1">
    /// <summary>
    ///      s
    ///      </summary>
    /// </item> and <note>
    ///      First.
    /// Second.
    ///      </note>
    /// </remarks>
```

`B` is excluded. In `A`, `<item>` has to be rebuilt as written (FMT-DOC-016), so by the text the lines of `<summary>` and `<note>` have to stand without indentation. At `fa99e59` the lines of `<note>` in `A` did, and those of `<summary>` did not; since the repair `<note>` waits and reads the joined line, so `A` now equals `B`.

### Finding 3: the class

The indentation of an element that starts on the last line of a wrapped start tag whose element is expanded in a later round:

| Enclosing element as written | Result |
|---|---|
| on one line behind its start tag (`B`) | excluded, as stated |
| one content line beside the start tag, end tag on its own line (`A`), so joined first | **differs, and not covered by the text** |
| content line on its own line below the start tag | holds |
| more than one content line, so expanded first | holds: the nested element is laid out after its line moved |
| end tag spans lines, start tag does not | holds |
| nothing nested that is laid out on more lines than written (no `<summary>`) | holds: 1200 comments, no deviation |
| the element directly behind the enclosing one (FMT-DOC-020) | holds: the start tag in front decides |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which rebuilt element makes others wait (`HasTagSpanningLines`) | start tag and end tag, each from start to end | `RequiresNormalization` and `BuildReplacement` measure from the end of the start tag to the start of the end tag | The rebuild copies both tags as written, so these two spans are all that can put a foreign line in front of the elements behind. It also waits where the start tag spans lines and the element expands; that costs a round and gives the same text | ok |
| Which elements wait (`startLine.LineNumber == waitingLine`) | the line on which the rebuilt element ends, then the line on which each waiting element ends | `lineIndentations`, by the same line numbers | An element that starts on a later line is not affected by the round; one inside a waiting element is skipped with it (`handledEnd`) | ok |
| End of the loop (`changes.Count == 0`) | the changes of a round | the wait | An element waits only behind a change of the same round, so the loop never ends while one waits | ok |
| Separation behind a waiting or rebuilt element (`elementsByEnd`) | end position of the element in front | the wait | An element directly behind starts on the same line, so it waits as well | ok |
| Exclusion in FMT-DOC-019 | the reason for the rebuild | the rounds of `BuildChanges` | Narrower than the cause | finding 3 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The wait and the indentation of a line as laid out | `DocumentationCommentFormattingPhase.BuildChanges`, for the phase and for `LayOutElement` | one owner |
| A tag that spans lines | `DocCommentElementNormalizer.HasTagSpanningLines`, one caller | one owner |
| Limit of the rounds | `MaximumNormalizationRounds`, both loops; no spec states a number | one owner |

The other rows of 17-auditor.md are unchanged.

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DocumentationMovedLineIndentationTests`, four tests of members 3 and 4 | FMT-DOC-019, FMT-DOC-020 | the column of `fa99e59` (they failed there) | `AssertRuleResult`: exact text, LF and CRLF, second pass, each phase alone | adequate |
| same class, three boundary tests (members 2, 6, 8) | the other side of the wait | another column | same | adequate |
| `LongChainOfJoinedElementsWhoseStartTagsSpanLinesIsSettledInOneRun` | FMT-PIPE-004, limit above 16 | the last end tag stays on its own line; 21-test-implementer.md shows that with a limit of 16 | same | adequate |
| RH8307 `VerifyFixIndentsANestedElementBehindAJoinedStartTagThatSpansLinesAsItIsLaidOut` | the entry point waits as the phase does | another text | `VerifyCodeFixWithEndOfLine`, LF and CRLF | adequate |

Check 10: every new expected value follows from FMT-DOC-019, FMT-DOC-020, or FMT-DOC-009, unchanged by the repair. None is undecided. Check 11: one condition and one small predicate, no new type; it reads the line again instead of computing it, as decision 24 states.

## Failure classes dismissed

The reasons in 17-auditor.md hold for every class not named here; the repair adds no edit, only the round in which one is made.

- FC-010 to FC-012: second pass unchanged; every round with a waiting element makes a change, and a waiting element is laid out once.
- FC-015, FC-016, FC-028: phase and entry point share `BuildChanges`.
- FC-017, FC-033, FC-035: exact text; expected values were written from the spec before the code.
- FC-031: the changed comments describe the wait, the higher limit, and the separation.
- FC-032: the RH8307 tests and the Release build ran after the last change of the formatter.
- FC-044: the line is read after the change, not predicted.
- FC-046: a wait costs one more parse of the comment, at most 64; a comment without such an element takes the same rounds as before.

## Architecture findings

_None._ Finding 3 repeats the class of finding 1, but its remedy is the refusal by the cause that decision 24 took, stated completely.

## Hints

- A chain of more than 64 elements that wait for each other still needs a second run (20-implementer.md). No repository file holds anything near it, and a loop without a limit is not worth it.

## Follow-up candidates

_None._
