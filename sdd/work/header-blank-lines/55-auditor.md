Role: auditor
Commit: 7be6b6ea17cdbf23a9b90908db698ba037fcdbf8
Verdict: pass

## Scope

Repair delta: `git diff 56a81d50f679f2a4b1ee109b5165528ab42d23d6 7be6b6ea17cdbf23a9b90908db698ba037fcdbf8` without `sdd/work/`, decisions 32 to 35, read against `git diff origin/main` in the places it touches. `origin/main` is `368f1a3869848f8912adb2e1e083044e32ba3164` (`git ls-remote` gives the same) and is contained in the branch. The diff is what `49` to `53` describe. One commit followed during the audit (`29f159b9`, decision 36, one bullet of the change doc and a handover); it is not judged. The prompt carried no suspected cause and no hoped-for verdict. Scope did not grow: 29 lines added and 31 removed in `src/`, no new type.

**Previous findings**

| # | Status | Evidence |
|---|---|---|
| 1 to 6 | closed or superseded, as in `47-auditor.md` | the repair touches none of their code, except that it moves `HoldsSkippedText` unchanged |
| 7 | closed | `CanSafelyReorder` reads skipped text in the leading and trailing trivia of every token alike. Every listed member is withheld, the broken results are gone (below), and spec, summary, and change doc say so |
| 8 | closed | both checks and the words in FMT-SWITCH-010 are gone, listed under *Deleted*; no output changes (below) |
| 9 | closed | `HoldsSkippedText` is a private method of its only caller; its body is the same |

**How it was checked.** Tracing, and a disposable program outside the repository, deleted afterwards, on Debug builds of this commit and of `56a81d50`, with the same inputs on both. A part of the inputs has CRLF. No repository test was run: no finding turned on one.

- **Fixes of RH7201 to RH7207:** 40,584 inputs. They hold every pair of 15 pieces (skipped text, malformed `cref` of each form, comments, directives, conditional groups, blank lines) in front of the first directive at four places, and random gaps between and behind the directives, in the modes `Parse` and `Diagnose`, in a file and both namespace forms. The table gives the results.

  | | `56a81d50` | this commit |
  |---|---|---|
  | Fixes applied | 31,873 | 22,564 |
  | Applied to a block that holds skipped text | 9,309 | 0 |
  | Results that no longer parse, from an input that did | 16 | 0 |
  | Offered fixes without effect | 0 | 0 |

  The builds differ only for blocks that hold skipped text. The only diagnostics that go are those of RH7207; none is new. Where the text belongs to the token in front of the block, the fix is still offered and keeps the text and all in front of it in place (6,814 results).
- **Formatter:** 9,000 generated methods with bodies, switches, lambdas, and directives in their gaps, as a file and as 94,260 nodes through `FormatNode`, 45,548 of them from files with a syntax error. The output of the two builds is byte-identical. All 3,403 formatted files are stable on the second pass. 12,098 nodes hold a statement or label with a directive in trailing trivia, and all are refused.
- **The premise of finding 8:** Roslyn keeps a `#` behind code on its line as skipped text, not as a directive, also in a file with an error (seven shapes parsed). So a directive in trailing trivia always comes with skipped text, and the precheck refuses the input.

