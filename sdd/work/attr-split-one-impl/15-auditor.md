Role: auditor
Commit: ae4235a5303bae5b13cda7312fe03d32f6c5244d
Verdict: pass, text cleanup

My prompt carried no intended fix, no suspected cause, and no verdict anyone hoped for. It only said that decisions 9 and 10 in `00-lead.md` route the repair, and that is the lead's routing.

## Scope

This audits the repair delta against `33efca2e869fe7ecf4bbad53d8486dd906516975`, the commit `08-auditor.md` audited. Head `ae4235a5303bae5b13cda7312fe03d32f6c5244d` is checked out on a clean tree. Base `origin/main` is `f487f27d9a2684c3c4de9d737c994c40810cfc2e`, after a fetch. It matches the prompt and is an ancestor of head. `scripts/lane-check.sh bug-fix --base f487f27 --head ae4235a`: `confirmed — claimed bug-fix, diff needs bug-fix`.

The repair diff matches `09-spec-author.md` through `14-spec-checker.md`:
- **Production:** one file, `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs`. It adds the private `HoldsSyntaxError` and one condition in `TryGetFixableAttributeList`, and updates the inline comment.
- **Tests:** two test files (RH5514, RH5506).
- **Specs:** SHARED-ATTR-025 is new and recorded in the ledger. SHARED-ATTR-017's exception sentence is updated, along with the `Uses` row of `shared/attribute-targets.md` and the withholding sentence and `Uses` row of the 14 split-mode rule specs.

The scope did not grow: no new surface and no new type. The spec change is the withholding that decision 9 routed.

How I checked:
- Static tracing of the guard against the registration and Fix All paths.
- Throw-away probe tests in a separate worktree of head, `/tmp/audit15`, removed afterwards; nothing besides this handover was written to the repository. They ran the RH5514 analyzer and code fix through `TryApplyCodeFixAsync` and printed the diagnostics of the trimmed list. Results:
  - `[A(1l), B]`, `[method: A(1l), B]`, `[foo: A, B]`: the trimmed list holds no diagnostic, because neither CS0078 nor CS0658 is a syntax-tree diagnostic. The fix is offered for the `1l` rows and gives `[A(1l)]` ⏎ `[B]`. `[foo: A, B]` is not reported.
  - `[A, B [A] void M2() { }`, `[method A, B]`, `[A, B<int]`: each holds CS1003. The list is reported and no fix is offered.
  - `[method: A, B` ⏎ `}` with no member behind it: holds CS1003, no fix.
  - `[method: A, B]` ⏎ `}` with no member behind it: the parser's error lies outside the list. The fix is offered and writes `[method: A]` ⏎ `[method: B]` ⏎ `}`, which changes nothing else.
  - `[A(1, B]` and `[A, B]]` are not reported.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every failing member that #1 listed is now withheld by a test on head. The PR-introduced members: `[A, B void M()` and `[method: A, B void M()` (RH5514), and `[A, B class D` (RH5506). The member changed without a new error: `[A(1), B(2) void M()`. The base-broken members: a missing `]` before a line break, and `[A,, B]`. The holding member `[A, B, ]` is pinned as offered, with and without a specifier. The refusal is a check on the cause, the parser's diagnostic on the list, not a list of cells. My probes of members #1 did not enumerate are all withheld: a missing `]` before another list, a missing `:`, an unclosed type argument list, and a missing `]` before a `}`. All the split-mode rules share this base. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | The withholding requirement's heading and `Why:` in the 14 split-mode rule specs: RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004, RH5531-006 | – (documentation gap) | – | PR-introduced | Each requirement sentence now names SHARED-ATTR-025. But the heading still lists only the three earlier causes ("a comment or directive inside the list, behind a brace on its line that is still open there, and for a line break it would copy"), and the `Why:` paragraph explains only those three. When SHARED-ATTR-023 was added, the earlier causes were added to the heading and the `Why:`. A reader who scans the headings therefore misses the syntax-error case. | Add "a syntax error inside the list" to each of the 14 headings, and one sentence on it to each `Why:`, such as "a syntax error inside the list breaks what the split assumes of it (SHARED-ATTR-025)". Spec text only. |

