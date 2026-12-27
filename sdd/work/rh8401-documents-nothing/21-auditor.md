Role: auditor
Commit: 29757320f1c6561c9c2f64a7dc25d6abe335f0a0
Verdict: pass

## Scope

Repair round 2 of thoenissen/Reihitsu#1341: the delta from `e638dc8` to `2975732`. `origin/main` is 46e20837e790e8a603960002ef929c5cf0715c41 (checked with `git ls-remote`; it is the merge base, so it is merged). Outside the work folder the run's delta changes the RH8401 code-fix provider (26 lines added, 1 removed), and adds two test classes, one test helper, one property of the analyzer test project, and one line of `CostTestCategoryTests`, as the handovers describe. No spec, change doc, or rule page changed, and the scope did not grow. Evidence of `09-auditor.md` and `16-auditor.md` for unchanged code is reused. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Run in a disposable harness outside the repository, now deleted, against the Release assemblies of `2975732` and of `main` (`46e2083`):

- **The new search against the old one.** `HoldsConditionalDirective` was compared with the former `GetFirstDirective` call on every file of `src/` and on random texts of declarations, strings, comments, and directives, most of them with syntax errors: 806,378 trees in the modes `Parse` and `None`. In no tree did the old search find a directive that the new one misses. In 18,442 trees only the new one finds it; all of them have a syntax error. There the new search follows RH8401-009 ("anywhere") where the old one did not, and it withholds the fix, which is the safe side.
- **Stack.** Registration on a stack of 1 MB with members `17-test-implementer.md` does not hold: `+` chains of 8,000 levels with a `#pragma` or an `#if` group in front of every operator, `?.N()` and `[0]` chains of 8,000, `switch` expression chains of 4,000, and arrays of 200,000 elements with a directive at the end. All parse without an error, offer the fix, and take 23 to 145 ms.
- **Cost** of registering every fix of a document, 4,000 remarks unless stated: see finding 2 below and *Hints*.

Focused tests on the merged tree, because the earlier results predate the merge: `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH8401"` 76 passed; `--project architecture` 368 passed; `--project cost` with the same filter, run alone, 2 passed.

**Merge.** `main` changes no RH8401 file. Its new members of `DocumentationCommentUtilities` (names, namespaces, inline elements) are not used by RH8401, whose fix calls only `ConvertDocumentationExteriorsToComments`, unchanged. `AnalysisCostVerifier.Parse`, which the RH8401 analysis cost test uses, now parses on a large stack; the test passes. The RH8402 change concerns its own header text. No interaction.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Unchanged since `16-auditor.md`: the three conditions of RH8401-009 are byte-identical, and the document-wide one finds at least every directive it found before |
| 2 | closed | **Recursion:** `DescendantTrivia` keeps its own stack; the members above and the five new tests hold at 1 MB. **Repetition:** the verdict is kept per tree. Regions with one remark each: 43 ms for 1,000 and 103 ms for 4,000, `main` 38 and 88 ms (`e638dc8`: 556 and 5,416 ms). Many `#pragma` with an `#if` at the end, no directive, many `#if`, and comments with XML also stay within 1.6 times `main` at 4,000 and grow linearly |

## Findings