## Findings

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The block may be reordered: skipped text | leading and trailing trivia of every token of the block, tokens without text included | what the using phase moves: the directives with their trivia. It adds a line break behind the token in front of the block, and moves a documentation comment behind the block; neither holds skipped text of the block | the guard covers all that moves | holds |
| The block may be reordered: directives | leading trivia; in front of the first token, conditional directives only | FMT-USING-012 | unchanged; the exception for the first token now holds for directives only, as that requirement does | holds |
| A body gets braces (`CanWrap`) | leading trivia of the statement | FMT-STRUCT-003; FMT-UNSUP-027 for the trailing trivia | the precheck runs in front of the rewriter at every entry point | holds |
| A section gets braces (`SectionCarriesDirectives`) | leading trivia of labels and statements | FMT-SWITCH-010; FMT-UNSUP-027 | as above | holds |
| A gap silences RH5050 to RH5053 | unchanged | SHARED-HEADER-006 | unchanged | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A using block may be reordered | `UsingDirectiveOrderingSafety.CanSafelyReorder`; the using phase, RH7207, and `UsingDirectiveCodeFixUtilities` ask it | one owner; it no longer relies on where the phase puts trivia |
| Skipped text refuses a formatter input | `PrecheckPhase.FindSkippedText` | one owner; no other check in the formatter serves such text |
| Skipped text silences the header rules | `HeaderElementGapUtilities.HoldsSkippedText` | one owner. `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText`, on `main`, is about other gaps |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SkippedTextInFrontOfTheFirstDirectiveIsUnsafe` | text in the first token's trivia makes the block unsafe, whatever stands around it | `true` for one row | direct call, LF and CRLF, `Diagnose` | adequate; failed before the repair (`51`) |
| `SkippedTextOfThePreviousTokenOrInsideADocumentationCommentIsSafe`, `DirectiveWithSkippedTextInFrontOfTheBlockIsSafe` | the other side | `false` | direct call | adequate |
| RH7207 `SpecExampleBlockWithSkippedTextInFrontOfItsFirstDirectiveIsReportedWithoutCodeFix` | reported, no fix | an offered fix, no report | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate |
| RH7207 `BlockInOrderWithSkippedTextIsNotReported`, new rows | blank lines are not reported | a report | `Verify` | adequate |
| RH7207 `BlockWithAMalformedReferenceInADocumentationCommentIsReportedAndFixed`, new rows | a malformed reference alone changes nothing | a withheld fix, a moved comment | `VerifyCodeFixWithEndOfLine`, LF and CRLF | adequate |
| `EveryTokenCanOwnTheText`, new rows (switch label, body without braces) | what replaces the deleted checks: refusal | another outcome | `AssertUnsupportedFor` | adequate |
| `LambdaBlockAlignsToLambdaBehindCommentThatLeadsTheLine` | columns of the lambda's block | another column | `AssertRuleResult` | adequate; input and expected value now parse, the columns are the same |

**Visible output is decided.** The withheld fixes follow from answer 21, which names a using block that holds such text, and from decision 33. That RH7207 no longer reports the blank lines of such a block follows from SHARED-USING-009, which on `main` already forbids that report for a block that may not be reordered. Change 16 of the change doc states both. No rule page changes.

## Failure classes dismissed

Traced or run, and they hold:

- FC-001, FC-002, FC-003, FC-044 — *Guard scope*; both sides are tested, and the guard no longer assumes a result of the using phase.
- FC-004, FC-005, FC-006, FC-019, FC-020, FC-021, matrix *Trivia in a gap* — the runs above; no text, comment, or directive moves where a fix is offered next to skipped text.
- FC-007, FC-008, FC-009 — no fix without effect; Fix All asks the same guard. FC-010, FC-011, FC-012 — second pass above.
- FC-013 — RH7207 asks the guard before it checks the blank lines. FC-015, FC-016 — *Policy ownership*. FC-026, matrix *Picking the last element* — first, middle, last directive.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; the expected values come from the decisions and specs.
- FC-028, FC-041 — `FormatNode` runs above. FC-042 — what `47` listed is deleted; what stays serves inputs no precheck refuses, or leading trivia. FC-031 — every changed summary describes the code. FC-032 — both builds are of the named commits.
- FC-046 — one linear walk over the block's tokens, as before.

Cannot reach the change: FC-014, FC-018, FC-022 to FC-025, FC-027, FC-029, FC-030, FC-036, FC-043, FC-045 (nothing rewrites tokens, names, literals, or types, and no code fix, node choice, or rule is new); FC-038, FC-039 (the precheck is unchanged); FC-037 (no text-only proof); FC-040 (retired).

## Architecture findings

_None._ The class of findings 5 and 7 is refused by its cause: the guard reads the text alone, in every token.

## Hints

_None._

## Follow-up candidates

_None._ `FormatNode` throws in the indentation phase for nodes of 276 generated files, on both builds. All 276 have a syntax error, and no caller passes such a node, as `50-spec-author.md` found.
