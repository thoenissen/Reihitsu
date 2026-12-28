Role: auditor
Commit: 157e7fcd2470443adbfe048947591c99c91dda94
Verdict: pass

## Scope

Full audit of `git diff origin/main...HEAD`. Head 157e7fc; base `origin/main` 3f38825cb4164d16d6bf149d0ee0966e7d8e18b7, equal to `git ls-remote origin refs/heads/main` and merged (merge base). The tree was clean, and the diff is what the handovers describe: change doc, spec, ID ledger, one code fix provider, one test class, and the run's work files. `scripts/lane-check.sh behavior-change --head HEAD`: `LANE CHECK: confirmed`.

The prompt carried no intended fix, suspected cause, or hoped-for verdict. No repository test or build was re-run (06: 88 of 88 focused tests, Release build without warnings; 07: 368 of 368 architecture tests); no finding turned on one.

What was run on the finished code:

- **Sweep.** `scripts/apply-fix.sh RH8204` on 2208 generated fixtures, LF and CRLF. Positions: `///` on a line of its own between two comments, `/// `, a later `///` line, a `///` behind a `/** */` comment on one line, `/**` with ` */` and with `*/` behind it, a ` *` line, a `/** */` line without `*`. Characters in front: none, space, `a`, `*`, `/`. Content: empty element, none, space, `/`, `*`, `a`, `/x`, `*x`, `x/`, `x*`, `<c>/</c>`, a line break. Behind: none, space, `/`, `*`, `b`. Expected values came from the wording of RH8204-004, computed on the text, not from the code.
  - In 3550 runs RH8204 reported: 1000 of 1000 expected refusals were `no-fix-offered`, and 2550 of 2550 expected fixes were offered, in one iteration, with the expected added lines. No `invalid-result`, no line-ending drift.
  - 866 runs are no input: the generated text is not a documentation comment or does not parse before the fix (a `/` or `*` directly behind the opener).
- **Independent check of the offered results.** For all 2550, the result text has no RH8020 (the summary still documents the method) and parses. `scripts/compile-fixture.sh` on the 1492 result texts: 1415 compile, and the 77 with errors are as many as the fixtures whose input does not parse.
- **Spec against tests.** A script compared the five code blocks of RH8204-004 with the raw strings of the test class: all five are identical.

## Findings

_N/A — no finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Fix withheld: `JoinsSlashesOrAsterisks` | The character on each side of each join: in front of the element, first and last of the content, behind the element; around the whole element when the content is empty | `ApplyCodeFixAsync`, which replaces the same diagnostic span with the text of the same `GetContentSpan` | Same span from one owner, so the characters checked are the ones the edit joins, for wrapped, prefixed, and malformed tags too | holds |
| Element without an end tag of its own: `CanRewriteElement` | The element's end tag | `JoinsSlashesOrAsterisks`, called only behind it | A missing or foreign end tag never reaches `GetContentSpan` during registration | holds |
| Fix All | The intermediate document | `DocumentOrderFixAllProvider` registers each fix again on it | A fix keeps every `/` and `*` outside the tags, so an element withheld on the starting code is not released later; one that becomes withheld stays reported (SHARED-FIX-002) | holds |
| Removal next to a `/` or `*`: `IsFollowedBySlashOrAsterisk` (SHARED-DOC-028) | Behind the element, spaces and tabs skipped, `*/` exempt | `JoinsSlashesOrAsterisks` | Different on purpose: RH8107 and RH8202 also take the spaces and drop the content. The change doc gives the reason | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Characters that meet at a removed tag | `RH8204DoNotUsePlaceholderElementsCodeFixProvider.JoinsSlashesOrAsterisks`; stated in RH8204-004 | one owner |
| Content of the element | `GetContentSpan` in the same class, used by the check and the edit | one owner |
| A `/` or `*` behind a removed element | `DocumentationCommentCodeFixUtilities.IsFollowedBySlashOrAsterisk`; stated in SHARED-DOC-028 | another policy, difference justified |

## Assertion adequacy