_N/A — no confirmed finding. The cost observation under Hints was weighed as one; the reason is stated there._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The document holds a conditional directive | all trivia of all tokens of every node that contains a directive, the end-of-file token included | RH8401-009, "anywhere"; the former `GetFirstDirective` | a superset of the former search, equal without syntax errors; the same answer in the modes `Parse` and `None` | agree |
| The other conditions of `CouldChangeDocumentation` | unchanged | `16-auditor.md` | – | agree |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which directives are conditional | `SyntaxTriviaUtilities.IsConditionalDirective` | one owner, reused |
| Whether a tree holds a conditional directive | this provider; `RH8201InheritdocShouldBeUsedCodeFixProvider` asks for `#if` only, over the files of several types | different questions; in the follow-up register already |
| A verdict kept per tree in a `ConditionalWeakTable` | `ReihitsuCodeFixProviderBase` (four tables), this provider | the established pattern. A canceled search throws and stores nothing |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeepNestingTests.VerifyFixIsOfferedInADocumentWithADeepExpression` (4 rows) | registration ends on 1 MB, wherever the directive stands | exit code other than 0, or not exactly one action | `CodeFixRegistrationProcess`: refuses an input with a syntax error and a registration that leaves the small stack, so it cannot pass without exercising the search | adequate; three rows were red before the repair |
| `DeepNestingTests.VerifyConditionalDirectiveInADeepExpressionWithholdsTheFixOfACommentWithXml` | the directive at the deep end is found, not skipped | an offered action | the same | adequate |
| `CodeFixCostTests.OfferingTheFixOfEveryRemarkGrowsLinearlyWithTheNumberOfRemarksAndDirectives` | one search per tree | ratio above 20 (57 to 59 before the repair, 54 with only the recursion removed, about 8 now) | `LinearCostVerifier`, a new document per run, one action per remark asserted | adequate |

The expected values follow from RH8401-009 and RH8401-004, which offer the fix of a remark away from any conditional directive, not from the repair. No expected value of a visible output changed (check 10).

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-005, FC-020 — *Guard scope*; the changed predicate was compared with the old one over random documents.
- FC-046 — finding 2 above; every member of *Cost on the analyzer path* was run, and the one that is slower than `main` is under *Hints*.
- FC-004, FC-006, FC-018, FC-019, FC-021 to FC-030, FC-036, FC-045 — the edit is unchanged, and the repair changes no offer in a document without a syntax error.
- FC-007, FC-008, FC-009 — the kept verdict belongs to one immutable tree; an applied fix gives a new tree with its own verdict.
- FC-010 to FC-014, FC-032, FC-038 to FC-044 — no formatter phase, precheck, formatting call, or model of another build is involved.
- FC-015, FC-016 — *Policy ownership*.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; the first red row is the input of finding 2.
- FC-031 — the summaries of the new method, the field, the helper, and the tests describe the code; no `TODO`, no tracker number.
- FC-037 — not a text-only change.

Checks 9, 11, and 12: no edit outside the run, no special case added, no structural cause found.

## Architecture findings

_None._

## Hints

- **Many separate remarks in one gap.** `HasEarlierDocumentationComment` walks the trivia in front of the comment once per diagnostic, so N remarks in front of one token, with an ordinary comment, a blank line, or a `#pragma` between them, cost the square of N. This is not from repair round 2: it stands in the run's first implementation. `09-auditor.md` dismissed it because `FindTrivia` already scans the same trivia, and the member list of finding 2 in `16-auditor.md` missed it (its row "Many diagnostics, no directive: holds" is right only for remarks in separate gaps). Measured now for pairs of `/// a` and `// b` in a method body:

  | Pairs | Register, `main` | Register, `2975732` | Whole Fix All, `main` | Whole Fix All, `2975732` |
  |---|---|---|---|---|
  | 250 | 2 ms | 15 ms | 1.3 s | 1.4 s |
  | 1,000 | 19 ms | 0.2 to 0.3 s | 5.5 s | 5.5 s |
  | 2,000 | 73 ms | 0.5 to 0.9 s | 16.1 s | 18.3 s |
  | 4,000 | 270 ms | 2.3 to 3.8 s | not run | not run |

  With `#pragma` or blank lines between the remarks, the 4,000 case takes 1.8 to 3.9 s instead of 0.16 s. A comment with XML in front of the remarks ends the walk at once, so that member holds.

  Not a finding, because the cost grows no faster than in the code it replaces: `main` is quadratic in the same input, would still be without this walk, and the time of a Fix All is that of the batch fixer. What the run adds is a constant factor on the smaller part. A strict reading of the last clause of the matrix ("never quadratically or worse") would make it a medium finding; the lead can overrule this. It would not repeat finding 2: another decision and another method, only the same catalog ID.

## Follow-up candidates

- The input under *Hints*: registering the RH8401 fix for thousands of separate remarks in one gap is quadratic, on `main` as well (measured; by reading, from `FindTrivia`, called once per diagnostic), and slower by a constant factor with this run. Caller: Fix All. No damage to user code; `no corpus hit` (0 reports of RH8401 in `src/`, `16-auditor.md`; `thoenissen/Scruffy` not searched). No structural cause. The register holds the formatter's side of the same input: `many-separate-comments-in-one-gap-cost.md`.
- Cleanup, no defect: `CodeFixRegistrationProcess.GetDotnetHostPath` and the code that starts and awaits the child process repeat `CliDeepNestingEndToEndTests.GetDotnetHostPath` and `RunCliProcess` in another test project. Checked by reading both.