Why `pass, text cleanup`: finding #2 is confined to the requirement headings and `Why:` paragraphs of spec files. It cannot reach compiled behavior, diagnostics, or rule metadata. The requirement IDs, the normative sentences, and the `Uses` rows are already correct, and architecture tests pass on them (`14-spec-checker.md`).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Split fix withheld for a syntax error inside the list (SHARED-ATTR-025) | `HoldsSyntaxError` checks the list with the leading trivia of `[` and the trailing trivia of `]` removed: every token, node, and interior trivia from `[` through `]`. A missing `]` keeps its CS1003 on its green token when the trivia is replaced, which the implementer probed and the tests confirm. The untrimmed `ContainsDiagnostics` is only a short-circuit. | The spec boundary in SHARED-ATTR-025: "between its `[` and its `]`, both included" inside the list, and "outside the list ... does not withhold" for the rest | They agree on both sides. Inside, tested: missing `]` (on the list's line, before a line break, behind a specifier, behind `)`), missing name, an error in an argument list, a skipped token before `]`. Inside, probed: missing `]` before another list, missing `:`, unclosed `<`. Outside, tested: skipped tokens in the trailing trivia of `]`; a malformed `///` or `/** */` in front of `[` under Diagnose (the test implementer showed that a guard on the untrimmed list fails these rows); errors in the parameter list and in another member. Outside, probed: a parse error on the enclosing incomplete member. Warnings: the inside members I could construct (`1l`, an unknown specifier) are not syntax-tree diagnostics, so "syntax error" and `ContainsDiagnostics` agree on every input I reached. | holds |
| The same decision for Fix All | `WellKnownFixAllProviders.BatchFixer` registers fixes through `RegisterCodeFixesCoreAsync`, and that calls `TryGetFixableAttributeList` for each diagnostic | — | One path | holds; the mixed-document Fix All test that `10-test-implementer.md` left out is not needed |
| Formatter counterpart | FMT-PIPE-005 leaves a tree with a syntax error unchanged | — | The formatter never reaches the class | holds |
| Merge path (`ApplyMergeCodeFixAsync`) | Untouched by the run | — | Not part of decision 9 | out of scope |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A list holds a syntax error inside its brackets | `rg -n "ContainsDiagnostics" src` found two hits. One is `TargetAttributeListShapeCodeFixProviderBase.HoldsSyntaxError`, the only owner of this decision. The other is `StringInterpolationUtilities` line 99, an unrelated check on an interpolation replacement node. `11-implementer.md` also checked `IsMissing` hits; those are single-token checks for other constructs. | one owner |
| Which lists the split fix withholds | `TryGetFixableAttributeList`, used by the single fix and by Fix All | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5514 `SplitFixIsWithheldForASyntaxErrorInsideTheList` (7 shapes × LF/CRLF) | SHARED-ATTR-025: the list is reported with its exact span, and no fix is offered | A fix is offered, or the span differs | `VerifySplitFixIsWithheldForASyntaxErrorInTheList`: a premise assert that the list holds a diagnostic, then `VerifyNoCodeFixIsOffered` with markup | adequate. The premise reads the untrimmed list, but the outcome assertion is direct, and these rows failed on the code before the repair (`10-test-implementer.md`) |
| RH5506 `SplitFixIsWithheldForAListWhoseClosingBracketIsMissingInFrontOfTheClass` | The guard sits in the shared base, so it holds for a second rule | A fix is offered | Same pattern | adequate |
| RH5514 `SplitFixIsOfferedForAListWithoutASyntaxErrorInAFileWithOne` | An error outside the list does not withhold the fix, and the output follows SHARED-ATTR-017 | The fix is withheld, or the text differs | Premise asserts (the file has an error, the list has none), then `ApplyCodeFixAsync` compared byte for byte | adequate |
| RH5514 `SplitFixIsOfferedForAListWithATrailingComma` | A list that parses cleanly with a trailing comma still splits, and no list keeps the comma | The fix is withheld, or a comma stays | `VerifySplitFix` (compiler diagnostics on, Fix All, raw sequential apply) | adequate |
| RH5514 `SplitFixIsOfferedForAListWithATokenSkippedBehindItsClosingBracket`, `SplitFixIsOfferedForAListBehindAMalformedDocumentationComment` | The trivia outside `[`…`]` does not withhold the fix | The fix is withheld | Premise asserts that the untrimmed list holds a diagnostic, then exact `Verify` plus raw text, or `VerifySplitFixInDocumentationMode` under Diagnose | adequate. The mutation in `12-test-implementer.md` (untrimmed guard) failed all 10 rows, so the boundary is falsifiable from both sides (FC-003) |

Visible output (check 10):
- **Withheld fix.** Every new "no fix" value is decided by decision 9: withholding a fix for a rare input class puts nothing in question (`maintainer.md`). It is stated in SHARED-ATTR-025.
- **Offered outputs.** Each is decided by the unchanged SHARED-ATTR-017. What follows the list on its line, including a skipped `)` or `) ;`, stays behind the last list. A doc comment stays in front of the first list. These are `[A]`/`[B]`, `[method: A]`/`[method: B]`, `[method: B])`, and the doc-comment rows.

No rule page changed.

## Failure classes dismissed
- FC-001, FC-002, FC-003: traced in *Guard scope*, with both sides tested.
- FC-004, FC-005, FC-019, FC-020, FC-021: the repair only withholds. A comment or directive inside the list is still withheld by SHARED-ATTR-019, whatever its documentation mode.
- FC-006: the repair closes #1. Every offered row compiles apart from the error outside the list (`VerifySplitFix` compiles the trailing-comma rows; the input and output of the other rows keep the same error).
- FC-007, FC-008, FC-009: withheld lists register no action, and Fix All goes through the same registration.
- FC-010 to FC-014, FC-028: the formatter is unchanged; FMT-PIPE-005 refuses the class.
- FC-015, FC-016: one owner. The refusal is by cause, so sibling shapes are covered, as my probes confirmed.
- FC-017: helpers assert the exact span and text.
- FC-018, FC-036: no rename.
- FC-022 to FC-027, FC-029, FC-045: the guard reads no literal, identifier, owner kind, or type.
- FC-031: the new summary and the inline comment describe the new code. `ApplySplitCodeFixAsync`'s summary is unchanged and still accurate.
- FC-032: the cleaner built (Release, 0 warnings) after the last compiled change, `b0e2a63`.
- FC-033, FC-034, FC-035: the reproduction rows use the counterexample of #1 itself, under LF and CRLF, and failed on the code before the repair.
- FC-037: not a text-only change.
- FC-038 to FC-043: no unsupported shape. Escalation 10 does not apply to a file with a syntax error (`00-lead.md`). On FC-040: Diagnose mode is tested for the outside side, and a doc comment inside the list is withheld in every mode.
- FC-044: the guard reads the parser's computed diagnostics and models nothing.
- FC-046: the trimmed copy is built only when the list already holds a diagnostic. Its cost is linear in the list.

## Architecture findings
_None._

## Hints
- The two hints of `08-auditor.md` stand: the `A(3)`/`B(4)` variant of the SHARED-ATTR-017 example, and the class summary of `AttributeListShapeUtilities`. The repair did not touch them.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