NoFix is `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed`: every marked diagnostic is reported, and none has an action, under LF and CRLF and under `Parse` and `Diagnose`.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The three `VerifySpecificationExampleNoCodeFix...` | The spec's withheld examples | An action for any of the ten elements | NoFix | adequate |
| `VerifySpecificationExampleCodeFixForSlashOrAsteriskOnOneSideOfTagAlone` | The spec's offered example | Another text, an element left, more than one Fix All pass, a changed line ending | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `VerifyNoCodeFixWhenStartTag...`, `...EndTag...`, `...EmptyElement...`, `...ElementWithoutContent...` | All four pairs at each join | A check that misses a pair, one join, or the empty-content case | NoFix | adequate |
| `VerifyNoCodeFixForWrappedOrPrefixedTagThatKeepsCharactersApart` | The form of the tag does not matter | A check that reads one line or the literal tag text | NoFix | adequate |
| `VerifyNoCodeFixInCommentThatSharesItsLineWithCode` | The place of the comment does not matter | A check bound to the line start | NoFix | adequate |
| `VerifyCodeFixForSlashOrAsteriskOnOneSideOfTagAlone` | One side alone does not withhold | A one-sided check, or one that skips spaces | `VerifyCodeFixWithEndOfLine`, exact text | adequate |
| `VerifyCodeFixForSlashesOrAsterisksThatWouldNotMeet` | Only characters that meet count | A check that pairs the wrong characters, or decodes `&#47;` | `VerifyCodeFixWithEndOfLine`, exact text | adequate |
| `VerifyFixAllStopsAtElementThatKeepsCharactersApartAfterEarlierFix` | The guard decides on the intermediate code | Fix All or the single fix joins the characters | `VerifyEachFixAllApplicationWithEndOfLine`, then NoFix on the result | adequate |
| `VerifyFixAllLeavesElementThatKeepsCharactersApartUnchanged` | A withheld neighbor stays, the others are fixed | A changed or unreported middle element | `Verify` with marked fixed state, one Fix All pass | adequate |

## Failure classes dismissed

Checked and holding: FC-001, FC-002, FC-003 (both sides of every join, sweep), FC-006 (every offered result keeps its parse and compile state), FC-007, FC-008 (nested and adjacent elements, one pass, no release after a refusal), FC-009 (an offered fix always removes a tag), FC-015, FC-016 (RH8301, RH8308, RH8309 run on a `/` behind a tag, no join; RH8107 and RH8202 guarded; RH8304, RH8305, RH8307, RH8310, and the formatter in 02), FC-017, FC-026 (the element is found by its exact span), FC-027 (nested, multi-line, wrapped), FC-031 (summaries and remarks of the changed methods describe the new code), FC-033, FC-034 (both inputs of the issue are asserted in their reported shape), FC-035 (expected values come from the spec), FC-044 (the guard reads the characters and refuses by their presence; it does not predict the lexer), FC-046 (one more node lookup and at most four character reads per element, no walk or recursion added). Matrix *Both sides of a removed token*: reduces to the character on each side, all members swept. Matrix *Parents of the handled node*: top level, inside another element, inside another `<placeholder>`, one line and several.

Cannot reach the change:

- FC-004, FC-005, FC-019, FC-020, FC-021 — a gap inside a documentation comment holds no other comment and no directive; the joined text is the subject of the change itself.
- FC-018, FC-036 — nothing is renamed.
- FC-022 to FC-025, FC-029, FC-045 — no literal, identifier, declaration, key/value layout, or type is read.
- FC-010 to FC-014, FC-028, FC-030 — the fix does not call the formatter, and no formatter code changed.
- FC-032 — no compiled change after the last test run.
- FC-037 — no comment-only claim is made.
- FC-038 to FC-043 — no unsupported shape is declared or checked.
- The remaining matrices — no declaration, ordering, elastic trivia, column, or list position is involved.

Checks 8 to 11: no `TODO`, commented-out code, or tracker number in source; no edit outside the scope; every changed expected value only withholds a fix for a rare input class, which `squad/maintainer.md` does not count as in question, and every other expected value equals the result before the change; the check itself is the refusal, with no rule for harmless pairs. The class of section 4 of the change doc (harmless pairs withheld too) belongs under `Review notes` of the pull request.

## Architecture findings

_None._

## Hints

- `IsSlashOrAsterisk` guards against the end of the text. No input was found that needs it: a comment at the end of the file documents nothing and is not reported. It is a bounds check on an indexer that throws, so it is not reported as a dead branch.
- `CreateMethodWithComment` is a third private helper of that name, next to the RH8107 and RH8202 test classes; those two indent later lines themselves, the new one does not.

## Follow-up candidates

- RH8204 · the fix drops comment text behind an empty-element tag without its `>`. Pre-existing, byte-identical output on `origin/main` 3f38825, and neither caused nor exposed by this change. Reached through the RH8204 code fix, single and Fix All, LF and CRLF (observed). It damages user code: comment text is lost. Corpus: no corpus hit (01 found no `<placeholder>` in `src/` or `thoenissen/Scruffy`). Not structural: `CanRewriteElement` accepts every element that is not an `XmlElementSyntax`, and the parser puts the text up to the next tag into the unclosed tag. The input compiles (the compiler treats the comment as malformed XML). It touches SHARED-FIX-003 and SHARED-DOC-017.

  Input:
  ```csharp
  class C
  {
      /// <summary>
      /// Reads <placeholder / the file
      /// and the folder
      /// </summary>
      void Run()
      {
      }
  }
  ```

  Today:
  ```csharp
  class C
  {
      /// <summary>
      /// Reads 
      /// </summary>
      void Run()
      {
      }
  }
  ```

  Members: `<placeholder / the file</summary>` on one line and over two lines fail; `<placeholder the file</placeholder>` fails and leaves `</placeholder>` behind; the RH8202 fix fails the same way for `<value / the file` (observed). RH8107 uses the same guard, `CanRemoveElement` (traced, not run).
