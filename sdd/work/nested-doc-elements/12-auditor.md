Role: auditor
Commit: aa650ab42730386c9a20f7efcf4fe6b10558a723
Verdict: pass

## Scope
Full audit, the first of the run. Head aa650ab42730386c9a20f7efcf4fe6b10558a723, base `origin/main` efa8befc4935080612a7161d7ef1371e6b87e8e0 (equal to `git ls-remote`, and merged). The diff `origin/main...HEAD` is what the handovers describe; `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Every requirement of issue 1712 is addressed: both open questions by answers 1A and 2A, the example is reported, and the code fix with Fix All is delivered.

What was run on the committed code (no `build.sh` or `test.sh` run; no finding turned on a test):

- `scripts/apply-fix.sh RH8310`, 27 fixtures, LF and CRLF: 52 of 54 fixed and converged, 2 `no-diagnostic` as expected (inside a top-level `<code>`), no invalid result, no line-ending drift. They cover the skeptic's cells 1 to 5 and 7 to 15 (cell 6 is pinned by a test), and lists on one and two lines, trailing white space, `///` inside the text, four nesting levels, leading spaces in `<code>`, malformed XML, a default namespace reset with `xmlns=""`, `<param>` and `<exception>` around the element, and long lines.
- The same fixtures (LF) through `scripts/format.sh --force`: the second run changes 0 of 27 files, and RH8310 then reports nothing in any of them. Formatting the fixed files gives the text of formatting the originals in 26 of 27; the 27th differs in white space only and is the indentation behind a wrapped start tag that RH8307-004, FMT-DOC-019, and FMT-PIPE-032 decide.
- Positions, LF and CRLF: a comment on the first line, `///` lines indented differently, a second comment, a comment above `#if`, `[Obsolete]`, a finalizer, an operator, an indexer, a delegate, a record with a primary constructor and a base argument list (reported once), a record parameter and a local function (not reported, and the formatter keeps both), an enum member behind code (reported, no fix). All as specified. After formatting, RH8310 reports nothing in them. The file also held a shape the formatter refuses, `int /* c */ [] a`: there the rule reports and the fix is offered, as SHARED-DIAG-010 states; for the format run the shape was removed.
- 100 nested half-wrapped elements: converged after two fixes.
- 100 and 400 reported siblings, one fix after another with a new analysis each time: 28 s and 94 s for both line endings together, so close to proportional.

## Findings
_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `IsContentHalfWrapped`: the shape is reported | Lines of the start of the start tag, of the first content (`GetContentSpan`), and of the start of the end tag | `DocCommentElementNormalizer.NeedsLineAlignmentNormalization` (line of the *end* of the start tag; also content beside the end tag) | Narrower on purpose (answer 4A, RH8310-002). Every reported element satisfies the formatter's condition: content on the line where the start tag starts means the tag ends on that line too. So no report without a change | ok |
| `IsContentHalfWrapped` against the removed `RH8307.ViolatesRule` | The same three positions | itself, on `main` | The same condition, evaluated in another order | ok |
| `element.Parent is XmlElementSyntax`: nested | Direct parent | RH8307: parent is the `///` comment | Every element has one of the two parents, so each is judged by exactly one rule | ok |
| `GetLaidOutElements`: which elements | The whole comment, from the outside in | The formatter phase and `LayOutElement` call the same method | One owner; the body is identical to the one on `main` | ok |
| `IsLeftAsWritten`: comment kept | The comment and its place in front of the declaration | The phase calls the same method. `/** */` is excluded by the registered syntax kind, as in the phase | Same | ok |
| `CanLayOutElement` (unchanged, new caller) | Own end tag; text in front of the first `///` | RH8310-006 | Same cause as the spec states | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which elements the formatter lays out | `DocumentationCommentUtilities.GetLaidOutElements` (with `PushElements`, `HasCodeName`), used by RH8310 and twice by `DocumentationCommentFormattingPhase`. RH8205 keeps its own walk for another question (names to report) | One owner; the RH8205 walk is the existing register entry, left by decision 2 |
| Content starts beside the start tag and ends below it | `DocumentationAnalysisUtilities.IsContentHalfWrapped`, used by RH8307 and RH8310 | One owner |
| Comment left as written | `DocumentationCommentUtilities.IsLeftAsWritten`, used by RH8301, RH8304, RH8305, RH8307, RH8310, and the phase | One owner |
| Layout of one element | `DocumentationCommentFormattingPhase.LayOutElement` through `FormatDocumentationElementInDocumentAsync` | One owner; the fix predicts nothing |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExample…Reported`, `CompleteElementWithMalformedContentIsReported`, `ElementsWithAPrefixAreReported`, `ElementsOfEveryDocumentingCommentAreReportedOnce`, primary-constructor rows | Exactly the marked spans are reported, once each | A missing, additional, repeated, or moved diagnostic | `Verify` (complete set of diagnostics and spans) | adequate |
| `SpecExample…NotReported`, `ElementWhoseEndTagStartsOnTheLineOfTheStartTagIsNotReported`, `NoNestedInlineElementIsReported`, `ElementsInsideATopLevelCodeElement…`, comments left as written or documenting nothing, documentation mode `None`, stray end tag, element closed by another name | No report on the other side of each condition | Any diagnostic | `Verify`, `VerifyInParsingDocumentationModes` | adequate; both sides of each condition are pinned (FC-003) |
| `InvisibleCharacterThatIsNoWhiteSpaceCountsAsContent` | White space against content | A changed boundary | `Verify`, one row per side | adequate |
| Fix tests with `VerifyFixAllInOneIterationWithEndOfLine` and `VerifyCodeFixWithEndOfLine` | Exact text of the single fixes and of Fix All, LF and CRLF | Any other character, a further iteration, a remaining diagnostic | exact text, number of iterations | adequate |
| `SpecExampleFixOfTheInnerElement…` (2) | The inner fix alone changes nothing around it; what is still reported | A change to the outer element, a wrong report afterwards | `TryApplyCodeFixAtAsync` compared as a whole, then `Verify` on both texts | adequate |
| `FixesFromTheInsideToTheOutsideGiveTheSameNestedSummary` | Both orders end in the same text | Different texts | exact text | adequate |
| `FixOfTheOutermostReportedElementGivesTheOutputOfTheFormatter`, `FormatterFixesViolation`, `FormatterKeepsNestedElementsThatAreNotReported` | Rule, fix, and formatter agree (FC-013) | Formatter output that is reported or differs from the fix | `VerifyCodeFixMatchesFormatter`, `VerifyFormatter` | adequate; LF only, CRLF is pinned by the fix tests and was run here |
| Withheld-fix tests, `ATabInFrontOfTheCommentWithholdsTheFix` | Reported, no action offered | An offered action | `VerifyNoCodeFixIsOffered` | adequate |
| `FixHasATitleOfItsOwn` | The titles of the two fixes differ | The same title | resource comparison; the wording in the resource file equals answer B | adequate |
| Two cost tests | Analysis is linear in siblings and in depth | A ratio above 20; `07-test-implementer.md` shows that the quadratic variants fail | `AnalysisCostVerifier`, parsing not measured | adequate |
| `SpecificationExampleNestedElementIsLaidOutAndTheElementAroundItIsNot` | FMT-PIPE-032 for a nested element | A change outside the element | `AssertLaysOut`, exact document | adequate |

Visible output (check 10): the expected values of all of these follow from the answers 1A to 4A and B, the change doc's example, or RH8307-004, FMT-DOC-008 to FMT-DOC-020, FMT-PIPE-032, SHARED-DOC-004, and SHARED-FIX-015. Decision 5 (`&#32;`) is recorded beside answer 2A, and the code does what it says. The rule page was accepted as drafted and has not changed since; the message and the fix title in the resource files equal the answered texts.

## Failure classes dismissed
Checked and holding: FC-001, FC-002, FC-003, FC-015, FC-016 (tables above); FC-007, FC-008, FC-009, FC-010, FC-011, FC-012, FC-013, FC-014, FC-026, FC-027, FC-030 (runs above, and Fix All by reading `DocumentOrderFixAllProvider` with the tests); FC-017, FC-033, FC-034 (assertion table); FC-031 (changed summaries and comments read against the code); FC-046 (one walk per comment, whether an element is in a default namespace is handed down, no recursion, `IsLeftAsWritten` asked once per comment and only after a hit).

- FC-004, FC-005, FC-019, FC-020, FC-021 — no gap between code tokens is edited, and no directive can stand inside a `///` comment. XML comments, CDATA sections, and processing instructions are kept (run above). The matrices *Both sides of a removed token*, *Trivia in a gap*, *Tokens that touch*, and *Picking the last element* do not apply for the same reason.
- FC-006, FC-018, FC-022, FC-023, FC-024, FC-025, FC-029, FC-036, FC-045 — only documentation text changes; no code, name, or type is read or written. *Converted type and declared type* does not apply.
- *Documentation-comment ownership* — no declaration, modifier, or attribute list moves, and the fix leaves the comment where it stands.
- *Parents of the handled node* — an `XmlElementSyntax` stands only in a comment or in another one; both parents, inline and `<code>` parents, and one-line and multi-line forms were run.
- FC-028 — the fix has no detached-node path; the element is laid out in the document.
- FC-032 — `origin/main` was merged after the last focused runs, but no file changed on both sides; the validator runs the default set on this head.
- FC-035 — the expected values come from the specs (`05-test-implementer.md`).
- FC-037 — no text-only claim is made.
- FC-038 to FC-043 — no shape is declared unsupported, and the precheck is not touched.
- FC-044 — no compiler or later-phase result is modelled; the shared decision is read from its owner.

Check 11: the production change has no special case for a rare input. Check 9: every changed path belongs to the run; the edit of RH8307 is the shared shape check.

## Architecture findings
_None._ The one of `03-skeptic.md` is closed by decision 2: the formatter and RH8310 call one owner.

## Hints
_None._

## Follow-up candidates
_None beyond the two in `00-lead.md`._ The path correction in `squad/deferred/documentation-element-stack-walk-copies.md` that `00-lead.md` plans is still needed: `GetLaidOutElements` and `PushElements` are now in `src/Reihitsu.Core/DocumentationCommentUtilities.cs`.
